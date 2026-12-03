using UnityEngine;

public class Box : PlacedObject
{
    private static readonly int IsCollidedHash = Animator.StringToHash("IsCollided");
    [SerializeField] Animator animator;
    [SerializeField] int Hp;
    [SerializeField] Breaks breaks;
    [SerializeField] Transform skin;
    [SerializeField] Transform physic;
    [SerializeField] float knockCharacterUpForce;
    [SerializeField] float knockCharacterDownForce;

    [HideInInspector] public BoxCollision boxCollision;
    public BoxRewardData boxRewardDataWhenBroken;
    public BoxRewardData boxRewardDataWhenHit;

    int originHp;

    void Awake()
    {
        originHp = Hp;
    }

    void OnValidate()
    {
        animator = GetComponentInChildren<Animator>();
        breaks = GetComponentInChildren<Breaks>();
        if (TryGetComponent<BoxCollision>(out var collision)) boxCollision = collision;
    }

    void OnCharacterCollided(PlayerController playerController, Vector2 direction)
    {
        playerController.playerPhysic.ReboundVertically(
            direction,
            direction == Vector2.up ? knockCharacterUpForce : knockCharacterDownForce
        );

        animator.SetTrigger(IsCollidedHash);
        StartCoroutine(HelperFunctions.WaitCurrentAnimationEnd(animator, () =>
        {
            Hp--;
            if (Hp > 0)
            {
                InGameManager.Instance.eventChannel.OnBoxHit?.Invoke(this);
            }
            else if (Hp < 0)
            {
                return;
            }
            else
            {
                OnBoxBreak();
                breaks.Enable();
            }
        }));
    }

    void OnBoxBreak()
    {
        InGameManager.Instance.eventChannel.OnBoxBroken?.Invoke(this);

        skin.gameObject.SetActive(false);
        physic.gameObject.SetActive(false);
    }

    void OnAllBreaksDisappear()
    {
        PoolManager.Instance.Return(this);
    }

    public override void OnSpawn()
    {
        breaks.OnAllBreaksDisappear += OnAllBreaksDisappear;
        boxCollision.OnCharacterCollided += OnCharacterCollided;

        Hp = originHp;
        skin.gameObject.SetActive(true);
        physic.gameObject.SetActive(true);
        breaks.gameObject.SetActive(false);
    }

    public override void OnDespawn()
    {
        breaks.OnAllBreaksDisappear -= OnAllBreaksDisappear;
        boxCollision.OnCharacterCollided -= OnCharacterCollided;
    }

    public override int GetRewardPoints()
    {
        int rewardPoints = 0;

        if (boxRewardDataWhenHit != null) rewardPoints += boxRewardDataWhenHit.amount * (Hp - 1);
        if (boxRewardDataWhenBroken != null) rewardPoints += boxRewardDataWhenBroken.amount;

        return rewardPoints;
    }
}