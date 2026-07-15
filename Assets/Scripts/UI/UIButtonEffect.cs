using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class UIButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    // Stores the default button size
    private Vector3 originalScale;

    public float hoverScale = 1.1f;
    public float duration = 0.2f;

    void Start()
    {
        originalScale = transform.localScale;
    }

    // Enlarge button when mouse hovers
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOScale(originalScale * hoverScale, duration)
            .SetEase(Ease.OutBack);
    }

    // Return button to original size
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(originalScale, duration)
            .SetEase(Ease.OutBack);
    }

    // Small punch animation when clicked
    public void OnPointerClick(PointerEventData eventData)
    {
        transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 5, 0.5f);
    }
}