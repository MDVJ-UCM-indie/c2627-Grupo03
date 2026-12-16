public class BattleResolver
{
    private BattleHistory battleHistory;

    public BattleResolver(BattleHistory history)
    {
        battleHistory = history;
    }
    public BattleResult ResolveTurn(CombatantState hero, CombatantState beast, BattleAction? heroAction, BattleAction? beastAction)
    {
        BattleResult battleResult = new BattleResult();

        // 1. Check if either combatant has not performed an action. If so, resolve the turn with a single action or don't do anything if both are null.
        if (heroAction == null && beastAction == null)
        {
            // Nothing to resolve, the turn passes without any action.
        }
        else if (heroAction != null && beastAction == null)
        {
            ResolveSingleAction(hero, beast, heroAction.Value, battleResult);
        }
        else if (heroAction == null && beastAction != null)
        {
            ResolveSingleAction(beast, hero, beastAction.Value, battleResult);
        }
        else
        {
            // 2. If both combatants have performed an action, resolve the turn based on the actions taken.
            switch(heroAction, beastAction)
            {
                case (BattleAction.Attack, BattleAction.Attack):
                    ResolveAttackVsAttack(hero, beast, battleResult);
                    break;
                case (BattleAction.Attack, BattleAction.Defend):
                    ResolveAttackVsDefend(hero, beast, battleResult);
                    break;
                case (BattleAction.Attack, BattleAction.Talk):
                    ResolveAttackVsTalk(hero, beast, battleResult);
                    break;
                case (BattleAction.Defend, BattleAction.Attack):
                    ResolveAttackVsDefend(beast, hero, battleResult);
                    break;
                case (BattleAction.Defend, BattleAction.Defend):
                    // Both combatants defend, nothing happens
                    break;
                case (BattleAction.Defend, BattleAction.Talk):
                    ResolveTalkVsDefend(beast, hero, battleResult);
                    break;
                case (BattleAction.Talk, BattleAction.Attack):
                    ResolveAttackVsTalk(beast, hero, battleResult);
                    break;
                case (BattleAction.Talk, BattleAction.Defend):
                    ResolveTalkVsDefend(hero, beast, battleResult);
                    break;
                case (BattleAction.Talk, BattleAction.Talk):
                    // Both combatants talk, nothing happens
                    break;
            }
            
        }
        // 3. Update the attack streaks for both combatants based on the actions taken.
        UpdateAttackStreak(hero, heroAction, beastAction, battleResult);
        UpdateAttackStreak(beast, beastAction, heroAction, battleResult);

        return battleResult;
    }
    
    private void ResolveSingleAction (CombatantState actor, CombatantState target, BattleAction action, BattleResult battleResult)
    {
        switch (action)
        {
            case BattleAction.Attack:
                target.ApplyDamage(actor.currentDMG);

                battleResult.AddBattleEvent(new BattleEvent(
                    BattleEventType.DamageReceived,
                    actor.combatantType,
                    target.combatantType,
                    BattleAction.None,
                    actor.currentDMG,
                    0
                ));

                break;
            case BattleAction.Defend:
                break;
            case BattleAction.Talk:
                target.AddTemporaryEffect(new TemporaryEffect(-1, 1));

                battleResult.AddBattleEvent(new BattleEvent(
                    BattleEventType.StatsDebuffed,
                    actor.combatantType,
                    target.combatantType,
                    BattleAction.None,
                    -1,
                    1
                ));
                break;
        }
    }

    private void ResolveAttackVsAttack(CombatantState hero, CombatantState beast, BattleResult battleResult)
    {
        // Both combatants attack each other
        hero.ApplyDamage(beast.currentDMG);
        beast.ApplyDamage(hero.currentDMG);


        battleResult.AddBattleEvent(new BattleEvent(
            BattleEventType.DamageReceived,
            hero.combatantType,
            beast.combatantType,
            BattleAction.None,
            beast.currentDMG,
            0
        ));

        battleResult.AddBattleEvent(new BattleEvent(
            BattleEventType.DamageReceived,
            beast.combatantType,
            hero.combatantType,
            BattleAction.None,
            hero.currentDMG,
            0
        ));
    }

    private void ResolveAttackVsDefend(CombatantState attacker, CombatantState defender, BattleResult battleResult)
    {
        battleResult.AddBattleEvent(new BattleEvent(
            BattleEventType.AttackBlocked,
            defender.combatantType,
            attacker.combatantType,
            BattleAction.None,
            0,
            0
        ));
    }

    private void ResolveAttackVsTalk(CombatantState attacker, CombatantState talker, BattleResult battleResult)
    {
        talker.ApplyDamage(attacker.currentDMG);

        battleResult.AddBattleEvent(new BattleEvent(
            BattleEventType.DamageReceived,
            attacker.combatantType,
            talker.combatantType,
            BattleAction.None,
            attacker.currentDMG,
            0
        ));
    }

    private void ResolveTalkVsDefend(CombatantState talker, CombatantState defender, BattleResult battleResult)
    {
        defender.LoseTurn();
        defender.AddTemporaryEffect(new TemporaryEffect(-1, 2));

        battleResult.AddBattleEvent(new BattleEvent(
            BattleEventType.TurnLost,
            defender.combatantType,
            CombatantType.None,
            BattleAction.None,
            0,
            0
        ));

        battleResult.AddBattleEvent(new BattleEvent(
            BattleEventType.StatsDebuffed,
            talker.combatantType,
            defender.combatantType,
            BattleAction.None,
            -1,
            2
        ));
    }

    private void UpdateAttackStreak(CombatantState attacker, BattleAction? attackerAction, BattleAction? defenderAction, BattleResult battleResult)
    {
        if (attackerAction == BattleAction.Attack && defenderAction == BattleAction.Defend)
        {
            battleHistory.RegisterBlock(attacker.combatantType);
            if (battleHistory.HasReachedBlockLimit(attacker.combatantType))
            {
                // The attacker has been blocked twice in a row, they lose their next turn
                attacker.LoseTurn();

                battleResult.AddBattleEvent(new BattleEvent(
                    BattleEventType.TurnLost,
                    attacker.combatantType,
                    CombatantType.None,
                    BattleAction.None,
                    0,
                    0
                ));

                battleHistory.ResetStreak(attacker.combatantType);
            }
        }
        else
        {
            // The attacker was not blocked, reset the block streak
            battleHistory.ResetStreak(attacker.combatantType);
        }
    }
}
