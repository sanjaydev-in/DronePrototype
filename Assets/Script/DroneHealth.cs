using UnityEngine;

public class DroneHealth : MonoBehaviour
{
    
    public int maxHealth = 100;
    public int currentHealth;
    public static bool isDead;
    public GameManager gameManager;

    void Awake()
    {
        isDead = false;
    }
    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            DroneHealth.isDead = true;

            gameManager.GameOver();
        }
    } 


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        // Debug.Log("Dron took " + damage + " damage. Current health: " + currentHealth);
    }
}

