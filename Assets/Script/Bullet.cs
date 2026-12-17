using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 2f;
    public int damage = 10;
    private bool hasHit;

    private void Start()
    {
        Destroy(gameObject, lifetime);
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasHit) return;
        EnemyAI enemy = collision.collider.GetComponentInParent<EnemyAI>();
        if (enemy != null)
        {
            hasHit = true;
            Debug.Log("Bala atingiu o inimigo!");
            enemy.TakeDamage(damage);
        }
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;
        EnemyAI enemy = other.GetComponentInParent<EnemyAI>();
        if (enemy != null)
        {
            hasHit = true;
            Debug.Log("Bala atingiu o inimigo!");
            enemy.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
