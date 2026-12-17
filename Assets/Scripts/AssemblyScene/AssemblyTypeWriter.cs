using System.Collections;
using TMPro;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.Events;

public class AssemblyTypeWriter : MonoBehaviour
{
    private TMP_Text textComponent;
    public GameObject myPanel;
    public float charPerSecond = 30.0f;

    [System.Serializable] public class TypeWriterEvent : UnityEvent<AssemblyTypeWriter>{}
    public TypeWriterEvent onWritingStarted = new TypeWriterEvent();
    public TypeWriterEvent onWritingDone = new TypeWriterEvent();

    public void PlayTypeWriter(string textToPlay)
    {
        StopAllCoroutines();
        StartCoroutine(TypeRoutine(textToPlay));
    }

    IEnumerator TypeRoutine(string textToPlay)
    {
        onWritingStarted.Invoke(this);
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
        onWritingDone.Invoke(this);
    }
}
