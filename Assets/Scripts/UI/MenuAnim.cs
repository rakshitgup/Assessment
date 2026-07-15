using UnityEngine;
using DG.Tweening;

public class MenuAnimation : MonoBehaviour
{
    void Start()
    {
        // Start with the menu invisible
        transform.localScale = Vector3.zero;

        // Pop the menu into view
        transform.DOScale(1f, 0.6f)
            .SetEase(Ease.OutBack);
    }
}