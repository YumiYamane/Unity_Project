using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject[] starPrefabs;
    public float spawnAreaSize = 5f;
    public float spawnInterval = 2f;
    public float spawnHeight = 5f;
    
    private bool isSpawning = true;
    
    void Start()
    {
        InvokeRepeating(nameof(SpawnStar), 1f, spawnInterval);
    }
    
    void SpawnStar()
    {
        if (!isSpawning) return;
        
        Vector3 pos = new Vector3(
            Random.Range(-spawnAreaSize, spawnAreaSize),
            spawnHeight,
            Random.Range(-spawnAreaSize, spawnAreaSize)
        );
        
        int index = Random.Range(0, starPrefabs.Length);
        GameObject star = Instantiate(starPrefabs[index], pos, Quaternion.identity);
        
        // Destroy after 10 seconds if not collected
        Destroy(star, 10f);
    }
    
    public void StopSpawning()
    {
        isSpawning = false;
        CancelInvoke(nameof(SpawnStar));
    }
    
    public void StartSpawning()
    {
        if (!isSpawning)
        {
            isSpawning = true;
            InvokeRepeating(nameof(SpawnStar), 0f, spawnInterval);
        }
    }
}