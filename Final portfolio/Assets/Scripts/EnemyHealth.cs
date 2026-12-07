
using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 60;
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

        Debug.Log("Enemy Health: " + currentHealth);

        if (currentHealth == 0)
        {
            Debug.Log("Enemy Defeated!");

            onDeath?.Invoke();

            gameObject.SetActive(false);
        }
    }
}
