using UnityEngine;

public class Porta : MonoBehaviour
{

    private Collider2D colisor;
    private SpriteRenderer spriteRenderer;

    public Sprite portaFechadaSprite; // Sprite da porta fechada
    public Transform lado1; // Lado 1 da porta (onde o jogador começa)
    public Transform lado2; // Lado 2 da porta (onde o jogador será teleportado)

    private bool ladoAtual = true; // Se está no lado 1 (verdadeiro) ou no lado 2 (falso)

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        colisor = GetComponent<Collider2D>();

        if (portaFechadaSprite != null)
        {
            spriteRenderer.sprite = portaFechadaSprite;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            TeletransportarJogador();
        }
    }

    // Teletransporta o jogador para o outro lado da porta
    void TeletransportarJogador()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // Alterna entre os dois lados
        if (ladoAtual)
        {
            player.transform.position = lado2.position; // Teleporta para o lado 2
        }
        else
        {
            player.transform.position = lado1.position; // Teleporta para o lado 1
        }

        // Alterna o lado para o próximo teletransporte
        ladoAtual = !ladoAtual;
    }
}
