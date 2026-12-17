using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 2f;  // Tempo até a bala desaparecer
    public int damage = 10;  // Dano da bala

    void Start()
    {
        Destroy(gameObject, lifetime);  // Destrói a bala após o tempo de vida
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica se a bala colidiu com um inimigo
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyAI enemy = collision.gameObject.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                Debug.Log("Bala atingiu o inimigo!");
                enemy.TakeDamage(damage);  // Aplica o dano ao inimigo
            }
            Destroy(gameObject);  // Destrói a bala
        }
        else
        {
            Destroy(gameObject);  // Destrói a bala se colidir com qualquer outro objeto
        }
    }
}
