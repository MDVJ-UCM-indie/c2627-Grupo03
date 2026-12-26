using TMPro;
using UnityEngine;

public class ArrowWhenComplete : MonoBehaviour
{
    [SerializeField] private TMP_Text _lineText;
    [SerializeField] private GameObject _arrow;

    private void Update()
    {
        bool complete = !string.IsNullOrEmpty(_lineText.text)
            && _lineText.maxVisibleCharacters >= _lineText.textInfo.characterCount;

        if (_arrow.activeSelf != complete)
        {
            _arrow.SetActive(complete);
        }
    }
}