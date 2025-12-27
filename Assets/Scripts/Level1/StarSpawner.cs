using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject[] starPrefabs;
    public GameObject meteorPrefab;

    public float spawnAreaSize = 5f;
    public float spawnInterval = 2f;
    public float spawnHeight = 5f;

    [Range(0f, 1f)]
    public float meteorChance = 0.30f; // 30% chance to spawn meteor

    private bool isSpawning = true;

    void Start()
    {
        InvokeRepeating(nameof(SpawnObject), 1f, spawnInterval);
    }

    void SpawnObject()
    {
        if (!isSpawning) return;

        Vector3 pos = new Vector3(
            Random.Range(-spawnAreaSize, spawnAreaSize),
            spawnHeight,
            Random.Range(-spawnAreaSize, spawnAreaSize)
        );

        bool spawnMeteor = Random.value < meteorChance;

        if (spawnMeteor && meteorPrefab != null)
        {
            GameObject meteor = Instantiate(meteorPrefab, pos, Quaternion.identity);
            Destroy(meteor, 6f);
        }
        else
        {
            int index = Random.Range(0, starPrefabs.Length);
            GameObject star = Instantiate(starPrefabs[index], pos, Quaternion.identity);
            Destroy(star, 3f);
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
        CancelInvoke(nameof(SpawnObject));
    }
}