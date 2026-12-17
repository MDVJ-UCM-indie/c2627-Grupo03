using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTextPool", menuName = "Game/Text Pool")]
public class TextPool : ScriptableObject
{
    [SerializeField] private List<TextPoolEntry> _texts;

    public List<TextPoolEntry> Texts => _texts;

    public string GetRandom()
    {
        if (_texts.Count == 0)
        {
            return string.Empty;
        }

        return _texts[Random.Range(0, _texts.Count)].Text;
    }
}
