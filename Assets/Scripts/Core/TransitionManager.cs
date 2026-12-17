using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup _content;
    [SerializeField] private TMP_Text _label;
    [SerializeField] private TextTable _table;
    [SerializeField] private float _holdTime = 3f;
    [SerializeField] private float _fadeOutTime = 1f;
    [SerializeField] private float _charactersPerSecond = 40f;

    private void Start()
    {
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        GameManager manager = GameManager.Instance;
        string target = manager.TransitionTarget;
        bool capture = manager.CurrentTransition == TransitionId.ToEvaluation;

        _content.alpha = 1f;
        yield return Type(Format(GetText(manager), manager.CurrentLevel));

        yield return new WaitForSecondsRealtime(_holdTime);

        if (!capture)
        {
            yield return Fade(1f, 0f, _fadeOutTime);
        }

        manager.GoTo(target, capture);
    }

    private IEnumerator Type(string text)
    {
        _label.text = text;
        _label.maxVisibleCharacters = 0;
        _label.ForceMeshUpdate();

        int total = _label.textInfo.characterCount;
        float elapsed = 0f;

        while (_label.maxVisibleCharacters < total)
        {
            elapsed += Time.unscaledDeltaTime;
            _label.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(elapsed * _charactersPerSecond));
            yield return null;
        }

        _label.maxVisibleCharacters = total;
    }

    private IEnumerator Fade(float from, float to, float time)
    {
        float elapsed = 0f;
        while (elapsed < time)
        {
            elapsed += Time.unscaledDeltaTime;
            _content.alpha = Mathf.Lerp(from, to, elapsed / time);
            yield return null;
        }
        _content.alpha = to;
    }

    private string GetText(GameManager manager)
    {
        LevelState level = manager.CurrentLevel;

        TextQuery query = new()
        {
            Id = ToTextId(manager.CurrentTransition),
            Outcome = level.Outcome
        };

        if (level.SelectedHero != null)
        {
            query.HeroRole = level.SelectedHero.Role;
        }

        if (level.SelectedBeast != null)
        {
            query.BeastRole = level.SelectedBeast.Role;
        }

        return _table.Pick(query);
    }

    private TextId ToTextId(TransitionId transition)
    {
        return transition switch
        {
            TransitionId.Intro => TextId.TransitionIntro,
            TransitionId.ToDialogue => TextId.TransitionToDialogue,
            TransitionId.ToEvaluation => TextId.TransitionToEvaluation,
            _ => TextId.TransitionEndDay,
        };
    }

    private string Format(string text, LevelState level)
    {
        Dictionary<string, string> values = new();

        if (level.SelectedHero != null)
        {
            values["heroName"] = level.SelectedHero.DisplayName;
            values["heroRole"] = level.SelectedHero.RoleDisplayName;
        }

        if (level.SelectedBeast != null)
        {
            values["beastName"] = level.SelectedBeast.DisplayName;
        }

        foreach (KeyValuePair<string, string> pair in values)
        {
            text = text.Replace("{" + pair.Key + "}", pair.Value);
        }

        return text;
    }
}