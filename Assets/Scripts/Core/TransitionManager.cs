using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Yarn.Unity;

public class TransitionManager : MonoBehaviour
{
    [SerializeField] private DialogueRunner _runner;
    [SerializeField] private CanvasGroup _content;
    [SerializeField] private TextTable _table;
    [SerializeField] private TMP_Text _lineText;
    [SerializeField] private CanvasGroup _lineGroup;
    [SerializeField] private string _startNode = "Transition";
    [SerializeField] private float _fadeOutTime = 1f;

    private async void Start()
    {
        GameManager manager = GameManager.Instance;
        string target = manager.TransitionTarget;
        bool capture = manager.CurrentTransition == TransitionId.ToEvaluation;

        _content.alpha = 1f;
        _runner.VariableStorage.SetValue("$transitionText", Format(GetText(manager), manager.CurrentLevel));

        if (capture)
        {
            CaptureWhenComplete(manager);
        }

        await _runner.RunDialogue(_startNode, destroyCancellationToken);

        if (capture)
        {
            manager.GoToImmediate(target);
            return;
        }

        await Fade(1f, 0f, _fadeOutTime);
        manager.GoTo(target);
    }

    private async void CaptureWhenComplete(GameManager manager)
    {
        try
        {
            while (!IsLineComplete())
            {
                await Awaitable.NextFrameAsync(destroyCancellationToken);
            }

            await Awaitable.EndOfFrameAsync(destroyCancellationToken);
            manager.SetLastFrame(ScreenCapture.CaptureScreenshotAsTexture());
        }
        catch (OperationCanceledException)
        {
        }
    }

    private bool IsLineComplete()
    {
        return !string.IsNullOrEmpty(_lineText.text)
            && _lineText.textInfo.characterCount > 0
            && _lineText.maxVisibleCharacters >= _lineText.textInfo.characterCount
            && _lineGroup.alpha >= 0.99f;
    }

    private async Awaitable Fade(float from, float to, float time)
    {
        float elapsed = 0f;

        while (elapsed < time)
        {
            elapsed += Time.unscaledDeltaTime;
            _content.alpha = Mathf.Lerp(from, to, elapsed / time);
            await Awaitable.NextFrameAsync(destroyCancellationToken);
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