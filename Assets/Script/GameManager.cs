using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject backGround;
    public GameObject restartButton;

    void Awake()
    {
        // Reset game time whenever the scene loads
        Time.timeScale = 1f;
    }

    void Start()
    {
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
        // Resume time before reloading the scene
        Time.timeScale = 1f;

        // Reload current level
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}