using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject backGround;
    public GameObject restartButton;

    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        backGround.SetActive(false);
        restartButton.SetActive(false);
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        backGround.SetActive(true);
        restartButton.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}