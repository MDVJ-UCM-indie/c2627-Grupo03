using UnityEngine;

[CreateAssetMenu(fileName = "NewBeast", menuName = "Game/Beast")]
public class BeastData : CharacterData
{
    [SerializeField] private string _yarnStartNode;
    [SerializeField] private BattleAction _forcedBattleAction;

    public string YarnStartNode => _yarnStartNode;
    public BattleAction ForcedBattleAction => _forcedBattleAction;
}