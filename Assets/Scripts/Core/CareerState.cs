public class CareerState
{
    public Approval Approval { get; } = new Approval();
    public int LevelsCompleted { get; private set; }

    public void ApplyLevel(LevelState level)
    {
        Approval.AddFrom(level.Approval);
        LevelsCompleted++;
    }
    public void Reset()
    {
        Approval.Reset();
        LevelsCompleted = 0;
    }
}