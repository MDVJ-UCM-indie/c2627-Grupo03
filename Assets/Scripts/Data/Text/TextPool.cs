using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTextPool", menuName = "Game/Text Pool")]
public class TextPool : ScriptableObject
{
    [SerializeField] private List<TextPoolEntry> _texts;

    public List<TextPoolEntry> Texts => _texts;
}
