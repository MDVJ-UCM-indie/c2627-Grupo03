using System.Collections;
using System.Text;
using UnityEngine;
using Yarn.Unity;

public class BattleDialogue : MonoBehaviour
{
    [SerializeField] private DialogueRunner _dialogueRunner;
    [SerializeField] private BattleManager _battleManager;
    [SerializeField] private BattlePresentation _battlePresentation;
    private TextPoolSelector _textPoolSelector = new();

    // BeastAI weights modification commands

    [YarnCommand("modify_beast_attack_weight")]
    public void ModifyBeastAttackWeight(int weight)
    {
        _battleManager.ModifyBeastWeight(BattleAction.Attack, weight);
    }

    [YarnCommand("modify_beast_defend_weight")]
    public void ModifyBeastDefendWeight(int weight)
    {
        _battleManager.ModifyBeastWeight(BattleAction.Defend, weight);
    }

    [YarnCommand("modify_beast_talk_weight")]
    public void ModifyBeastTalkWeight(int weight)
    {
        _battleManager.ModifyBeastWeight(BattleAction.Talk, weight);
    }

    // Battle commands

    [YarnCommand("start_battle")]
    public void StartBattle()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is missing.");
            return;
        }

        _battleManager.StartBattle();
    }

    [YarnCommand("present_battle_state")]
    public void PresentBattleState()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            return;
        }
        BattleStateSnapshot snapshot = _battleManager.GetCurrentBattleState();

        if (snapshot == null)
        {
            Debug.LogWarning("BattleManager returned a null battle state snapshot.");
            return;
        }

        string formattedState = FormatBattleState(snapshot);
        SetYarnVariable("$battle_state_text", formattedState);
    }

    [YarnCommand("battle_state_presented")]
    public void BattleStatePresented()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            return;
        }
        _battleManager.OnBattleStatePresented();

        bool canHeroAct = _battleManager.CanHeroAct;

        SetYarnVariable("$hero_can_act", canHeroAct);

        if(!canHeroAct)
        {
            return;
        }

        HeroTextPools pools = GameManager.Instance.CurrentLevel.SelectedHero.TextPools;

        SetYarnVariable(
            "$hero_attack_option",
            _textPoolSelector.SelectRandomText(pools.AttackOptionPool)
        );

        SetYarnVariable(
            "$hero_defend_option",
            _textPoolSelector.SelectRandomText(pools.DefendOptionPool)
        );

        SetYarnVariable(
            "$hero_talk_option",
            _textPoolSelector.SelectRandomText(pools.TalkOptionPool)
        );
    }

    [YarnCommand("prepare_hero_action")]
    public void PrepareHeroAction(string action)
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            return;

        }

        if (!TryParseBattleAction(action, out BattleAction parsedAction))
        {
            Debug.LogWarning($"Unknown battle action: {action}");
            return;
        }

        BattleTurn turn = _battleManager.PrepareBattleTurn(parsedAction);

        ShowPreparedActions(turn);

        return;
    }

    [YarnCommand("prepare_with_no_hero_action")]
    public void PrepareWithNoHeroAction()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            return;
        }

        BattleTurn turn = _battleManager.PrepareForcedTurn();

        ShowPreparedActions(turn);

        return;
    }

    [YarnCommand("resolve_turn")]
    public void ResolveTurn()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            return;
        }

        BattleResult result = _battleManager.ResolvePreparedTurn();

        ShowBattleResult(result);

        return;
    }

    [YarnCommand("continue_after_results")]
    public void ContinueAfterResults()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            return;
        }

        _battleManager.OnResultsPresented();

        SetYarnVariable("$hero_can_act", _battleManager.CanHeroAct);
        SetYarnVariable("$battle_finished", _battleManager.IsBattleFinished);

        return;
    }

    // Animation commands

    [YarnCommand("play_animation")]
    public IEnumerator PlayAnimation(string combatant, string action)
    {
        if (!System.Enum.TryParse(combatant, true, out CombatantType combatantType) ||
            combatantType == CombatantType.None)
        {
            Debug.LogError($"Invalid combatant: {combatant}");
            yield break;
        }

        if (!System.Enum.TryParse(action, true, out BattleAction battleAction) ||
            battleAction == BattleAction.None)
        {
            Debug.LogError($"Invalid battle action: {action}");
            yield break;
        }

        if (_battlePresentation == null)
        {
            Debug.LogError("BattlePresentation reference is missing.");
            yield break;
        }

        yield return _battlePresentation.PlayAnimation(combatantType, battleAction);
    }

    [YarnCommand("play_animation_turn_lost")]
    public IEnumerator PlayAnimationTurnLost(string combatant)
    {
        if (!System.Enum.TryParse(combatant, true, out CombatantType combatantType) ||
            combatantType == CombatantType.None)
        {
            Debug.LogError($"Invalid combatant: {combatant}");
            yield break;
        }

        if (_battlePresentation == null)
        {
            Debug.LogError("BattlePresentation reference is missing.");
            yield break;
        }

        yield return _battlePresentation.PlayTurnLost(combatantType);
    }

    // ----------------
    // Helper functions
    // ----------------

    private bool TryParseBattleAction(string actionString, out BattleAction action)
    {
        switch (actionString.ToLower())
        {
            case "attack":
                action = BattleAction.Attack;
                return true;
            case "defend":
                action = BattleAction.Defend;
                return true;
            case "talk":
                action = BattleAction.Talk;
                return true;
            default:
                Debug.LogWarning($"Unknown battle action: {actionString}");
                action = default;
                return false;
        }
    }

    private void ShowPreparedActions(BattleTurn turn)
    {
        if (turn == null)
        {
            Debug.LogWarning("No prepared turn to show.");
            return;
        }

        BattleAction? heroAction = turn.heroAction;
        BattleAction? beastAction = turn.beastAction;

        SetYarnVariable("$hero_action", heroAction?.ToString() ?? "");
        SetYarnVariable("$beast_action", beastAction?.ToString() ?? "");

        if (heroAction.HasValue)
        {
            HeroTextPools heroPools = GameManager.Instance.CurrentLevel.SelectedHero.TextPools;
            switch (heroAction.Value)
            {
                case BattleAction.Attack:
                    SetYarnVariable("$hero_dialogue", _textPoolSelector.SelectRandomText(heroPools.AttackDialoguePool));
                    break;
                case BattleAction.Defend:
                    SetYarnVariable("$hero_dialogue", _textPoolSelector.SelectRandomText(heroPools.DefendDialoguePool));
                    break;
                case BattleAction.Talk:
                    SetYarnVariable("$hero_dialogue", _textPoolSelector.SelectRandomText(heroPools.TalkDialoguePool));
                    break;
            }
        }

        if (beastAction.HasValue)
        {
            BeastTextPools beastPools = GameManager.Instance.CurrentLevel.SelectedBeast.TextPools;
            switch (beastAction.Value)
            {
                case BattleAction.Attack:
                    SetYarnVariable("$beast_dialogue", _textPoolSelector.SelectRandomText(beastPools.AttackDialoguePool));
                    break;
                case BattleAction.Defend:
                    SetYarnVariable("$beast_dialogue", _textPoolSelector.SelectRandomText(beastPools.DefendDialoguePool));
                    break;
                case BattleAction.Talk:
                    SetYarnVariable("$beast_dialogue", _textPoolSelector.SelectRandomText(beastPools.TalkDialoguePool));
                    break;
            }
        }
    }

    private void ShowBattleResult(BattleResult result)
    {
        if (result == null)
        {
            Debug.LogWarning("BattleManager returned a null battle result.");
            return;
        }

        StringBuilder text = new StringBuilder();

        foreach (BattleEvent battleEvent in result.battleEvents)
        {
            if (text.Length > 0)
            {
                text.AppendLine();
            }

            text.Append(FormatBattleEvent(battleEvent));
        }

        if (text.Length == 0)
        {
            text.Append("No ocurrió nada en la batalla.");
        }

        SetYarnVariable("$battle_result_text", text.ToString());
    }

    private string FormatBattleState(BattleStateSnapshot snapshot)
    {
        StringBuilder text = new StringBuilder();
        text.AppendLine($"HP del héroe: {snapshot.heroHP}");
        text.AppendLine($"HP de la bestia: {snapshot.beastHP}");
        if (snapshot.heroTurnLost)
        {
            text.AppendLine("El héroe perdió su próximo turno.");
        }
        if (snapshot.beastTurnLost)
        {
            text.AppendLine("La bestia perdió su próximo turno.");
        }
        if (snapshot.heroEffects.Count > 0)
        {
            text.AppendLine("Efectos activos en el héroe:");
            foreach (var effect in snapshot.heroEffects)
            {
                text.AppendLine($"- Modificador de daño: {effect.damageModifier}, Turnos restantes: {effect.remainingTurns}");
            }
        }
        if (snapshot.beastEffects.Count > 0)
        {
            text.AppendLine("Efectos activos en la bestia:");
            foreach (var effect in snapshot.beastEffects)
            {
                text.AppendLine($"- Modificador de daño: {effect.damageModifier}, Turnos restantes: {effect.remainingTurns}");
            }
        }
        return text.ToString();
    }

    private string FormatBattleEvent(BattleEvent battleEvent)
    {
        string source = battleEvent.source.ToString();
        string target = battleEvent.target.ToString();

        switch (battleEvent.eventType)
        {
            case BattleEventType.DamageReceived:
                return $"{target} recibió {battleEvent.value} puntos de daño.";
            case BattleEventType.AttackBlocked:
                return $"{source} bloqueó un ataque.";
            case BattleEventType.TurnLost:
                return $"{source} perdió su próximo turno.";
            case BattleEventType.StatsDebuffed:
                return $"El ataque de {target} fue debilitado en {battleEvent.value} puntos por {battleEvent.duration} turnos.";
            case BattleEventType.HeroDeath:
                return $"El héroe ha sido derrotado.";
            case BattleEventType.BeastDeath:
                return $"La bestia ha sido derrotada.";
            case BattleEventType.PeacefulEnding:
                return $"La batalla terminó de forma pacífica.";
            default:
                return $"Evento desconocido.";
        }
    }

    private void SetYarnVariable(string variableName, bool value)
    {
        if (_dialogueRunner == null)
        {
            Debug.LogError("DialogueRunner reference is not set in BattleDialogue.");
            return;
        }
        _dialogueRunner.VariableStorage.SetValue(variableName, value);
    }
    private void SetYarnVariable(string variableName, string value)
    {
        if (_dialogueRunner == null)
        {
            Debug.LogError("DialogueRunner reference is not set in BattleDialogue.");
            return;
        }
        _dialogueRunner.VariableStorage.SetValue(variableName, value);
    }
}