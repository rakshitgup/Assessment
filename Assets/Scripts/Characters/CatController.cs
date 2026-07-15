using UnityEngine;
using DG.Tweening;


public class CatController : MonoBehaviour
{
    public Animator animator;


    private void Start()
    {
        PlayStart();
    }



    // 1. Start Pose
    public void PlayStart()
    {
        animator.Play("Start");

        transform.DOKill();

        transform
            .DOScale(
                1.05f,
                1f)
            .SetLoops(
                -1,
                LoopType.Yoyo)
            .SetEase(
                Ease.InOutSine);
    }



    // 2. Waiting Pose
    public void PlayWaiting()
    {
        animator.Play("Waiting");

        transform.DOKill();

        transform.localScale = Vector3.one;

        // small idle breathing
        transform
            .DOScale(
                1.03f,
                1.2f)
            .SetLoops(
                -1,
                LoopType.Yoyo)
            .SetEase(
                Ease.InOutSine);
    }




    // 3. Win Pose
    public void PlayCelebrate()
    {
        animator.Play("Celebrate");

        transform.DOKill();

        WinTween();
    }




    void WinTween()
    {

        transform
            .DOJump(
                transform.position,
                0.5f,
                2,
                0.8f);


        transform
            .DORotate(
                new Vector3(0, 0, 15),
                0.25f)
            .SetLoops(
                4,
                LoopType.Yoyo);

    }



    private void OnDestroy()
    {
        transform.DOKill();
    }
}