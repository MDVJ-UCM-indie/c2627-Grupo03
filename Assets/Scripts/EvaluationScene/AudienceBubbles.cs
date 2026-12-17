using TMPro;
using UnityEngine;

public class AudienceBubbles : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private TextTable _table;
    [SerializeField] private Transform[] _anchors;
    [SerializeField] private float _scale = 1f;
    [SerializeField] private int _sortingOrder = 10;

    public void ShowAll()
    {
        for (int i = 0; i < _anchors.Length; i++)
        {
            GameObject bubble = Instantiate(_prefab, _anchors[i]);
            bubble.transform.localPosition = Vector3.zero;
            bubble.transform.localScale = Vector3.one * _scale;

            TMP_Text label = bubble.GetComponentInChildren<TMP_Text>();
            if (_table != null)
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