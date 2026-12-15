using UnityEngine;

public class BeastAI
{
    private int initialAttackWeight;
    private int initialDefendWeight;
    private int initialTalkWeight;

    private int attackWeight;

    private int defendWeight;

    private int talkWeight;

    public BeastAI(CombatProfile combatProfile)
    {
        if (combatProfile == null)
        {
            throw new System.ArgumentNullException(nameof(combatProfile), "CombatProfile cannot be null.");
        }
        initialAttackWeight = Mathf.Max(0, combatProfile.AttackWeight);
        initialDefendWeight = Mathf.Max(0, combatProfile.DefendWeight);
        initialTalkWeight = Mathf.Max(0, combatProfile.DialogueWeight);

        ResetWeights();
    }

    public BattleAction GetAction()
    {
        int totalWeight = attackWeight + defendWeight + talkWeight;

        if (totalWeight <= 0)
        {
            ResetWeights();
            totalWeight = attackWeight + defendWeight + talkWeight;
        }

        if (totalWeight <= 0)
        {
            Debug.LogWarning("All action weights are zero. Defaulting to Attack.");
            return BattleAction.Attack;
        }

        int randomValue = Random.Range(0, totalWeight);

        if (randomValue < attackWeight)
        {
            return BattleAction.Attack;
        }
        else if (randomValue < attackWeight + defendWeight)
        {
            return BattleAction.Defend;
        }
        else
        {
            return BattleAction.Talk;
        }
    }

    public void ModifyAttackWeight(int amount)
    {
        attackWeight = Mathf.Max(0, attackWeight + amount);
    }

    public void ModifyDefendWeight(int amount)
    {
        defendWeight = Mathf.Max(0, defendWeight + amount);
    }

    public void ModifyTalkWeight(int amount)
    {
        talkWeight = Mathf.Max(0, talkWeight + amount);
    }

    public void ResetWeights()
    {
        attackWeight = initialAttackWeight;
        defendWeight = initialDefendWeight;
        talkWeight = initialTalkWeight;
    }
}
