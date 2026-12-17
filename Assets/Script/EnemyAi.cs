
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2f;
    public float attackRange = 5f;
    public float attackCooldown = 1.5f;
    public int health = 30;
    public int damage = 10;

    public GameObject bloodAndGutsPrefab;

    private Rigidbody2D rb;
    private bool isDead;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.freezeRotation = true;
    }

    private void Update()
    {
        if (isDead || player == null) return;

        float distanceToPlayer =
            Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
            MoveTowardsPlayer();
        else if (rb != null)
            rb.velocity = Vector2.zero;
    }

    private void MoveTowardsPlayer()
    {
        if (rb == null || player == null) return;

        Vector2 direction =
            ((Vector2)player.position - (Vector2)transform.position).normalized;

        rb.velocity = direction * moveSpeed;

        if (direction.x > 0) Flip(true);
        else if (direction.x < 0) Flip(false);
    }

    private void Flip(bool facingRight)
    {
        Vector3 localScale = transform.localScale;

        if ((facingRight && localScale.x < 0) ||
            (!facingRight && localScale.x > 0))
        {
            localScale.x *= -1;
            transform.localScale = localScale;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        health -= damageAmount;

        Debug.Log($"Inimigo recebeu {damageAmount} de dano! Vida restante: {health}");

        if (health <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        Debug.Log("O inimigo morreu!");

        EnemyCorpseSpawner corpseSpawner =
            GetComponent<EnemyCorpseSpawner>();

        if (corpseSpawner != null)
        {
            corpseSpawner.SpawnCorpses(bloodAndGutsPrefab);
        }
        else if (bloodAndGutsPrefab != null)
        {
            Instantiate(
                bloodAndGutsPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}
