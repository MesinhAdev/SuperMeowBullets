
using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimentação")]
    public float moveSpeed = 5f;

    [Header("Dash")]
    public KeyCode dashKey = KeyCode.Space;
    public float dashSpeed = 12f;
    public float dashDuration = 0.25f;
    public float dashCooldown = 1f;
    public float dashScale = 0.65f;

    [HideInInspector]
    public bool isInvulnerable = false;

    private bool isDashing = false;
    private bool canDash = true;

    private Vector2 dashDirection;

    private Rigidbody2D rb;
    private Vector2 movement;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private Vector3 originalScale;

    [Header("Partículas dos passos")]
    public ParticleSystem footstepParticlesPrefab;
    public Transform feetPosition;
    public float stepInterval = 0.2f;
    private float stepTimer = 0f;
    public float particleOffsetX = 0.3f;
    public float particleOffsetY = 0.1f;

    [Header("Efeito de movimento")]
    public float stretchFactor = 1.2f;
    public float stretchDuration = 0.1f;

    private bool hasStretched = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        originalScale = transform.localScale;
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        FlipSpriteToCursor();

        if (!isDashing)
        {
            ApplyStretchEffect();
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", movement.magnitude);
        }

        if (Input.GetKeyDown(dashKey) && canDash)
        {
            StartCoroutine(Dash());
        }

        if (movement.magnitude > 0.1f && !isDashing)
        {
            stepTimer += Time.deltaTime;

            if (stepTimer >= stepInterval)
            {
                CreateFootstepDust();
                stepTimer = 0f;
            }
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.velocity = dashDirection * dashSpeed;
        }
        else
        {
            rb.velocity = movement * moveSpeed;
        }
    }

    IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        isInvulnerable = true;

        // Define a direção do dash
        if (movement.magnitude > 0.1f)
        {
            dashDirection = movement;
        }
        else
        {
            Vector3 mousePosition =
                Camera.main.ScreenToWorldPoint(Input.mousePosition);

            dashDirection =
                ((Vector2)mousePosition - (Vector2)transform.position).normalized;
        }

        if (dashDirection == Vector2.zero)
        {
            dashDirection = Vector2.right;
        }

        // Efeito de diminuir o personagem
        Vector3 dashScaleVector = originalScale * dashScale;

        float elapsed = 0f;

        while (elapsed < 0.08f)
        {
            elapsed += Time.deltaTime;

            transform.localScale = Vector3.Lerp(
                originalScale,
                dashScaleVector,
                elapsed / 0.08f
            );

            yield return null;
        }

        transform.localScale = dashScaleVector;

        // Duração da invencibilidade
        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        isInvulnerable = false;

        // Retorna ao tamanho original suavemente
        elapsed = 0f;

        while (elapsed < 0.12f)
        {
            elapsed += Time.deltaTime;

            transform.localScale = Vector3.Lerp(
                dashScaleVector,
                originalScale,
                elapsed / 0.12f
            );

            yield return null;
        }

        transform.localScale = originalScale;

        // Cooldown
        yield return new WaitForSeconds(dashCooldown);

        canDash = true;
    }

    void FlipSpriteToCursor()
    {
        if (Camera.main == null || spriteRenderer == null) return;

        Vector3 mousePosition =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        spriteRenderer.flipX = mousePosition.x < transform.position.x;
    }

    void ApplyStretchEffect()
    {
        if (movement.magnitude > 0.1f && !hasStretched)
        {
            hasStretched = true;
            StartCoroutine(StretchEffect());
        }
        else if (movement.magnitude <= 0.1f)
        {
            hasStretched = false;
        }
    }

    IEnumerator StretchEffect()
    {
        transform.localScale = new Vector3(
            originalScale.x * stretchFactor,
            originalScale.y * (2f - stretchFactor),
            originalScale.z
        );

        yield return new WaitForSeconds(stretchDuration);

        if (!isDashing)
        {
            transform.localScale = originalScale;
        }
    }

    void CreateFootstepDust()
    {
        if (footstepParticlesPrefab != null && feetPosition != null)
        {
            Vector3 particlePosition = feetPosition.position;

            particlePosition.x += particleOffsetX;
            particlePosition.y -= particleOffsetY;

            ParticleSystem dust = Instantiate(
                footstepParticlesPrefab,
                particlePosition,
                Quaternion.identity
            );

            Destroy(dust.gameObject, 1f);
        }
    }
}
