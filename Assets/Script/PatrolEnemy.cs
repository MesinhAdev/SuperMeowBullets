using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolEnemy : MonoBehaviour
{
    [Header("Configuração de Patrulha")]
    public float patrolSpeed = 2f;
    public Transform pointA;
    public Transform pointB;

    [Header("Configuração de Perseguição")]
    public float chaseSpeed = 4f;
    public float detectionRange = 5f;
    public Transform player;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 nextPatrolTarget;
    private bool isChasing = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        nextPatrolTarget = pointA.position; // Começa indo para o primeiro ponto
    }

    private void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            isChasing = true;
        }
        else
        {
            isChasing = false;
        }
    }

    private void FixedUpdate()
    {
        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        rb.velocity = new Vector2((nextPatrolTarget.x - transform.position.x), 0).normalized * patrolSpeed;

        // Se chegar perto do ponto, troca para o outro
        if (Vector2.Distance(transform.position, nextPatrolTarget) < 0.2f)
        {
            nextPatrolTarget = (nextPatrolTarget == (Vector2)pointA.position) ? pointB.position : pointA.position;
        }

        FlipSprite(rb.velocity.x);
    }

    private void ChasePlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = direction * chaseSpeed;

        FlipSprite(rb.velocity.x);
    }

    private void FlipSprite(float direction)
    {
        if (direction > 0.1f)
        {
            spriteRenderer.flipX = false; // Olha para a direita
        }
        else if (direction < -0.1f)
        {
            spriteRenderer.flipX = true; // Olha para a esquerda
        }
    }
}
