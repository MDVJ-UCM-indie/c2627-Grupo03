using UnityEngine;
using Yarn.Unity;

public class BattleSetup : MonoBehaviour
{
    [SerializeField] private HeroData _heroData;
    [SerializeField] private BeastData _beastData;
    [SerializeField] private BattleManager _battleManager;
    [SerializeField] private BattleDialogue _battleDialogue;
    [SerializeField] private DialogueRunner _dialogueRunner;

    private BeastAI beastAI;

    private void Awake()
    {
        //_heroData = GameManager.Instance.CurrentLevel.SelectedHero;
        //_beastData = GameManager.Instance.CurrentLevel.SelectedBeast;

        if (_heroData == null || _beastData == null ||
        _battleDialogue == null || _dialogueRunner == null)
        {
            Debug.LogError("BattleSetup has missing references.");
            enabled = false;
            return;
        }

        beastAI = new BeastAI(_beastData.Combat);
        _battleDialogue.SetBeastAI(beastAI);
        _dialogueRunner.VariableStorage.SetValue("$heroType", _heroData.Role.ToString());
    }

    private async void Start()
    {
        if (_dialogueRunner == null)
        {
            Debug.LogError("DialogueRunner reference is not set in BattleSetup.");
            enabled = false;
            return;
        }

        await _dialogueRunner.RunDialogue(_beastData.YarnStartNode);
    }

    public void StartBattle()
    {
        if (_battleManager == null)
        {
            Debug.LogError("BattleManager reference is missing.");
            return;
        }

        _battleManager.Initialize(_heroData, _beastData, beastAI);
    }
}
