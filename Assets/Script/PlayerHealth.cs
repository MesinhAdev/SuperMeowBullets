using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private Collider2D colisor;
    public int maxHealth = 100;
    private int currentHealth;
    public HealthBar healthBar; // Referência à barra de vida

    private void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth); // Define a barra com a vida cheia
        colisor = GetComponent<Collider2D>();  
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
      if (collision.collider.CompareTag("Enemy"))
        {
            TakeDamage(8);
        }
    }


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // Impede valores negativos
        healthBar.SetHealth(currentHealth); // Atualiza a barra de vida

        Debug.Log("Jogador tomou dano! Vida restante: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("O jogador morreu!");
    }
}
