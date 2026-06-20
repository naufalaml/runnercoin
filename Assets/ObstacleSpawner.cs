using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Ground Obstacles")]
    public GameObject[] obstacles;
    public float spawnRate = 1.5f;
    public float offsetY = 0.5f;
    public Transform ground;

    [Header("Flying Obstacles (Bird)")]
    public GameObject[] birds;
    public float birdSpawnRate = 3f;
    public float birdMinY = -1f;  // ketinggian minimum bird
    public float birdMaxY = 2f;   // ketinggian maksimum bird

    private float timer;
    private float birdTimer;

    void Update()
    {
        timer += Time.deltaTime;
        birdTimer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnObstacle();
            timer = 0f;
        }

        if (birdTimer >= birdSpawnRate)
        {
            SpawnBird();
            birdTimer = 0f;
        }
    }

    void SpawnObstacle()
    {
        if (obstacles == null || obstacles.Length == 0) return;

        int index = Random.Range(0, obstacles.Length);
        GameObject obj = obstacles[index];

        if (obj == null) return;

        // ambil posisi kamera
        float camRight = Camera.main.transform.position.x;

        // spawn di luar layar kanan
        float spawnX = camRight + 10f;

        float y = ground.position.y + offsetY;

        Vector3 spawnPos = new Vector3(spawnX, y, 0f);

        Instantiate(obj, spawnPos, Quaternion.identity);
    }

    void SpawnBird()
    {
        if (birds == null || birds.Length == 0) return;

        int index = Random.Range(0, birds.Length);
        GameObject bird = birds[index];

        if (bird == null) return;

        // spawn di luar layar kanan
        float camRight = Camera.main.transform.position.x;
        float spawnX = camRight + 12f;

        // ketinggian random
        float y = Random.Range(birdMinY, birdMaxY);

        Vector3 spawnPos = new Vector3(spawnX, y, 0f);

        Instantiate(bird, spawnPos, Quaternion.identity);
    }
}