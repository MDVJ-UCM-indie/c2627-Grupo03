using System.Collections;
using System.Text;
using UnityEngine;
using Yarn.Unity;

public class BattleDialogue : MonoBehaviour
{
    [SerializeField] private DialogueRunner _dialogueRunner;
    [SerializeField] private BattleManager _battleManager;
    [SerializeField] private BattleSetup _battleSetup;
    [SerializeField] private BattlePresentation _battlePresentation;

    private BeastAI beastAI;

    public void SetBeastAI(BeastAI ai)
    {
        beastAI = ai;
    }

    // BeastAI weights modification commands

    [YarnCommand("modify_beast_attack_weight")]
    public void ModifyBeastAttackWeight(int weight)
    {
        if (beastAI != null)
        {
            beastAI.ModifyAttackWeight(weight);
        }
        else
        {
            Debug.LogWarning("BeastAI reference is not set. Cannot modify attack weight.");
        }
    }

    [YarnCommand("modify_beast_defend_weight")]
    public void ModifyBeastDefendWeight(int weight)
    {
        if (beastAI != null)
        {
            beastAI.ModifyDefendWeight(weight);
        }
        else
        {
            Debug.LogWarning("BeastAI reference is not set. Cannot modify defend weight.");
        }
    }

    [YarnCommand("modify_beast_talk_weight")]
    public void ModifyBeastTalkWeight(int weight)
    {
        if (beastAI != null)
        {
            beastAI.ModifyTalkWeight(weight);
        }
        else
        {
            Debug.LogWarning("BeastAI reference is not set. Cannot modify talk weight.");
        }
    }

    // Battle commands

    [YarnCommand("start_battle")]
    public void StartBattle()
    {
        if (_battleSetup == null)
        {
            Debug.LogError("BattleSetup reference is missing.");
            return;
        }

        _battleSetup.StartBattle();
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

        SetYarnVariable("$hero_can_act", _battleManager.CanHeroAct);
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

        string heroAction = turn.heroAction?.ToString() ?? "";
        string beastAction = turn.beastAction?.ToString() ?? "";

        SetYarnVariable("$hero_action", heroAction);
        SetYarnVariable("$beast_action", beastAction);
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
