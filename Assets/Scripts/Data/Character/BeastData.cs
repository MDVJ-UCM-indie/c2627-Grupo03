using UnityEngine;

[CreateAssetMenu(fileName = "NewBeast", menuName = "Game/Beast")]
public class BeastData : CharacterData
{
    [SerializeField] private BeastRole _role;
    public BeastRole Role { get { return _role; } }
    [SerializeField] private string _yarnStartNode;
    [SerializeField] private BattleAction _forcedBattleAction;
    [SerializeField] private BeastTextPools _textPools;

    public string YarnStartNode => _yarnStartNode;
    public BattleAction ForcedBattleAction => _forcedBattleAction;
    public BeastTextPools TextPools => _textPools;
}