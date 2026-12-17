using UnityEngine;

[CreateAssetMenu(fileName = "NewHero", menuName = "Game/Hero")]
public class HeroData : CharacterData
{
    [SerializeField] private HeroRole _role;
    [SerializeField] private string _roleDisplayName;

    public HeroRole Role => _role;
    public string RoleDisplayName { get { return _roleDisplayName; } }
}