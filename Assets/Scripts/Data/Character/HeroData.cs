using UnityEngine;

[CreateAssetMenu(fileName = "NewHero", menuName = "Game/Hero")]
public class HeroData : CharacterData
{
    [SerializeField] private HeroRole _role;

    public HeroRole Role => _role;
}