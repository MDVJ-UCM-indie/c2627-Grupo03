using UnityEngine;
using UnityEngine.UI;

public class AssemblyManager : MonoBehaviour
{
    [SerializeField] private AssemblyMessages _assemblyMessages;
    public Button interpretButton;
    public CoreFragmentController coreFragment;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interpretButton.gameObject.SetActive(false);
    }

    public void onFragment()
    {
        if (!coreFragment.CheckSlotsFilled())
            _assemblyMessages.Show("AssemblyFragmentPlaced");
    }

    public void onAllFragments()
    {
        //The button appears
        if (GameManager.Instance.CurrentLevel.SelectedHero != null && GameManager.Instance.CurrentLevel.SelectedBeast != null)
        {
            _assemblyMessages.Show("AssemblyReadyToInterpret");
            interpretButton.gameObject.SetActive(true);
        }
    }

    public void onInterpretButtonClic()
    {
        _assemblyMessages.StopNow();
        GameManager.Instance.NextScene();
    }
}