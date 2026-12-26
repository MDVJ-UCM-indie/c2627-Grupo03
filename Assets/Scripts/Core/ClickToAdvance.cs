using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

public class ClickToAdvance : MonoBehaviour
{
    [SerializeField] private LineAdvancer _advancer;

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            _advancer.RequestHurryUpContent();
        }
    }
}