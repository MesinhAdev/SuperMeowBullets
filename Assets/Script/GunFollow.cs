using UnityEngine;

public class GunFollow : MonoBehaviour
{
    public Transform player;  // Referência ao jogador
    public Vector3 offset;  // Distância entre a arma e o jogador
    public GameObject bulletPrefab;  // Prefab da bala
    public float bulletSpeed = 10f;  // Velocidade da bala
    public float fireRate = 0.5f;  // Tempo entre os disparos
    private float nextFireTime = 0f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource; // Referência ao som de tiro

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>(); // Obtém o componente de áudio
    }

    void Update()
    {
        // Faz a arma seguir a posição do jogador com um pequeno deslocamento (offset)
        transform.position = player.position + offset;

        // Rotaciona a arma em torno do jogador
        RotateGunToMouse();

        // Detecta tiro
        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
            animator.SetBool("Shoot", true);
            nextFireTime = Time.time + fireRate;
        }
        else
        {
            animator.SetBool("Shoot", false);
        }
    }

    void RotateGunToMouse()
    {
        // Obtém a posição do mouse e converte para coordenadas do mundo
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;  // Mantém o Z fixo para evitar problemas

        // Calcula a direção entre o jogador e o mouse
        Vector3 direction = mousePosition - player.position;

        // Calcula o ângulo em relação ao player
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Aplica a rotação para girar em torno do player
        transform.position = player.position + (Quaternion.Euler(0, 0, angle) * offset);
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Faz o flip do sprite caso necessário (quando passa de 90° ou -90°)
        spriteRenderer.flipY = (angle > 90 || angle < -90);
    }

    void Shoot()
    {
        // Instancia a bala
        GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.velocity = transform.right * bulletSpeed;  // Dispara na direção da arma

        // Toca o som do tiro
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}
