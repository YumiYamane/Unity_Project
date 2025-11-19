using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject[] starPrefabs;
    public float spawnAreaSize = 5f;
    public float spawnInterval = 2f;

    void Start() {
        InvokeRepeating(nameof(SpawnStar), 1f, spawnInterval);
    }

    void SpawnStar() {
        Vector3 pos = new Vector3(
            Random.Range(-spawnAreaSize, spawnAreaSize),
            5f,
            Random.Range(-spawnAreaSize, spawnAreaSize)
        );
        int index = Random.Range(0, starPrefabs.Length);
        GameObject star = Instantiate(starPrefabs[index], pos, Quaternion.identity);
        Destroy(star, 10f);
    }
    
    public void StopSpawning() {
        CancelInvoke(nameof(SpawnStar));
    }
}
