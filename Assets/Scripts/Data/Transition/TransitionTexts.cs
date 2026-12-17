using UnityEngine;

[CreateAssetMenu(fileName = "TransitionTexts", menuName = "Game/Transition Texts")]
public class TransitionTexts : ScriptableObject
{
    [SerializeField, TextArea] private string _intro;
    [SerializeField, TextArea] private string _toDialogue;
    [SerializeField, TextArea] private string _toEvaluation;
    [SerializeField, TextArea] private string _endDay;

    public string GetText(TransitionId id)
    {
        return id switch
        {
            TransitionId.Intro => _intro,
            TransitionId.ToDialogue => _toDialogue,
            TransitionId.ToEvaluation => _toEvaluation,
            TransitionId.EndDay => _endDay,
            _ => string.Empty,
        };
    }
}