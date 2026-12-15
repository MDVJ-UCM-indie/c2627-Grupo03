public class CareerState
{
    public Approval Approval { get; private set; }
    public int LevelsCompleted { get; private set; }

    public CareerState(ApprovalSettings settings)
    {
        Approval = new Approval(settings);
        LevelsCompleted = 0;
    }

    public void CompleteLevel()
    {
        LevelsCompleted++;
        Approval.Reset();
    }
}