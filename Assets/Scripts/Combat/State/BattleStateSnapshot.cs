using UnityEngine;
using System.Collections.Generic;

public class BattleStateSnapshot
{
    public int heroHP { get; private set; }
    public int beastHP { get; private set; }

    public bool heroTurnLost { get; private set; }
    public bool beastTurnLost { get; private set; }

    public List<TemporaryEffect> heroEffects { get; private set; }
    public List<TemporaryEffect> beastEffects { get; private set; }

    public BattleStateSnapshot(CombatantState heroState, CombatantState beastState)
    {
        heroHP = heroState.currentHP;
        beastHP = beastState.currentHP;
        heroTurnLost = heroState.turnLost;
        beastTurnLost = beastState.turnLost;
        heroEffects = new List<TemporaryEffect>(heroState.GetEffectsSnapshot());
        beastEffects = new List<TemporaryEffect>(beastState.GetEffectsSnapshot());
    }
}
