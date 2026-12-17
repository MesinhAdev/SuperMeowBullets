
using UnityEngine;

public class DestructibleObstacle : MonoBehaviour
{
    [Header("Vida do obstáculo")]
    public int health = 3;

    [Header("Efeito de destruição")]
    public GameObject destructionEffect;

    private bool isDestroyed = false;

    public void TakeDamage(int damage)
    {
        if (isDestroyed) return;

        health -= damage;

        Debug.Log(
            gameObject.name + " recebeu dano! Vida: " + health
        );

        if (health <= 0)
        {
            DestroyObstacle();
        }
    }

    private void DestroyObstacle()
    {
        if (isDestroyed) return;

        isDestroyed = true;

        if (destructionEffect != null)
        {
            Instantiate(
                destructionEffect,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}
