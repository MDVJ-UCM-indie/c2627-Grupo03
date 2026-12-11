using UnityEngine;

[System.Serializable]
public class CombatProfile
{
    [SerializeField] private int _maxHealth = 6;
    [SerializeField] private int _damage = 2;
    [SerializeField] private int _attackWeight = 3;
    [SerializeField] private int _defendWeight = 3;
    [SerializeField] private int _dialogueWeight = 3;

    public int MaxHealth { get { return _maxHealth; } }
    public int Damage { get { return _damage; } }
    public int AttackWeight { get { return _attackWeight; } }
    public int DefendWeight { get { return _defendWeight; } }
    public int DialogueWeight { get { return _dialogueWeight; } }
}