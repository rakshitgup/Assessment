using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public char targetLetter = 'A';

    private int totalCorrectLetters;
    private int collectedLetters;


    public CatController cat;
    public UIManager ui;


    private void Awake()
    {
        Instance = this;
    }


    public void RegisterLetter(char letter)
    {
        if (letter == targetLetter)
        {
            totalCorrectLetters++;
        }
    }



    public void LetterFound()
    {
        collectedLetters++;


        Debug.Log(
        "Collected: "
        + collectedLetters
        + "/"
        + totalCorrectLetters);



        if (collectedLetters >= totalCorrectLetters)
        {
            GameComplete();
        }
    }



    void GameComplete()
    {
        AudioManager.Instance.PlayVictoryMusic();

        cat.PlayCelebrate();

        ui.ShowSuccess();
    }

}