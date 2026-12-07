
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public UnityEvent onDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage);

        Debug.Log("Player Health: " + currentHealth);

        if (currentHealth == 0)
        {
            Debug.Log("Game Over");
            onDeath?.Invoke();
        }
    }
}
