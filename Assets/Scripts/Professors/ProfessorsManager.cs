using System.Collections;
using UnityEngine;

public class ProfessorsManager : MonoBehaviour
{
    [SerializeField] private AudienceBubbles _bubbles;
    [SerializeField] private float _waitTime = 5f;

    private void Start()
    {
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        _bubbles.ShowAll();
        yield return new WaitForSeconds(_waitTime);
        GameManager.Instance.NextScene();
    }
}