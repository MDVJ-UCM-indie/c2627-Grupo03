using System;
using UnityEngine;

[Serializable]
public class TextEntry
{
    [SerializeField] private TextId _id;
    [SerializeField] private Filter<HeroRole> _heroRole;
    [SerializeField] private Filter<BeastRole> _beastRole;
    [SerializeField] private Filter<LevelOutcome> _outcome;
    [SerializeField] private Filter<BattleAction> _heroAction;
    [SerializeField] private Filter<BattleAction> _beastAction;
    [SerializeField] private Filter<Professor> _professor;
    [SerializeField] private bool _useSelectedOptionIndex;
    [SerializeField] private int _selectedOptionIndex;
    [SerializeField] private TextPool _pool;

    public TextPool Pool { get { return _pool; } }

    public bool Matches(TextQuery query)
    {
        if (_id != query.Id)
        {
            return false;
        }

        if (!_heroRole.Matches(query.HeroRole))
        {
            return false;
        }

        if (!_beastRole.Matches(query.BeastRole))
        {
            return false;
        }

        if (!_outcome.Matches(query.Outcome))
        {
            return false;
        }

        if (!_heroAction.Matches(query.HeroAction))
        {
            return false;
        }

        if (!_beastAction.Matches(query.BeastAction))
        {
            return false;
        }

        if (!_professor.Matches(query.Professor))
        {
            return false;
        }

        if (_useSelectedOptionIndex && query.SelectedOptionIndex != _selectedOptionIndex)
        {
            return false;
        }

        return true;
    }
}