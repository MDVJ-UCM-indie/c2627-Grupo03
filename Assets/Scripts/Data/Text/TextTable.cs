using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTextTable", menuName = "Game/Text Table")]
public class TextTable : ScriptableObject
{
    [SerializeField] private List<TextEntry> _entries = new();

    public string Pick(TextQuery query)
    {
        for (int i = 0; i < _entries.Count; i++)
        {
            if (_entries[i].Pool != null && _entries[i].Matches(query))
            {
                return _entries[i].Pool.GetRandom();
            }
        }

        Debug.LogWarning("No text entry for " + query.Id);
        return string.Empty;
    }
}