public class BattleEvent
{
    public BattleEventType eventType { get; private set; }
    public CombatantType source { get; private set; }
    public CombatantType target { get; private set; }
    public BattleAction action { get; private set; }
    public int value { get; private set; }
    public int duration { get; private set; }

    public BattleEvent(
        BattleEventType eventType, 
        CombatantType source, 
        CombatantType target, 
        BattleAction action = BattleAction.None, 
        int value = 0, 
        int duration = 0
    )
    {
        this.eventType = eventType;
        this.source = source;
        this.target = target;
        this.action = action;
        this.value = value;
        this.duration = duration;
    }
}
