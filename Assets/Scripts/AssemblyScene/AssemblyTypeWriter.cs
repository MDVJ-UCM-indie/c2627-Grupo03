using System.Collections;
using TMPro;
using UnityEngine;

public class AssemblyTypeWriter : MonoBehaviour
{
    private TMP_Text textComponent;
    public GameObject myPanel;
    public float charPerSecond = 30.0f;

    public void PlayTypeWriter(string textToPlay)
    {
        myPanel.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(TypeRoutine(textToPlay));
    }

    IEnumerator TypeRoutine(string textToPlay)
    {
        
        textComponent = GetComponent<TextMeshProUGUI>();
        textComponent.text = textToPlay;
        textComponent.maxVisibleCharacters = 0;

        float time = 0f;
        int charsShown = 0;
        int charTotal = textToPlay.Length;

        while(charsShown < charTotal)
        {
            time += Time.deltaTime * charPerSecond;
            charsShown = Mathf.Min((int)time, charTotal);
            textComponent.maxVisibleCharacters = charsShown;
            yield return null;
        }
        yield return new WaitForSeconds(1);
        myPanel.SetActive(false);
    }
}
