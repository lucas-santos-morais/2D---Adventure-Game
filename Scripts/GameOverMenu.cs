using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void RestartGame()
    {
        GameManager.score = 0;
        GameManager.lives = 3;

        SceneManager.LoadScene("Level 1");
    }

    public void GoToMenu()
    {
        GameManager.score = 0;
        GameManager.lives = 3;

        SceneManager.LoadScene("Menu");
    }
}