using UnityEngine;

public class WinManager : MonoBehaviour

{
    public static WinManager Instance;

    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject backGround;

    private int totalEnemies;
    private int defeatedEnemies;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        totalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;

        defeatedEnemies = 0;

        winPanel.SetActive(false);
        backGround.SetActive(false);
    }

    public void EnemyDefeated()
    {
        defeatedEnemies++;

        if (defeatedEnemies >= totalEnemies)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        winPanel.SetActive(true);
        backGround.SetActive(true);
        Time.timeScale = 0f;
    }
}
