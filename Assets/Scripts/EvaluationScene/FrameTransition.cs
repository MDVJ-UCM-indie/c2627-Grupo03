using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FrameTransition : MonoBehaviour
{
    [SerializeField] private RawImage _frameImage;
    [SerializeField] private RectTransform _projectorTarget;
    [SerializeField] private Texture2D _defaultTexture;
    [SerializeField] private float _holdTime = 0.5f;
    [SerializeField] private float _shrinkTime = 2f;

    public IEnumerator Play()
    {
        Texture2D texture = GameManager.Instance.LastFrame;

        if (texture == null)
        {
            texture = _defaultTexture;
        }

        RectTransform frame = _frameImage.rectTransform;
        _frameImage.texture = texture;
        frame.anchorMin = Vector2.zero;
        frame.anchorMax = Vector2.one;
        frame.offsetMin = Vector2.zero;
        frame.offsetMax = Vector2.zero;

        yield return new WaitForSeconds(_holdTime);

        Vector2 endAnchorMin = _projectorTarget.anchorMin;
        Vector2 endAnchorMax = _projectorTarget.anchorMax;
        Vector2 endOffsetMin = _projectorTarget.offsetMin;
        Vector2 endOffsetMax = _projectorTarget.offsetMax;

        float elapsed = 0f;
        while (elapsed < _shrinkTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / _shrinkTime);
            frame.anchorMin = Vector2.Lerp(Vector2.zero, endAnchorMin, t);
            frame.anchorMax = Vector2.Lerp(Vector2.one, endAnchorMax, t);
            frame.offsetMin = Vector2.Lerp(Vector2.zero, endOffsetMin, t);
            frame.offsetMax = Vector2.Lerp(Vector2.zero, endOffsetMax, t);
            yield return null;
        }

        frame.anchorMin = endAnchorMin;
        frame.anchorMax = endAnchorMax;
        frame.offsetMin = endOffsetMin;
        frame.offsetMax = endOffsetMax;
    }
}