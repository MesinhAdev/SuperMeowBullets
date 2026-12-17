using UnityEngine;
using System.Collections;

public class EnemyCorpseSpawner : MonoBehaviour
{
    public GameObject[] bloodAndGutsPrefabs; // Array de prefabs dos pedaços de carne/sangue
    public int numberOfCorpses = 5;           // Quantidade de pedaços que serão gerados
    public float spreadRadius = 1f;           // Distância em que os pedaços vão cair ao redor do inimigo
    public float fallTime = 2f;               // Tempo antes do pedaço de carne parar de cair

    // Este método é chamado quando o inimigo morre
    public void SpawnCorpses()
    {
        for (int i = 0; i < numberOfCorpses; i++)
        {
            // Escolhe um prefab aleatório para o pedaço de carne/sangue
            GameObject corpse = bloodAndGutsPrefabs[Random.Range(0, bloodAndGutsPrefabs.Length)];

            // Gera a posição de spawn aleatória ao redor do inimigo
            Vector3 randomOffset = new Vector3(Random.Range(-spreadRadius, spreadRadius), Random.Range(-spreadRadius, spreadRadius), 0);

            // Instancia o pedaço de carne/sangue
            GameObject spawnedCorpse = Instantiate(corpse, transform.position + randomOffset, Quaternion.identity);

            // Adiciona um Rigidbody2D ao pedaço de carne para que ele caia
            Rigidbody2D rb = spawnedCorpse.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Configura a física para o pedaço cair de forma natural
                rb.velocity = new Vector2(Random.Range(-1f, 1f), Random.Range(1f, 3f)); // Velocidade de queda e direção aleatória

                // Faz o pedaço parar de cair após um certo tempo
                StartCoroutine(StopFalling(rb, fallTime));  // Chama o método para parar a física após o tempo de queda
            }
        }
    }

    // Corotina que desativa a física e a gravidade após um tempo
    private IEnumerator StopFalling(Rigidbody2D rb, float time)
    {
        yield return new WaitForSeconds(time);  // Espera o tempo de queda
        rb.velocity = Vector2.zero;  // Zera a velocidade para parar o movimento
        rb.gravityScale = 0f;  // Desativa a gravidade
        rb.isKinematic = true;  // Desativa a física
    }
}
