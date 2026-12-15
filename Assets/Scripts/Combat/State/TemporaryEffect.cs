using UnityEngine;

public class TemporaryEffect
{
    public int damageModifier { get; private set; }  
    public int remainingTurns { get; private set; }

    public TemporaryEffect(int dmgModifier, int duration)
    {
        damageModifier = dmgModifier;
        remainingTurns = Mathf.Max(1, duration);
    }

    public bool ConsumeTurn()
    {
        remainingTurns--;
        return remainingTurns > 0;
    }
}
