using UnityEngine;

[CreateAssetMenu(fileName = "NewBeast", menuName = "Game/Beast")]
public class BeastData : CharacterData
{
    [SerializeField] private string _yarnStartNode;

    public string YarnStartNode => _yarnStartNode;
}