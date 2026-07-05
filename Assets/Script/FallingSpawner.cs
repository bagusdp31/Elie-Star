using System.Collections;
using UnityEngine;

public class FallingSpawner : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Prefabs")]
    public GameObject[] itemPrefabs;
    public GameObject[] bombPrefabs;

    [Header("Difficulty")]
    public float spawnInterval = 1.2f;
    public float currentFallSpeed = 4f;

    [Range(0f, 1f)]
    public float bombChance = 0.2f;

    private Coroutine spawnCoroutine;

    void Start()
    {
        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (GameManager.instance != null && GameManager.instance.IsGameOver)
            {
                continue;
            }

            SpawnObject();
        }
    }

    void SpawnObject()
    {
        if (spawnPoints.Length == 0) return;

        Transform selectedSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject selectedPrefab;

        bool spawnBomb = Random.value < bombChance;

        if (spawnBomb && bombPrefabs.Length > 0)
        {
            selectedPrefab = bombPrefabs[Random.Range(0, bombPrefabs.Length)];
        }
        else
        {
            selectedPrefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
        }

        GameObject newObject = Instantiate(
            selectedPrefab,
            selectedSpawnPoint.position,
            Quaternion.identity
        );

        FallingObject fallingObject = newObject.GetComponent<FallingObject>();

        if (fallingObject != null)
        {
            fallingObject.fallSpeed = currentFallSpeed;
        }
    }

    public void SetDifficulty(int level)
    {
        if (level == 1)
        {
            spawnInterval = 1.2f;
            currentFallSpeed = 4f;
            bombChance = 0.2f;
        }
        else if (level == 2)
        {
            spawnInterval = 1.0f;
            currentFallSpeed = 5f;
            bombChance = 0.25f;
        }
        else if (level == 3)
        {
            spawnInterval = 0.8f;
            currentFallSpeed = 6f;
            bombChance = 0.3f;
        }
        else if (level == 4)
        {
            spawnInterval = 0.65f;
            currentFallSpeed = 7f;
            bombChance = 0.35f;
        }
        else if (level == 5)
        {
            spawnInterval = 0.5f;
            currentFallSpeed = 8f;
            bombChance = 0.4f;
        }
    }
}