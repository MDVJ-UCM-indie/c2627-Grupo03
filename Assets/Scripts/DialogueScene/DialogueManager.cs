using UnityEngine;
using Yarn.Unity;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private DialogueRunner _runner;
    [SerializeField] private HeroData _testHero;
    [SerializeField] private BeastData _testBeast;

    private async void Start()
    {
        LevelState level = GameManager.Instance.CurrentLevel;

        if (level.SelectedBeast == null)
        {
            level.SelectCharacters(_testHero, _testBeast);
        }

        BeastData beast = level.SelectedBeast;
        if (beast == null || string.IsNullOrEmpty(beast.YarnStartNode))
        {
            Debug.LogError("No beast selected or empty Yarn Start Node");
            return;
        }

        HeroData hero = level.SelectedHero;
        _runner.VariableStorage.SetValue("$heroName", hero.DisplayName);
        _runner.VariableStorage.SetValue("$beastName", beast.DisplayName);
        _runner.VariableStorage.SetValue("$heroRole", hero.Role.ToString());

        await _runner.RunDialogue(beast.YarnStartNode, destroyCancellationToken);
    }
}