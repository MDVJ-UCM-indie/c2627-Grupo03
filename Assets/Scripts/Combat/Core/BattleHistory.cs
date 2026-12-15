public class BattleHistory
{
    private int heroGotBlockedCount;
    private int beastGotBlockedCount;
    private int peacefulTurns;

    // Block tracking methods

    public void RegisterBlock(CombatantType combatantType)
    {
        if (combatantType == CombatantType.Hero)
        {
            heroGotBlockedCount++;
        }
        else if (combatantType == CombatantType.Beast)
        {
            beastGotBlockedCount++;
        }
    }

    public void ResetStreak(CombatantType combatantType)
    {
        if (combatantType == CombatantType.Hero)
        {
            heroGotBlockedCount = 0;
        }
        else if (combatantType == CombatantType.Beast)
        {
            beastGotBlockedCount = 0;
        }
    }

    public bool HasReachedBlockLimit(CombatantType combatantType)
    {
        if (combatantType == CombatantType.Hero)
        {
            return heroGotBlockedCount >= 2;
        }
        else if (combatantType == CombatantType.Beast)
        {
            return beastGotBlockedCount >= 2;
        }
        return false;
    }

    // Peaceful turn tracking methods
    public void RegisterPeacefulTurn()
    {
        peacefulTurns++;
    }

    public void ResetPeacefulTurns()
    {
        peacefulTurns = 0;
    }

    public bool HasReachedPeacefulTurnLimit()
    {
        return peacefulTurns >= 5;
    }
}
