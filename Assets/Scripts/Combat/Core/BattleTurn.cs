using System.Collections.Generic;

public class BattleTurn
{
    public BattleAction? heroAction { get; private set; }
    public BattleAction? beastAction { get; private set; }

    public List<BattleEvent> actionEvents { get; private set; }

    public BattleTurn(BattleAction? heroAction, BattleAction? beastAction)
    {
        this.heroAction = heroAction;
        this.beastAction = beastAction;

        actionEvents = new List<BattleEvent>();

        if (heroAction.HasValue)
        {
            actionEvents.Add(new BattleEvent(
                BattleEventType.ActionPerformed,
                CombatantType.Hero,
                CombatantType.None,
                heroAction.Value,
                0,
                0
            ));
        }

        if (beastAction.HasValue)
        {
            actionEvents.Add(new BattleEvent(
                BattleEventType.ActionPerformed,
                CombatantType.Beast,
                CombatantType.None,
                beastAction.Value,
                0,
                0
            ));
        }
    }
}