using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.VFX;

public class LetterTile : MonoBehaviour, IPointerClickHandler
{
    public TMP_Text letterText;
    public VisualEffect correctEffect;

    private char letter;
    private bool clicked;

    public void Setup(char value)
    {
        letter = value;
        letterText.text = value.ToString();

        GameManager.Instance.RegisterLetter(value);

        // Pop in animation
        transform.localScale = Vector3.zero;

        transform
            .DOScale(Vector3.one, 0.5f)
            .SetEase(Ease.OutBack)
            .OnComplete(StartIdleAnimation);
    }

    void StartIdleAnimation()
    {
        // Gentle floating movement
        transform
            .DOLocalMoveY(
                transform.localPosition.y + 15f,
                1f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);

        // Small rotation movement
        transform
            .DORotate(
                new Vector3(0, 0, 5),
                1.5f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (clicked)
            return;

        if (letter == GameManager.Instance.targetLetter)
        {
            CorrectLetter();
        }
        else
        {
            WrongLetter();
        }
    }

    void CorrectLetter()
    {
        clicked = true;

        AudioManager.Instance.PlayCorrect();

        // Stop idle animation
        transform.DOKill();

        // Spawn VFX
        if (correctEffect)
        {
            VisualEffect effect = Instantiate(
                correctEffect,
                transform.position,
                Quaternion.identity);

            effect.Play();
        }

        // Happy bounce
        transform
            .DOScale(1.4f, 0.2f)
            .SetEase(Ease.OutBack);

        // Spin
        transform
            .DORotate(
                new Vector3(0, 0, 360),
                0.5f,
                RotateMode.FastBeyond360);

        // Jump away and disappear
        transform
            .DOJump(
                transform.position + Vector3.up * 100,
                80,
                1,
                0.7f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                GameManager.Instance.LetterFound();
                Destroy(gameObject);
            });
    }

    void WrongLetter()
    {
        AudioManager.Instance.PlayWrong();

        // Funny shake
        transform
            .DOShakePosition(
                0.4f,
                15f);

        // Small bounce
        transform
            .DOScale(1.15f, 0.1f)
            .SetLoops(
                2,
                LoopType.Yoyo);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}