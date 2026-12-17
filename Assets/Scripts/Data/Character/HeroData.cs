using UnityEngine;

[CreateAssetMenu(fileName = "NewHero", menuName = "Game/Hero")]
public class HeroData : CharacterData
{
    [SerializeField] private HeroRole _role;
    [SerializeField] private HeroTextPools _textPools;

    public HeroRole Role => _role;
    public HeroTextPools TextPools => _textPools;
}