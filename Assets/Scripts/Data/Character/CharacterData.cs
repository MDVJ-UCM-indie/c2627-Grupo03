using UnityEngine;

public abstract class CharacterData : ScriptableObject
{
    [SerializeField] private string _displayName;
    [SerializeField] private Sprite _sprite;
    [SerializeField] private CombatProfile _combat;

    public string DisplayName => _displayName;
    public Sprite Sprite => _sprite;
    public CombatProfile Combat => _combat;
}
