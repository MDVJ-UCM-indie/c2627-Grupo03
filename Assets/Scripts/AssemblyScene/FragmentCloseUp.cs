using TMPro;
using UnityEngine;

public class FragmentCloseUp : MonoBehaviour
{
    public GameObject fragmentZoomPanel;
    public TMP_Text fragmentZoomText;
    public void CheckFragmentUpClose()
    {
        fragmentZoomPanel.SetActive(true);
        fragmentZoomText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Lore Ipsum");
    }

    public void UncheckFragmentUpClose()
    {
        fragmentZoomPanel.SetActive(false);
    }
}
