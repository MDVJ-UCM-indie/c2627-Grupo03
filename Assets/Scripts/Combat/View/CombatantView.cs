
using System.Collections;
using UnityEngine;
using TMPro;

public class CombatantView : MonoBehaviour
{
    [Header("Visual References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private GameObject _speechBubble;
    [SerializeField] private TMP_Text _speechBubbleText;

    [Header("Animation Settings")]
    [SerializeField] private float _forwardDirection = 1f;
    [SerializeField] private float _attackDistance = 1f;
    [SerializeField] private float _defendDistance = 0.4f;
    [SerializeField] private float _animationDuration = 0.2f;
    [SerializeField] private float _talkDuration = 1f;

    [Header("Turn Lost Animation")]
    [SerializeField] private float _turnLostDuration = 1.5f;
    [SerializeField] private float _turnLostShakeDistance = 0.08f;
    [SerializeField] private float _turnLostShakeSpeed = 25f;

    private Sprite _fallbackSprite;
    private Vector3 _initialPosition;

    private void Awake()
    {
        _initialPosition = transform.localPosition;

        // Preserve the sprite assigned in the Inspector as fallback.
        _fallbackSprite = _spriteRenderer.sprite;

        if (_speechBubble != null)
        {
            _speechBubble.SetActive(false);
        }
    }

    public void Initialize(Sprite sprite)
    {
        _spriteRenderer.sprite = sprite != null ? sprite : _fallbackSprite;
        ResetPosition();
    }

    public IEnumerator PlayAttack()
    {
        Vector3 attackPosition = _initialPosition +
            Vector3.right * (_forwardDirection * _attackDistance);

        yield return MoveTo(attackPosition, _animationDuration);
        yield return MoveTo(_initialPosition, _animationDuration);
    }

    public IEnumerator PlayDefend()
    {
        Vector3 defendPosition = _initialPosition +
            new Vector3(
                -_forwardDirection * _defendDistance,
                -_defendDistance,
                0f
            );

        yield return MoveTo(defendPosition, _animationDuration);
        yield return new WaitForSeconds(_animationDuration);
        yield return MoveTo(_initialPosition, _animationDuration);
    }

    public IEnumerator PlayTalk()
    {
        if (_speechBubble == null)
            yield break;

        _speechBubbleText.text = "...";
        _speechBubble.SetActive(true);

        yield return new WaitForSeconds(_talkDuration);

        _speechBubble.SetActive(false);
    }

    public IEnumerator PlayTurnLost()
    {
        float elapsed = 0f;

        while (elapsed < _turnLostDuration)
        {
            elapsed += Time.deltaTime;

            float offset = Mathf.Sin(elapsed * _turnLostShakeSpeed)
                * _turnLostShakeDistance;

            transform.localPosition = _initialPosition + Vector3.right * offset;

            yield return null;
        }

        ResetPosition();
    }

    public void ResetPosition()
    {
        transform.localPosition = _initialPosition;
    }

    private IEnumerator MoveTo(Vector3 target, float duration)
    {
        Vector3 startPosition = transform.localPosition;
        float elapsed = 0f;

        if (duration <= 0f)
        {
            transform.localPosition = target;
            yield break;
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            transform.localPosition =
                Vector3.Lerp(startPosition, target, progress);

            yield return null;
        }

        transform.localPosition = target;
    }
}
