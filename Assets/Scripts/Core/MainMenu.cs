using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Load the gameplay scene
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    // Quit the game
    public void QuitGame()
    {
        Application.Quit();

        // Only visible inside Unity Editor
        Debug.Log("Game Quit");
    }
}