using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    public ParticleSystem footstepParticlesPrefab;
    public Transform feetPosition;
    public float stepInterval = 0.2f;
    private float stepTimer = 0f;
    public float particleOffsetX = 0.3f;
    public float particleOffsetY = 0.1f;
    public float stretchFactor = 1.2f; // Fator de esticamento inicial
    public float stretchDuration = 0.1f; // Duração da esticada
    private bool hasStretched = false; // Para evitar esticar repetidamente

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        FlipSpriteToCursor();
        ApplyStretchEffect();
        animator.SetFloat("Speed", movement.magnitude);

        if (movement.magnitude > 0.1f)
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
        rb.velocity = movement * moveSpeed;
    }

    void FlipSpriteToCursor()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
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
            hasStretched = false; // Reseta quando o player para, permitindo nova esticada ao andar de novo
        }
    }

    System.Collections.IEnumerator StretchEffect()
    {
        transform.localScale = new Vector3(stretchFactor, 2f - stretchFactor, 1f);
        yield return new WaitForSeconds(stretchDuration);
        transform.localScale = Vector3.one;
    }

    void CreateFootstepDust()
    {
        if (footstepParticlesPrefab != null && feetPosition != null)
        {
            Vector3 particlePosition = feetPosition.position;
            particlePosition.y -= particleOffsetY;

            ParticleSystem dust = Instantiate(footstepParticlesPrefab, particlePosition, Quaternion.identity);
            Destroy(dust.gameObject, 1f);
        }
    }
}
