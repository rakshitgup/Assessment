using UnityEngine;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    // Success panel shown after winning
    public GameObject successPanel;

    void Start()
    {
        successPanel.SetActive(false);
    }

    public void ShowSuccess()
    {
        Debug.Log("Showing Success Panel");

        // Enable panel
        successPanel.SetActive(true);

        Transform panel = successPanel.transform;

        // Start from zero scale
        panel.localScale = Vector3.zero;

        // Bounce animation
        panel.DOScale(Vector3.one, 0.5f)
            .SetEase(Ease.OutBounce);
    }
}