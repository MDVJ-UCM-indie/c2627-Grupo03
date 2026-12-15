using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UI;

public class AssemblyManager : MonoBehaviour
{
    public GameObject textPanel;
    public TMP_Text panelText;
    public Button interpretButton;
    public CoreFragmentController coreFragment;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textPanel.SetActive(false);
        interpretButton.gameObject.SetActive(false);
    }

    public void onFragment()
    {
        if(!coreFragment.CheckSlotsFilled())
            panelText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Fragmento colocado");
    }

    public void onAllFragments()
    {
        //The button appears
        if(GameManager.Instance.CurrentLevel.SelectedHero != null && GameManager.Instance.CurrentLevel.SelectedBeast != null)
        {
            panelText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Listo para interpretar");
            interpretButton.gameObject.SetActive(true);
        }
    }

    public void onInterpretButtonClic()
    {
        GameManager.Instance.GoTo(SceneNames.Dialogue, false);
    }
}
