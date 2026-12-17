
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class ProceduralMapGenerator : MonoBehaviour
{
    [Header("Mapa")]
    public Tilemap groundTilemap;
    public int mapWidth = 60;
    public int mapHeight = 60;

    [Header("Tileset de chão")]
    public Texture2D groundTileset;
    public int tileSize = 32;
    public float pixelsPerUnit = 32f;

    [Range(0.5f, 1f)]
    public float minimumOpaquePixelRatio = 0.98f;

    [Header("Caminhos")]
    [Range(2, 8)]
    public int pathHalfWidth = 4;

    public int pathCurveVariation = 8;
    public int pathSamples = 60;

    [Header("Semente")]
    public bool randomSeed = true;
    public int seed = 12345;

    [Header("Obstáculos")]
    public GameObject[] obstaclePrefabs;
    public Transform obstacleParent;
    public int forestClusters = 12;

    [Range(0f, 1f)]
    public float obstacleDensity = 0.55f;

    [Header("Clareiras")]
    public int numberOfClearings = 4;
    public int clearingRadius = 7;
    public int centralClearingRadius = 8;

    [Header("Jogador")]
    public Transform player;
    public Vector3 playerSpawnPosition;

    [Header("Inimigos")]
    public GameObject[] enemyPrefabs;
    public Transform enemyParent;
    public int enemyCount = 8;
    public float minimumEnemyDistance = 10f;

    private System.Random rng;

    private List<Vector2Int> clearingCenters =
        new List<Vector2Int>();

    private List<int> clearingRadii =
        new List<int>();

    private List<Vector2Int> forestCenters =
        new List<Vector2Int>();

    private List<Vector2> pathCenterPoints =
        new List<Vector2>();

    private HashSet<Vector2Int> groundCells =
        new HashSet<Vector2Int>();

    private List<TileBase> generatedGroundTiles =
        new List<TileBase>();

    private List<Sprite> generatedSprites =
        new List<Sprite>();

    private void Start()
    {
        GenerateMap();
    }

    public void GenerateMap()
    {
        if (groundTilemap == null)
        {
            Debug.LogError("Ground Tilemap não configurado!");
            return;
        }

        if (groundTileset == null)
        {
            Debug.LogError("Adicione o Tileset de chão!");
            return;
        }

        if (!groundTileset.isReadable)
        {
            Debug.LogError(
                "Ative Read/Write Enabled na imagem do Tileset!"
            );
            return;
        }

        if (tileSize <= 0 || pixelsPerUnit <= 0)
        {
            Debug.LogError("Configuração do Tileset inválida!");
            return;
        }

        if (randomSeed)
        {
            seed = UnityEngine.Random.Range(0, int.MaxValue);
        }

        rng = new System.Random(seed);

        Debug.Log("Gerando mapa. Seed: " + seed);

        groundTilemap.ClearAllTiles();

        ClearChildren(obstacleParent);
        ClearChildren(enemyParent);
        ClearGeneratedTiles();

        clearingCenters.Clear();
        clearingRadii.Clear();
        forestCenters.Clear();
        pathCenterPoints.Clear();
        groundCells.Clear();

        if (!CreateGroundTilesFromTileset())
            return;

        GenerateClearings();
        GeneratePaths();
        GenerateForestClusters();

        GenerateGround();
        GenerateObstacles();

        if (player != null)
        {
            player.position = groundTilemap.GetCellCenterWorld(
                Vector3Int.zero
            );
        }

        SpawnEnemies();

        Debug.Log(
            "Mapa procedural gerado! Células de chão: " +
            groundCells.Count
        );
    }

    // Lê apenas as células suficientemente opacas do Tileset.
    private bool CreateGroundTilesFromTileset()
    {
        int columns = groundTileset.width / tileSize;
        int rows = groundTileset.height / tileSize;

        if (columns <= 0 || rows <= 0)
        {
            Debug.LogError("Tamanho do Tileset inválido!");
            return false;
        }

        Color32[] pixels = groundTileset.GetPixels32();

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                int opaquePixels = 0;

                for (int px = 0; px < tileSize; px++)
                {
                    for (int py = 0; py < tileSize; py++)
                    {
                        int pixelIndex =
                            (y * tileSize + py) *
                            groundTileset.width +
                            (x * tileSize + px);

                        if (pixels[pixelIndex].a >= 250)
                        {
                            opaquePixels++;
                        }
                    }
                }

                float opacityRatio =
                    (float)opaquePixels / (tileSize * tileSize);

                if (opacityRatio < minimumOpaquePixelRatio)
                    continue;

                Rect spriteRect = new Rect(
                    x * tileSize,
                    y * tileSize,
                    tileSize,
                    tileSize
                );

                Sprite newSprite = Sprite.Create(
                    groundTileset,
                    spriteRect,
                    new Vector2(0.5f, 0.5f),
                    pixelsPerUnit
                );

                Tile newTile =
                    ScriptableObject.CreateInstance<Tile>();

                newTile.sprite = newSprite;
                newTile.colliderType = Tile.ColliderType.None;

                generatedSprites.Add(newSprite);
                generatedGroundTiles.Add(newTile);
            }
        }

        if (generatedGroundTiles.Count == 0)
        {
            Debug.LogError(
                "Nenhum tile de chão válido encontrado. " +
                "Verifique o Tileset e a transparência."
            );

            return false;
        }

        Debug.Log(
            "Tiles de chão encontrados: " +
            generatedGroundTiles.Count
        );

        return true;
    }

    // Cria a clareira central e as clareiras secundárias.
    private void GenerateClearings()
    {
        clearingCenters.Add(Vector2Int.zero);
        clearingRadii.Add(centralClearingRadius);

        AddCircleToGround(
            Vector2Int.zero,
            centralClearingRadius
        );

        for (int i = 0; i < numberOfClearings; i++)
        {
            Vector2Int center = new Vector2Int(
                NextRange(-mapWidth / 2 + 10, mapWidth / 2 - 10),
                NextRange(-mapHeight / 2 + 10, mapHeight / 2 - 10)
            );

            clearingCenters.Add(center);
            clearingRadii.Add(clearingRadius);

            AddCircleToGround(center, clearingRadius);
        }
    }

    // Conecta a clareira central às outras com caminhos curvos.
    private void GeneratePaths()
    {
        Vector2 start = Vector2.zero;

        for (int i = 1; i < clearingCenters.Count; i++)
        {
            Vector2 end = clearingCenters[i];

            Vector2 direction = (end - start).normalized;

            Vector2 perpendicular = new Vector2(
                -direction.y,
                direction.x
            );

            float curveOffset = rng.Next(
                -pathCurveVariation,
                pathCurveVariation + 1
            );

            Vector2 controlPoint =
                (start + end) * 0.5f +
                perpendicular * curveOffset;

            for (int step = 0; step <= pathSamples; step++)
            {
                float t = (float)step / pathSamples;

                // Curva de Bezier quadrática.
                Vector2 point =
                    Mathf.Pow(1f - t, 2f) * start +
                    2f * (1f - t) * t * controlPoint +
                    Mathf.Pow(t, 2f) * end;

                pathCenterPoints.Add(point);

                AddCircleToGround(
                    new Vector2Int(
                        Mathf.RoundToInt(point.x),
                        Mathf.RoundToInt(point.y)
                    ),
                    pathHalfWidth
                );
            }
        }
    }

    // Adiciona chão em uma área circular.
    private void AddCircleToGround(
        Vector2Int center,
        int radius)
    {
        int startX = -mapWidth / 2;
        int startY = -mapHeight / 2;

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector2Int cell = center + new Vector2Int(x, y);

                if (Vector2Int.Distance(cell, center) > radius)
                    continue;

                if (cell.x < startX ||
                    cell.x >= startX + mapWidth ||
                    cell.y < startY ||
                    cell.y >= startY + mapHeight)
                    continue;

                groundCells.Add(cell);
            }
        }
    }

    private void GenerateForestClusters()
    {
        for (int i = 0; i < forestClusters; i++)
        {
            Vector2Int center = new Vector2Int(
                NextRange(-mapWidth / 2, mapWidth / 2),
                NextRange(-mapHeight / 2, mapHeight / 2)
            );

            forestCenters.Add(center);
        }
    }

    // Preenche todas as células do terreno, sem buracos.
    private void GenerateGround()
    {
        List<Vector2Int> cells =
            new List<Vector2Int>(groundCells);

        List<TileBase> tileBag = new List<TileBase>();

        int repetitions =
            cells.Count / generatedGroundTiles.Count;

        int remainder =
            cells.Count % generatedGroundTiles.Count;

        for (int i = 0; i < generatedGroundTiles.Count; i++)
        {
            int amount = repetitions;

            if (i < remainder)
                amount++;

            for (int j = 0; j < amount; j++)
            {
                tileBag.Add(generatedGroundTiles[i]);
            }
        }

        // Embaralha para distribuir as variações.
        for (int i = tileBag.Count - 1; i > 0; i--)
        {
            int randomIndex = rng.Next(i + 1);

            TileBase temp = tileBag[i];
            tileBag[i] = tileBag[randomIndex];
            tileBag[randomIndex] = temp;
        }

        for (int i = 0; i < cells.Count; i++)
        {
            Vector2Int cell = cells[i];

            Vector3Int tilePosition = new Vector3Int(
                cell.x,
                cell.y,
                0
            );

            groundTilemap.SetTile(
                tilePosition,
                tileBag[i]
            );
        }

        groundTilemap.RefreshAllTiles();
    }

    private void GenerateObstacles()
    {
        if (obstaclePrefabs == null ||
            obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning("Nenhum prefab de obstáculo configurado!");
            return;
        }

        foreach (Vector2Int cell in groundCells)
        {
            if (IsInsideClearing(cell, 0))
                continue;

            // Mantém o centro dos caminhos livre.
            if (IsInsidePathSafeZone(cell))
                continue;

            float nearestClusterDistance = float.MaxValue;

            foreach (Vector2Int cluster in forestCenters)
            {
                float distance =
                    Vector2Int.Distance(cell, cluster);

                if (distance < nearestClusterDistance)
                    nearestClusterDistance = distance;
            }

            float spawnChance;

            if (nearestClusterDistance < 8f)
                spawnChance = obstacleDensity;
            else
                spawnChance = 0.035f;

            if (rng.NextDouble() > spawnChance)
                continue;

            SpawnObstacle(cell);
        }
    }

    // Impede que os obstáculos bloqueiem a passagem principal.
    private bool IsInsidePathSafeZone(Vector2Int cell)
    {
        float safeRadius = pathHalfWidth * 0.65f;

        foreach (Vector2 point in pathCenterPoints)
        {
            if (Vector2.Distance(cell, point) <= safeRadius)
                return true;
        }

        return false;
    }

    private void SpawnObstacle(Vector2Int cell)
    {
        GameObject prefab = obstaclePrefabs[
            rng.Next(obstaclePrefabs.Length)
        ];

        if (prefab == null)
            return;

        Vector3 position = groundTilemap.GetCellCenterWorld(
            new Vector3Int(cell.x, cell.y, 0)
        );

        GameObject obstacle = Instantiate(
            prefab,
            position,
            Quaternion.identity,
            obstacleParent
        );

        if (obstacle.GetComponent<DestructibleObstacle>() == null)
        {
            obstacle.AddComponent<DestructibleObstacle>();
        }

        if (obstacle.GetComponent<Collider2D>() == null)
        {
            obstacle.AddComponent<BoxCollider2D>();
        }
    }

    private void SpawnEnemies()
    {
        if (enemyPrefabs == null ||
            enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("Nenhum prefab de inimigo configurado!");
            return;
        }

        if (player == null)
        {
            Debug.LogWarning("Jogador não configurado!");
            return;
        }

        List<Vector2Int> possiblePositions =
            new List<Vector2Int>();

        foreach (Vector2Int cell in groundCells)
        {
            if (Vector2Int.Distance(cell, Vector2Int.zero)
                < minimumEnemyDistance)
                continue;

            if (IsInsideClearing(cell, 0))
            {
                possiblePositions.Add(cell);
            }
        }

        if (possiblePositions.Count == 0)
        {
            Debug.LogWarning("Não existem posições para inimigos!");
            return;
        }

        int amount = Mathf.Min(
            enemyCount,
            possiblePositions.Count
        );

        for (int i = 0; i < amount; i++)
        {
            int index = rng.Next(possiblePositions.Count);

            Vector2Int cell = possiblePositions[index];

            possiblePositions.RemoveAt(index);

            Vector3 position = groundTilemap.GetCellCenterWorld(
                new Vector3Int(cell.x, cell.y, 0)
            );

            GameObject prefab = enemyPrefabs[
                rng.Next(enemyPrefabs.Length)
            ];

            if (prefab == null)
                continue;

            GameObject enemy = Instantiate(
                prefab,
                position,
                Quaternion.identity,
                enemyParent
            );

            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

            if (enemyAI != null)
            {
                enemyAI.player = player;
            }
        }
    }

    private bool IsInsideClearing(
        Vector2Int position,
        int extraRadius)
    {
        for (int i = 0; i < clearingCenters.Count; i++)
        {
            float distance = Vector2Int.Distance(
                position,
                clearingCenters[i]
            );

            if (distance <= clearingRadii[i] + extraRadius)
                return true;
        }

        return false;
    }

    private int NextRange(int min, int max)
    {
        return rng.Next(min, max + 1);
    }

    private void ClearChildren(Transform parent)
    {
        if (parent == null)
            return;

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }

    private void ClearGeneratedTiles()
    {
        foreach (TileBase tile in generatedGroundTiles)
        {
            if (tile != null)
                Destroy(tile);
        }

        foreach (Sprite sprite in generatedSprites)
        {
            if (sprite != null)
                Destroy(sprite);
        }

        generatedGroundTiles.Clear();
        generatedSprites.Clear();
    }

    private void OnDestroy()
    {
        ClearGeneratedTiles();
    }
}
