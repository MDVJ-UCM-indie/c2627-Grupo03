using System.Collections.Generic;

public class BattleResult
{
    public List<BattleEvent> battleEvents { get; private set; }
    public bool battleFinished { get; set; }
    public BattleEnding ending { get; set; }

    public BattleResult()
    {
        battleEvents = new List<BattleEvent>();
    }

    public void AddBattleEvent(BattleEvent battleEvent)
    {
        battleEvents.Add(battleEvent);
    }
}
