using UnityEngine;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private HeroData _testHero;
    [SerializeField] private BeastData _testBeast;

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
    private bool started;
    private bool battleHappened;
    public bool IsBattleFinished => currentPhase == BattlePhase.Finished; // Checks if the manager has reached the Finished phase, which indicates that the battle has concluded and no further actions can be taken.
    public bool CanHeroAct => currentPhase == BattlePhase.WaitingForHeroAction;

    public void Prepare()
    {
        LevelState level = GameManager.Instance.CurrentLevel;
        HeroData hData = level.SelectedHero != null ? level.SelectedHero : _testHero;
        BeastData bData = level.SelectedBeast != null ? level.SelectedBeast : _testBeast;

        if (started && currentPhase != BattlePhase.Finished)
        {
            Debug.LogWarning("Cannot prepare battle: battle is already in progress.");
            return;
        }

        if (hData == null || bData == null)
        {
            Debug.LogError("Cannot prepare battle: missing combatant data.");
            return;
        }

        heroData = hData;
        beastData = bData;
        beastAI = new BeastAI(beastData.Combat);
        hero = new CombatantState(CombatantType.Hero, heroData.Combat.MaxHealth, heroData.Combat.Damage);
        beast = new CombatantState(CombatantType.Beast, beastData.Combat.MaxHealth, beastData.Combat.Damage);
        battleHistory = new BattleHistory();
        battleResolver = new BattleResolver(battleHistory);
        preparedTurn = null;
        battleEndReached = false;
        started = false;
        battleHappened = false;
        currentPhase = BattlePhase.Finished;
    }

    public void ModifyBeastWeight(BattleAction action, int amount)
    {
        if (beastAI == null)
        {
            Debug.LogWarning("Battle not prepared. Cannot modify beast weight.");
            return;
        }

        switch (action)
        {
            case BattleAction.Attack:
                beastAI.ModifyAttackWeight(amount);
                break;
            case BattleAction.Defend:
                beastAI.ModifyDefendWeight(amount);
                break;
            case BattleAction.Talk:
                beastAI.ModifyTalkWeight(amount);
                break;
        }
    }

    public void StartBattle()
    {
        if (hero == null || beast == null)
        {
            Debug.LogError("Cannot start battle: Prepare was not called.");
            return;
        }

        if (started)
        {
            Debug.LogWarning("Cannot start battle: it already started.");
            return;
        }

        started = true;
        battleHappened = true;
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
            started = false;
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

        foreach (BattleEvent battleEvent in result.battleEvents)
        {
            if (battleEvent.eventType == BattleEventType.DamageReceived)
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

    public LevelOutcome GetOutcome()
    {
        if (!battleHappened)
        {
            return LevelOutcome.NoBattle;
        }

        if (hero.isDead)
        {
            return LevelOutcome.BeastWins;
        }

        if (beast.isDead)
        {
            return LevelOutcome.HeroWins;
        }

        return LevelOutcome.NoBattle;
    }
}