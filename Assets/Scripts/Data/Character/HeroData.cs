using UnityEngine;

[CreateAssetMenu(fileName = "NewHero", menuName = "Game/Hero")]
public class HeroData : CharacterData
{
    [SerializeField] private HeroRole _role;
    [SerializeField] private string _roleDisplayName;
    [SerializeField] private HeroTextPools _textPools;

    public HeroRole Role => _role;
    public string RoleDisplayName { get { return _roleDisplayName; } }
    public HeroTextPools TextPools => _textPools;
}