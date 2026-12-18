using TMPro;
using UnityEngine;

public class AudienceBubbles : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private TextTable _table;
    [SerializeField] private Transform[] _anchors;
    [SerializeField] private float _scale = 1f;
    [SerializeField] private int _sortingOrder = 10;
    [SerializeField] private string[] _fixedTexts;
    [SerializeField] private bool _useProfessors;
    [SerializeField] private Professor[] _professors;

    public void ShowAll()
    {
        for (int i = 0; i < _anchors.Length; i++)
        {
            GameObject bubble = Instantiate(_prefab, _anchors[i]);
            bubble.transform.localPosition = Vector3.zero;
            bubble.transform.localScale = Vector3.one * _scale;

            TMP_Text label = bubble.GetComponentInChildren<TMP_Text>();

            if (_useProfessors && i < _professors.Length && _table != null)
            {
                label.text = _table.Pick(new TextQuery { Id = TextId.ProfessorFeedback, Professor = _professors[i] });
            }
            else if (i < _fixedTexts.Length && !string.IsNullOrEmpty(_fixedTexts[i]))
            {
                label.text = _fixedTexts[i];
            }
            else if (_table != null)
            {
                label.text = _table.Pick(new TextQuery { Id = TextId.AudienceReaction });
            }

            Renderer[] renderers = bubble.GetComponentsInChildren<Renderer>();

            for (int r = 0; r < renderers.Length; r++)
            {
                renderers[r].sortingOrder = _sortingOrder;
            }
        }
    }
}