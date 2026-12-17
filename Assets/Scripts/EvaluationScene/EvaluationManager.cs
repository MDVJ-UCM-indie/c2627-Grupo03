using System.Collections;
using UnityEngine;

public class EvaluationManager : MonoBehaviour
{
    [SerializeField] private FrameTransition _frameTransition;
    [SerializeField] private AudienceBubbles _audienceBubbles;
    [SerializeField] private float _audienceWaitTime = 5f;

    private void Start()
    {
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        yield return _frameTransition.Play();
        _audienceBubbles.ShowAll();
        yield return new WaitForSeconds(_audienceWaitTime);
        GameManager.Instance.NextScene();
    }
}