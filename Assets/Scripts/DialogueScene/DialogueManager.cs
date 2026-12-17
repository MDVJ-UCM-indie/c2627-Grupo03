using UnityEngine;
using Yarn.Unity;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private DialogueRunner _runner;
    [SerializeField] private BattleManager _battleManager;
    [SerializeField] private HeroData _testHero;
    [SerializeField] private BeastData _testBeast;

    private async void Start()
    {
        LevelState level = GameManager.Instance.CurrentLevel;

        if (level.SelectedBeast == null)
        {
            level.SelectCharacters(_testHero, _testBeast);
        }

        HeroData hero = level.SelectedHero;
        BeastData beast = level.SelectedBeast;

        if (hero == null || beast == null || string.IsNullOrEmpty(beast.YarnStartNode))
        {
            Debug.LogError("No hero or beast selected, or empty Yarn Start Node");
            return;
        }

        _runner.VariableStorage.SetValue("$heroName", hero.DisplayName);
        _runner.VariableStorage.SetValue("$beastName", beast.DisplayName);
        _runner.VariableStorage.SetValue("$heroRole", hero.Role.ToString());

        _battleManager.Prepare();

        await _runner.RunDialogue(beast.YarnStartNode, destroyCancellationToken);
        level.Outcome = _battleManager.GetOutcome();

        GameManager.Instance.NextScene();
    }
}