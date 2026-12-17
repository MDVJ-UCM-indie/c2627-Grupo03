
public class LevelState
{
    public HeroData SelectedHero { get; private set; }
    public BeastData SelectedBeast { get; private set; }
    public LevelOutcome Outcome { get; set; } = LevelOutcome.NoBattle;

    public void SelectCharacters(HeroData hero, BeastData beast)
    {
        SelectedHero = hero;
        SelectedBeast = beast;
    }
}