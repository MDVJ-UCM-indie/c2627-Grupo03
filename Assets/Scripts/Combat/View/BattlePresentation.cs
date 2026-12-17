
using System.Collections;
using UnityEngine;

public class BattlePresentation : MonoBehaviour
{
    [Header("Combatant Views")]
    [SerializeField] private CombatantView _heroView;
    [SerializeField] private CombatantView _beastView;


    private void Start()
    {
        HeroData selectedHero = GameManager.Instance.CurrentLevel.SelectedHero;
        BeastData selectedBeast = GameManager.Instance.CurrentLevel.SelectedBeast;

        if (selectedHero != null && selectedHero.Sprite != null)
        {
            _heroView.Initialize(selectedHero.Sprite);
        }
        else
        {
            Debug.LogWarning("Selected hero or hero sprite is null - using fallback.");
        }

        if (selectedBeast != null && selectedBeast.Sprite != null)
        {
            _beastView.Initialize(selectedBeast.Sprite);
        }
        else
        {
            Debug.LogWarning("Selected beast or beast sprite is null - using fallback.");
        }
    }


    public IEnumerator PlayAnimation(CombatantType combatant, BattleAction action)
    {
        CombatantView view = GetCombatantView(combatant);

        if (view == null)
            yield break;

        switch (action)
        {
            case BattleAction.Attack:
                yield return view.PlayAttack();
                break;

            case BattleAction.Defend:
                yield return view.PlayDefend();
                break;

            case BattleAction.Talk:
                yield return view.PlayTalk();
                break;

            default:
                Debug.LogWarning($"No animation defined for action: {action}");
                break;
        }
    }

    public IEnumerator PlayTurnLost(CombatantType combatant)
    {
        CombatantView view = GetCombatantView(combatant);

        if (view == null)
            yield break;

        yield return view.PlayTurnLost();
    }

    private CombatantView GetCombatantView(CombatantType combatant)
    {
        switch (combatant)
        {
            case CombatantType.Hero:
                return _heroView;

            case CombatantType.Beast:
                return _beastView;

            default:
                Debug.LogWarning($"No CombatantView found for: {combatant}");
                return null;
        }
    }
}
