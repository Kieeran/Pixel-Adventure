using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(Animator))]
public class Goal : MonoBehaviour
{
    [SerializeField] AnimationClip goalIdle;
    [SerializeField] AnimationClip goalPressed;
    PlayableGraph graph;
    bool isActivated = false;

    void Start()
    {
        PlayClip(goalIdle);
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
        StartCoroutine(PlayPressedThenIdle());
    }

    // Pressed không loop, chạy hết clip thì quay về Idle
    IEnumerator PlayPressedThenIdle()
    {
        PlayClip(goalPressed);
        yield return new WaitForSeconds(goalPressed.length);
        PlayClip(goalIdle);
    }

    void PlayClip(AnimationClip clip)
    {
        if (graph.IsValid()) graph.Destroy();
        AnimationPlayableUtilities.PlayClip(GetComponent<Animator>(), clip, out graph);
    }
}
