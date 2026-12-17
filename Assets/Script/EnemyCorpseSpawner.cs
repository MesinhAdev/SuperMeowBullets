
using UnityEngine;

public class EnemyCorpseSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] bloodAndGutsPrefabs;

    [Header("Quantidade")]
    public int numberOfCorpses = 5;

    [Header("Física")]
    public float fallTime = 2f;
    public float horizontalForce = 2f;
    public float verticalForce = 3f;

    public void SpawnCorpses(GameObject fallbackPrefab = null)
    {
        // Verifica se existem prefabs configurados
        bool hasArray =
            bloodAndGutsPrefabs != null &&
            bloodAndGutsPrefabs.Length > 0;

        if (!hasArray && fallbackPrefab == null)
        {
            Debug.LogWarning(
                "Nenhum prefab de sangue ou vísceras foi configurado!"
            );
            return;
        }

        Vector3 deathPosition = transform.position;

        for (int i = 0; i < numberOfCorpses; i++)
        {
            GameObject selectedPrefab;

            if (hasArray)
            {
                selectedPrefab = bloodAndGutsPrefabs[
                    Random.Range(0, bloodAndGutsPrefabs.Length)
                ];
            }
            else
            {
                selectedPrefab = fallbackPrefab;
            }

            if (selectedPrefab == null) continue;

            // Todos nascem exatamente na posição da morte
            GameObject spawnedCorpse = Instantiate(
                selectedPrefab,
                deathPosition,
                Quaternion.identity
            );

            // Rotação aleatória
            spawnedCorpse.transform.rotation =
                Quaternion.Euler(0, 0, Random.Range(0f, 360f));

            Rigidbody2D rb =
                spawnedCorpse.GetComponent<Rigidbody2D>();

            if (rb == null)
                rb = spawnedCorpse.AddComponent<Rigidbody2D>();

            rb.bodyType = RigidbodyType2D.Dynamic;

            // Espalhamento natural
            rb.velocity = new Vector2(
                Random.Range(-horizontalForce, horizontalForce),
                Random.Range(0.5f, verticalForce)
            );

            // Cada pedaço controla sua própria física
            CorpsePiecePhysics physics =
                spawnedCorpse.GetComponent<CorpsePiecePhysics>();

            if (physics == null)
                physics = spawnedCorpse.AddComponent<CorpsePiecePhysics>();

            physics.StartFalling(rb, fallTime);
        }
    }
}
