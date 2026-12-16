using UnityEngine;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    private HeroData heroData;
    private BeastData beastData;
    private BeastAI beastAI;

    private CombatantState hero;
    private CombatantState beast;

    private BattleHistory battleHistory;
    private BattleResolver battleResolver;
    private BattleTurn preparedTurn;

    private BattlePhase currentPhase = BattlePhase.Finished;
    private bool battleEndReached; // Checks if an end condition has been reached (either combatant is dead or peaceful turn limit reached)
    public bool IsBattleFinished => currentPhase == BattlePhase.Finished; // Checks if the manager has reached the Finished phase, which indicates that the battle has concluded and no further actions can be taken.
    public bool CanHeroAct => currentPhase == BattlePhase.WaitingForHeroAction;

    public void Initialize(HeroData hData, BeastData bData, BeastAI bAI)
    {
        if (currentPhase != BattlePhase.Finished)
        {
            Debug.LogWarning("Cannot initialize battle: battle is already in progress.");
            return;
        }

        if (hData == null || bData == null || bAI == null)
        {
            Debug.LogError("Cannot initialize battle: missing combatant data.");
            return;
        }

        heroData = hData;
        beastData = bData;
        beastAI = bAI;
        hero = new CombatantState(CombatantType.Hero, heroData.Combat.MaxHealth, heroData.Combat.Damage);
        beast = new CombatantState(CombatantType.Beast, beastData.Combat.MaxHealth, beastData.Combat.Damage);
        battleHistory = new BattleHistory();
        battleResolver = new BattleResolver(battleHistory);
        preparedTurn = null;
        battleEndReached = false;
        currentPhase = BattlePhase.Initializing;
        ChangePhase(BattlePhase.PresentingBattleState);
    }

    public BattleStateSnapshot GetCurrentBattleState()
    {
        if (currentPhase != BattlePhase.PresentingBattleState)
        {
            Debug.LogWarning("Cannot get battle state: not in the correct phase.");
            return null;
        }

        return new BattleStateSnapshot(hero, beast);
    }

    public void OnBattleStatePresented()
    {
        if (currentPhase != BattlePhase.PresentingBattleState)
        {
            Debug.LogWarning("Cannot proceed after presenting battle state: not in the correct phase.");
            return;
        }

        if (hero.turnLost)
        {
            ChangePhase(BattlePhase.WaitingForForcedTurn);
        }
        else
        {
            ChangePhase(BattlePhase.WaitingForHeroAction);
        }
    }

    public BattleTurn PrepareBattleTurn(BattleAction action)
    {
        if (currentPhase != BattlePhase.WaitingForHeroAction)
        {
            Debug.LogWarning("Cannot prepare battle turn: not in the correct phase.");
            return null;
        }

        return PrepareTurn(action);
    }

    public BattleTurn PrepareForcedTurn()
    {
        if (currentPhase != BattlePhase.WaitingForForcedTurn)
        {
            Debug.LogWarning("Cannot prepare forced turn: not in the correct phase.");
            return null;
        }

        if (!hero.turnLost)
        {
            Debug.LogWarning("Cannot prepare forced turn: hero has not lost their turn.");
            return null;
        }

        return PrepareTurn(null);
    }

    public BattleResult ResolvePreparedTurn()
    {
        if (currentPhase != BattlePhase.PresentingActions)
        {
            Debug.LogWarning("Cannot resolve battle turn: not in the correct phase.");
            return null;
        }

        if (preparedTurn == null)
        {
            Debug.LogWarning("Cannot resolve battle turn: no prepared turn.");
            return null;
        }

        ChangePhase(BattlePhase.ResolvingTurn);

        BattleResult result = ResolveBattleTurn(preparedTurn.heroAction, preparedTurn.beastAction);

        preparedTurn = null;

        return result;
    }

    // This method is called when the results of the turn have been presented and the battle needs to proceed to the next phase.
    public void OnResultsPresented()
    {
        if (currentPhase != BattlePhase.PresentingResults)
        {
            Debug.LogWarning("Cannot proceed after results: not in the correct phase.");
            return;
        }

        if (battleEndReached)
        {
            ChangePhase(BattlePhase.Finished);
        }
        else
        {
            ChangePhase(BattlePhase.PresentingBattleState);
        }
    }

    private BattleTurn PrepareTurn(BattleAction? selectedHeroAction)
    {
        // Capture and consume lost turns
        bool heroLostTurn = hero.turnLost;
        bool beastLostTurn = beast.turnLost;

        if (heroLostTurn)
        {
            hero.ConsumeLostTurn();
        }

        if (beastLostTurn)
        {
            beast.ConsumeLostTurn();
        }

        // Determine actions
        BattleAction? heroAction = heroLostTurn ? null : selectedHeroAction;
        BattleAction? beastAction = null;

        if (!beastLostTurn)
        {
            if (heroLostTurn)
            {
                beastAction = beastData.ForcedBattleAction;
            }
            else
            {
                beastAction = beastAI.GetAction();
            }
        }

        preparedTurn = new BattleTurn(heroAction, beastAction);

        ChangePhase(BattlePhase.PresentingActions);

        return preparedTurn;
    }

    // This method resolves the turn based on the selected hero action and the beast's action, and returns the result of the turn.
    private BattleResult ResolveBattleTurn(BattleAction? heroAction, BattleAction? beastAction)
    {
        // Capture active effects at the start of the turn for both combatants
        List<TemporaryEffect> heroEffects = hero.GetEffectsSnapshot();
        List<TemporaryEffect> beastEffects = beast.GetEffectsSnapshot();

        // Resolve the turn
        BattleResult result = battleResolver.ResolveTurn(hero, beast, heroAction, beastAction);

        // Consume effects that existed at the start of the turn
        hero.EndTurn(heroEffects);
        beast.EndTurn(beastEffects);

        // Update peaceful turns counter based on the result of the turn
        UpdatePeacefulTurns(result);

        // Check if the battle has ended
        battleEndReached = CheckBattleEnd(result);

        // Present results
        ChangePhase(BattlePhase.PresentingResults);

        return result;
    }

    // ----------------
    // Helper functions
    // ----------------

    private void UpdatePeacefulTurns(BattleResult result)
    {
        bool damageOccurred = false;

        foreach(BattleEvent battleEvent in result.battleEvents)
        {
            if(battleEvent.eventType == BattleEventType.DamageReceived)
            {
                damageOccurred = true;
                break;
            }
        }

        if (damageOccurred)
        {
            battleHistory.ResetPeacefulTurns();
        }
        else
        {
            battleHistory.RegisterPeacefulTurn();
        }
    }

    private bool CheckBattleEnd(BattleResult result)
    {
        if (hero.isDead)
        {
            result.AddBattleEvent(new BattleEvent(
                BattleEventType.HeroDeath,
                CombatantType.None,
                hero.combatantType,
                BattleAction.None,
                0,
                0
            ));
        }

        if (beast.isDead)
        {
            result.AddBattleEvent(new BattleEvent(
                BattleEventType.BeastDeath,
                CombatantType.None,
                beast.combatantType,
                BattleAction.None,
                0,
                0
            ));
        }

        if (hero.isDead || beast.isDead)
        {
            return true;
        }

        if (battleHistory.HasReachedPeacefulTurnLimit())
        {
            result.AddBattleEvent(new BattleEvent(
                BattleEventType.PeacefulEnding,
                CombatantType.None,
                CombatantType.None,
                BattleAction.None,
                0,
                0
            ));

            return true;
        }

        return false;
    }

    private void ChangePhase(BattlePhase newPhase)
    {
        currentPhase = newPhase;
    }
}
