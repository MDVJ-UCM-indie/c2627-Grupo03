public class TextQuery
{
    public TextId Id { get; set; }
    public HeroRole? HeroRole { get; set; }
    public BeastRole? BeastRole { get; set; }
    public LevelOutcome? Outcome { get; set; }
    public BattleAction? HeroAction { get; set; }
    public BattleAction? BeastAction { get; set; }
    public Professor? Professor { get; set; }
    public int? SelectedOptionIndex { get; set; }
}