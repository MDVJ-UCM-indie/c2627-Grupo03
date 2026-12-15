using System.Collections;
using System.Text;
using UnityEngine;
using Yarn.Unity;

public class BattleDialogue : MonoBehaviour
{
    [SerializeField] private DialogueRunner _dialogueRunner;
    [SerializeField] private BattleManager _battleManager;
    [SerializeField] private BattleSetup _battleSetup;

    private BeastAI beastAI;

    public void SetBeastAI(BeastAI ai)
    {
        beastAI = ai;
    }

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

    [YarnCommand("resolve_hero_action")]
    public IEnumerator ResolveHeroAction(string action)
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            yield break;
        }

        if (!TryParseBattleAction(action, out BattleAction parsedAction))
        {
            Debug.LogWarning($"Unknown battle action: {action}");
            yield break;
        }

        BattleResult result = _battleManager.SelectHeroAction(parsedAction);

        ShowBattleResult(result);

        yield break;
    }

    [YarnCommand("resolve_with_no_hero_action")]
    public IEnumerator ResolveWithNoHeroAction()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            yield break;
        }

        BattleResult result = _battleManager.NoHeroAction();

        if (result == null)
        {
            Debug.LogWarning("Expected an automatic battle result, but BattleManager returned null.");
            yield break;
        }

        ShowBattleResult(result);
        yield break;
    }
    
    [YarnCommand("continue_after_results")]
    public IEnumerator ContinueAfterResults()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is not set in BattleDialogue.");
            yield break;
        }

        _battleManager.OnResultsPresented();

        SetYarnVariable("$hero_can_act", _battleManager.CanHeroAct);
        SetYarnVariable("$battle_finished", _battleManager.IsBattleFinished);

        yield break;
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

    private string FormatBattleEvent(BattleEvent battleEvent)
    {
        string combatant = battleEvent.target.ToString();

        switch(battleEvent.eventType)
        {
            case BattleEventType.DamageReceived:
                return $"{combatant} recibió {battleEvent.value} puntos de daño.";
            case BattleEventType.AttackBlocked:
                return $"{combatant} bloqueó un ataque.";
            case BattleEventType.TurnLost:
                return $"{combatant} perdió su próximo turno.";
            case BattleEventType.StatsDebuffed:
                return $"El ataque de {combatant} fue debilitado en {battleEvent.value} puntos por {battleEvent.duration} turnos.";
            case BattleEventType.HeroDeath:
                return $"El héroe ha sido derrotado.";
            case BattleEventType.BeastDeath:
                return $"La bestia ha sido derrotada.";
            case BattleEventType.PeacefulEnding:
                return $"La batalla terminó de forma pacífica.";
            default:
                return $"Evento desconocido para {combatant}.";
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
