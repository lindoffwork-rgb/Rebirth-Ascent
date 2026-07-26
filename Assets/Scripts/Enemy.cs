using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Враг получил урон. Осталось: " + currentHealth);
        if (currentHealth <= 0)
            Destroy(gameObject);
    }
}