using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup _content;
    [SerializeField] private TMP_Text _label;
    [SerializeField] private TransitionTexts _texts;
    [SerializeField] private float _holdTime = 3f;
    [SerializeField] private float _fadeOutTime = 1f;

    private void Start()
    {
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        GameManager manager = GameManager.Instance;
        string target = manager.TransitionTarget;

        if (string.IsNullOrEmpty(target))
        {
            Debug.LogError("Transition scene opened without a target scene");
            yield break;
        }

        _content.alpha = 1f;
        _label.text = Format(_texts.GetText(manager.CurrentTransition), manager.CurrentLevel);

        yield return new WaitForSeconds(_holdTime);

        bool capture = manager.CurrentTransition == TransitionId.ToEvaluation;
        if (!capture)
        {
            yield return Fade(1f, 0f, _fadeOutTime);
        }

        manager.GoTo(target, capture);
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

    private Dictionary<string, string> BuildValues(LevelState level)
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

        return values;
    }

    private string Format(string text, LevelState level)
    {
        Dictionary<string, string> values = BuildValues(level);
        foreach (KeyValuePair<string, string> pair in values)
        {
            text = text.Replace("{" + pair.Key + "}", pair.Value);
        }
        return text;
    }
}