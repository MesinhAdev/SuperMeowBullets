using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;  // Referência ao jogador
    public float moveSpeed = 2f;  // Velocidade de movimentação
    public float attackRange = 5f; // Distância para iniciar o ataque
    public float attackCooldown = 1.5f; // Tempo entre os ataques
    public int health = 30; // Vida do inimigo
    public int damage = 10; // Dano causado pelo inimigo
    public GameObject bloodAndGutsPrefab;  // Prefab dos restos de sangue e vísceras

    private Rigidbody2D rb;
    private float nextAttackTime = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;  // Desativa a rotação do rigidbody
    }

    void Update()
    {
        // Verifica a distância entre o inimigo e o jogador
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Se o player está perto, o inimigo se move em direção ao jogador
        if (distanceToPlayer <= attackRange)
        {
            MoveTowardsPlayer();
        }
    }

    // Função para mover o inimigo em direção ao jogador
    void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;  // Direção do jogador
        rb.velocity = direction * moveSpeed;  // Movimento

        // Flip do sprite com base na direção do movimento
        if (direction.x > 0)
        {
            Flip(true);  // Vira o sprite para a direita
        }
        else if (direction.x < 0)
        {
            Flip(false);  // Vira o sprite para a esquerda
        }
    }

    // Função que faz o flip do inimigo
    void Flip(bool facingRight)
    {
        Vector3 localScale = transform.localScale;
        if ((facingRight && localScale.x < 0) || (!facingRight && localScale.x > 0))
        {
            localScale.x *= -1;
            transform.localScale = localScale;
        }
    }

    // Método que recebe dano
    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;  // Subtrai o dano da vida do inimigo
        Debug.Log($"Inimigo recebeu {damageAmount} de dano! Vida restante: {health}");

        if (health <= 0)
        {
            Die();  // Se a vida for menor ou igual a 0, o inimigo morre
        }
    }

    // Função para destruir o inimigo quando ele morrer
    void Die()
    {
        Debug.Log("O inimigo morreu!");
        if (bloodAndGutsPrefab != null)
        {
            Instantiate(bloodAndGutsPrefab, transform.position, Quaternion.identity);  // Instancia o efeito de sangue
        }
        Destroy(gameObject);  // Destroi o objeto inimigo
    }
}
