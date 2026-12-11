using System.Collections.Generic;

public class LevelState
{
    public HeroData SelectedHero { get; private set; }
    public BeastData SelectedBeast { get; private set; }
    public Approval Approval { get; } = new Approval();

    public void SelectCharacters(HeroData hero, BeastData beast)
    {
        SelectedHero = hero;
        SelectedBeast = beast;
    }
}