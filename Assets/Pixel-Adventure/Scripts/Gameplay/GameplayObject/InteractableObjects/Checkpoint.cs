using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(Animator))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] AnimationClip checkPointNoFlag;
    [SerializeField] AnimationClip checkPointFlagOut;
    [SerializeField] AnimationClip checkPointFlagIdle;
    PlayableGraph graph;
    bool isActivated = false;

    void Start()
    {
        PlayClip(checkPointNoFlag);
    }

    void OnDestroy()
    {
        if (graph.IsValid()) graph.Destroy();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ kích hoạt 1 lần mỗi lượt chơi level
        if (isActivated) return;
        if (!other.CompareTag("Character")) return;

        isActivated = true;
        StartCoroutine(PlayFlagOutThenIdle());
    }

    // FlagOut không loop, chạy hết clip thì chuyển sang FlagIdle (loop)
    IEnumerator PlayFlagOutThenIdle()
    {
        PlayClip(checkPointFlagOut);
        yield return new WaitForSeconds(checkPointFlagOut.length);
        PlayClip(checkPointFlagIdle);
    }

    void PlayClip(AnimationClip clip)
    {
        if (graph.IsValid()) graph.Destroy();
        AnimationPlayableUtilities.PlayClip(GetComponent<Animator>(), clip, out graph);
    }
}
