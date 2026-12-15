using System.Collections.Generic;
using UnityEngine;
public class CombatantState
{
    public CombatantType combatantType { get; private set; }
    public int currentHP { get; private set; }
    public int baseDMG { get; private set; }

    public int currentDMG => Mathf.Max(0, baseDMG + GetTotalDamageModifier());
    public bool turnLost { get; private set; }
    public bool isDead => currentHP <= 0;

    private List<TemporaryEffect> activeEffects;

    public CombatantState(CombatantType type, int HP, int damage)
    {
        combatantType = type;
        currentHP = HP;
        baseDMG = damage;
        activeEffects = new List<TemporaryEffect>();
    }

    public void ApplyDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0)
            currentHP = 0;
    }

    public void LoseTurn()
    {
        turnLost = true;
    }

    public void ConsumeLostTurn()
    {
        turnLost = false;
    }

    public void AddTemporaryEffect(TemporaryEffect effect)
    {
        activeEffects.Add(effect);
    }

    public List<TemporaryEffect> GetEffectsSnapshot()
    {
        return new List<TemporaryEffect>(activeEffects);
    }

    public void EndTurn(List<TemporaryEffect> effectsAtStart)
    {
        foreach (TemporaryEffect effect in effectsAtStart)
        {
            if(!activeEffects.Contains(effect))
            {
                continue; // Skip if the effect is no longer active
            }

            if (!effect.ConsumeTurn())
            {
                activeEffects.Remove(effect);
            }
        }
    }

    private int GetTotalDamageModifier()
    {
        int totalModifier = 0;
        foreach (var effect in activeEffects)
        {
            totalModifier += effect.damageModifier;
        }
        return totalModifier;
    }
}
