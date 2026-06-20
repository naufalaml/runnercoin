using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public float spawnRate = 2f;
    public float minY = -1f;
    public float maxY = 3f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(Camera.main.transform.position.x + 10f, randomY, 0f);
        Instantiate(coinPrefab, spawnPos, Quaternion.identity);
    }
}