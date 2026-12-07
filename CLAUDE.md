# Pixel-Adventure — CLAUDE.md

## Tổng quan

- Project học thuật: platformer 2D (di chuyển, nhảy, nhảy đôi, trượt tường), nhiều level (Level_0 → Level_17).
- Mục tiêu level: thu đủ reward (fruit) = `LevelData.totalRewards` → `OnLevelComplete`. Chạm bẫy → chết → popup Game Over.
- Core loop: Home → chọn level / skin → Gameplay → (hoàn thành | chết) → tiếp tục / chơi lại / về Home.
- Build cho cả 3 nền tảng, ưu tiên ngang nhau: WebGL, Windows, Android — phân nhánh qua `PlatformUtil.Current`.
- Chưa có hệ thống save: `GameData` chỉ đọc lúc khởi động; `LevelData.isUnlocked` bị ghi lúc runtime (sẽ làm save sau).

## Môi trường

- Unity 6000.3.10f1, URP 17.3.0 (+ `com.unity.feature.2d`).
- Package: Input System 1.18, Addressables 2.9.1, uGUI + TextMeshPro, Timeline. Không dùng Cinemachine/DOTween.
- Input: `InputAction` khai báo trực tiếp trong `InputManager` (binding trên Inspector).
- Scene build duy nhất: `Scenes/Main.unity`. Phụ: `LevelDesigner.unity`, `Movement Test.unity`.
- Main.unity chứa sẵn: InGameManager, AddressableHandler, EventChannel, BoxRewardSystem, FanGroupSequencer, CharacterSkinDatabase. Pool/Level/UI/Input manager được `Instantiate` từ prefab lúc chạy.
- Không asmdef, không namespace.

## Cấu trúc thư mục (Assets/Pixel-Adventure/)

- `Scripts/Common/` — `IInit`, `IEventRegistrable`, `IInteractable`, `PlatformType`, `PlatformUtil`.
- `Scripts/Manager/` — `InGameManager` (gốc), `LevelManager`, `PoolManager`, `InputManager`, `AddressableHandler`, `EventChannel`, `BoxRewardSystem`, `FanGroupSequencer`, `CharacterSkinDatabase`, `LevelDesigner` (Editor-only).
- `Scripts/Gameplay/FSM/` — state machine player (Idle, Walk, InAir, SlideOnWall, Dead).
- `Scripts/Gameplay/GameplayObject/Character/` — player chia component: Controller, Input, Physic, Collision, Animation.
- `Scripts/Gameplay/GameplayObject/PlacedObject/` — object trong level qua pool (Fruit, Box, Trap/\*), kế thừa `PlacedObject`.
- `Scripts/Gameplay/GameplayObject/InteractableObjects/` — Checkpoint, Goal, StartPoint: prop tĩnh đặt sẵn trong prefab level, KHÔNG qua pool (đang làm dở).
- `Scripts/ScriptableObject/Definition/` — class SO: `GameData`, `LevelData`, `CustomData` + `*Data` cho trap.
- `Scripts/ScriptableObject/Data/` — asset SO, mỗi level 1 thư mục `Level_N/` (giữ cấu trúc lồng theo level).
- `Scripts/UI/` — `UIManager`, `MainCanvas` (Loading/Home/Gameplay), page/popup/screen.
- `Scripts/Other/` — `Level` (component gốc prefab level), `Chains`.
- `Helper/HelperFunctions.cs` — `WaitCurrentAnimationEnd`, `SetAlpha`, `List.Shuffle()`.

## Kiến trúc chính

- **Khởi động**: `InGameManager.Awake` → Instantiate manager prefab → `RegisterEvents()` mọi `IEventRegistrable` → chạy song song `Prepare()` mọi `IInit` → `OnInitCompleted`.
  - `IInit.Prepare()` chỉ chuẩn bị state của chính nó, không phát event, không gọi manager khác.
- **Singleton**: `X.Instance` + guard Destroy-duplicate trong `Awake`.
- **Event bus**: `EventChannel` (field `Action`) qua `InGameManager.Instance.eventChannel`, gọi `?.Invoke()`.
  - OnInitCompleted, OnStartGameplay, OnBackHome, OnChangeLevel, OnLevelComplete, OnPlayerDisabled, OnProgressChanged, OnBoxHit/OnBoxBroken, OnContinue, OnExitPopup.
- **Addressables**: load prefab theo label — "Level" (LevelManager), "Fruit"/"Box"/"Trap" (PoolManager). `AddressableHandler` cache handle theo key.
- **Pool**: `PoolManager` key = addressable key; `GetByID`/`Return`; `PlacedObject.OnSpawn/OnDespawn` reset state.
- **Level**: prefab `Level` + `LevelData` (SO) chứa list `PlacedObjectData {addressableKey, position, rotation, customData}`. `Level.Load()` spawn từ pool, `Unload()` trả về pool.
- **Đổi level**: `OnChangeLevel` → `Transition` chạy hiệu ứng → `LevelManager.SetIsReadyToLoad()` → `LoadLevel()` → `CurrentLevelLoaded`.
- **Tạo level mới**: copy `Prefabs/Levels/Base_Level.prefab` → tạo `LevelData` → mark Addressable label "Level" → đặt object → "Save level" bằng `LevelDesigner`. Object đặc biệt riêng level có thể tạo thêm trong level đó.
- **LevelDesigner** (ContextMenu "Save level"/"Edit level"): ghi/đọc `LevelData`; `CustomData.CaptureFrom/ApplyTo` lưu config riêng từng object (vd. waypoint Saw = child tag `EditorOnly`).
- **Player**: `PlayerController` giữ ref component + FSM; flag trạng thái ở `PlayerInput` (isGrounded, isOnWall, isDead...); lực/vận tốc ở `PlayerPhysic`; `State.OnFixedUpdate` mặc định gọi Move/ExternalForce/Resistance/Slide; `AddAnyTransition` → DeadState khi `isDead`.
- **Trap**: cặp `Xxx` (logic, kế thừa `PlacedObject`) + `XxxCollision` (trigger/collision, bắn C# event về `Xxx`). Gây sát thương qua `playerPhysic.ReceiveDamage(...)`.
- **Skin**: 1 Animator Controller gốc + `AnimatorOverrideController` theo skin, map trong `CharacterSkinDatabase`. Thêm skin = thêm enum `CharacterSkin` + entry database + UI ở HomePage (SkinsScreen).
- **Input**: Desktop/Web dùng `InputAction`; Mobile đọc nút UI (`GameplayPage.GetMoveButtonSignal`, `OnJumpButtonPressed`).

## Tag & Layer

- Tag dùng trong code: Character, Terrain, Box, Block, OneWayPlatform, RockHead, EditorOnly (waypoint editor).
- Physics2D — cặp layer KHÔNG va chạm (còn lại đều va chạm):
  - Player ✗ Break, Fruit-TerrainAndBox, BlockBreak, Ignore-Character
  - Box ✗ Box
  - Break ✗ Break, Fruit-TerrainAndBox, Fruit-Other, BlockBreak
  - Fruit-TerrainAndBox ✗ Fruit-TerrainAndBox, Fruit-Other, BlockBreak
  - Fruit-Other ✗ Fruit-Other, BlockBreak

## Quy ước code

- Class PascalCase; field camelCase, không prefix `_` (vài ngoại lệ cũ: `_instance`, `_prefabCharacter`).
- Ref component: `[SerializeField]` private hoặc `public`, tự gán trong `OnValidate()` bằng `GetComponent*`.
- Animator param: `static readonly int ... = Animator.StringToHash(...)`.
- Event cục bộ: `public event Action` / `public Action`; subscribe bằng lambda trong `Start`/`Init`.
- Chờ hết animation: `StartCoroutine(HelperFunctions.WaitCurrentAnimationEnd(animator, ...))`.
- Code Editor-only bọc `#if UNITY_EDITOR`; tool editor dùng `[ContextMenu]`.
- So sánh tag bằng `CompareTag`. Comment bằng tiếng Việt.

## Git

- Làm trên `dev`; gom đủ commit thì tạo PR merge vào `main`. Một người làm.

## Điều cần tránh

- Không sửa `Library/`, `Temp/`, `Logs/`, `obj/`, `ProjectSettings/`, file `.meta`.
- Không sửa trực tiếp `.unity`, `.prefab`, `.asset` trừ khi được yêu cầu.
- Không đổi tên/xoá class MonoBehaviour/SO hay field serialized mà không báo (mất reference Inspector).
- Không đổi addressable key/label trong code mà không báo.
- Ý tưởng người dùng đưa ra là để thảo luận; chỉ sửa code khi được đồng ý.
- Bỏ qua `Assets/Samples/`, `Assets/_Recovery/`, asset bên thứ ba (`Pixel Adventure/`, `pixel_assets/`, `Clean Vector Icons/`, `TextMesh Pro/`).
