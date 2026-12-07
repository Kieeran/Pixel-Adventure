using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(Animator))]
public class StartPoint : MonoBehaviour
{
    [SerializeField] AnimationClip startPointIdle;
    [SerializeField] AnimationClip startPointMoving;
    PlayableGraph graph;
    bool isActivated = false;

    void Start()
    {
        PlayClip(startPointIdle);
    }

    void OnDestroy()
    {
        if (graph.IsValid()) graph.Destroy();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Chỉ kích hoạt 1 lần mỗi lượt chơi level
        if (isActivated) return;
        if (!collision.collider.CompareTag("Character")) return;

        isActivated = true;
        StartCoroutine(PlayMovingThenIdle());
    }

    // Moving không loop, chạy hết clip thì quay về Idle
    IEnumerator PlayMovingThenIdle()
    {
        PlayClip(startPointMoving);
        yield return new WaitForSeconds(startPointMoving.length);
        PlayClip(startPointIdle);
    }

    void PlayClip(AnimationClip clip)
    {
        if (graph.IsValid()) graph.Destroy();
        AnimationPlayableUtilities.PlayClip(GetComponent<Animator>(), clip, out graph);
    }
}
