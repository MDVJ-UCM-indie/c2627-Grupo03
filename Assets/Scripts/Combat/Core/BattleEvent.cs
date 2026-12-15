public class BattleEvent
{
    public BattleEventType eventType { get; private set; }
    public CombatantType target { get; private set; }
    public int value { get; private set; }
    public int duration { get; private set; }

    public BattleEvent(BattleEventType eventType, CombatantType target, int value, int duration)
    {
        this.eventType = eventType;
        this.target = target;
        this.value = value;
        this.duration = duration;
    }
}
