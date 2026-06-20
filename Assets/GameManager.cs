using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public PlayerController player;
    public ObstacleSpawner spawner;

    public float distanceThreshold = 20f;
    private float nextDistance;

    public int level = 1;

    public float speedIncrease = 1f;
    public float spawnDecrease = 0.2f;

    [Header("Boss Fight")]
    public float bossDistance = 300f;          // jarak boss muncul
    public GameObject bossPrefab;              // prefab boss
    public float bossSpawnOffsetX = 15f;       // spawn boss sejauh ini di depan player
    public float smoothStopDuration = 2f;      // durasi smooth stop

    [Header("Boss Arena")]
    public float arenaLeftOffset = -3f;        // batas kiri arena dari posisi player saat stop
    public float arenaRightOffset = 12f;       // batas kanan arena

    [HideInInspector] public bool isBossFight = false;
    private bool bossTriggered = false;

    // posisi arena
    [HideInInspector] public float arenaLeftBound;
    [HideInInspector] public float arenaRightBound;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        nextDistance = distanceThreshold;
    }

    void Update()
    {
        if (isBossFight || bossTriggered) return;

        if (player.distance >= bossDistance)
        {
            bossTriggered = true;
            StartCoroutine(StartBossFight());
            return;
        }

        if (player.transform.position.x >= nextDistance)
        {
            LevelUp();
            nextDistance += distanceThreshold;
        }
    }

    void LevelUp()
    {
        level++;

        player.speed += speedIncrease;

        spawner.spawnRate -= spawnDecrease;

        if (spawner.spawnRate < 0.5f)
            spawner.spawnRate = 0.5f;

        Debug.Log("Level Up: " + level);
    }

    IEnumerator StartBossFight()
    {
        Debug.Log("BOSS FIGHT DIMULAI!");

        // 1. Matikan obstacle spawner
        if (spawner != null)
            spawner.enabled = false;

        // 2. Hapus semua obstacle yang masih ada
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obs in obstacles)
        {
            Destroy(obs);
        }

        // 3. Smooth stop — kurangi speed pelan-pelan
        float startSpeed = player.speed;
        float elapsed = 0f;

        while (elapsed < smoothStopDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / smoothStopDuration;
            // ease out — melambat natural
            float easedT = 1f - Mathf.Pow(1f - t, 3f);
            player.speed = Mathf.Lerp(startSpeed, 0f, easedT);
            yield return null;
        }

        player.speed = 0f;

        // 4. Matikan background loop
        BackgroundLoop[] bgLoops = FindObjectsByType<BackgroundLoop>(FindObjectsSortMode.None);
        foreach (BackgroundLoop bg in bgLoops)
        {
            bg.enabled = false;
        }

        // 5. Tentukan batas arena
        float playerX = player.transform.position.x;
        arenaLeftBound = playerX + arenaLeftOffset;
        arenaRightBound = playerX + arenaRightOffset;

        // 6. Spawn boss di kanan layar
        if (bossPrefab != null)
        {
            float spawnX = playerX + bossSpawnOffsetX;
            float spawnY = player.transform.position.y;
            Vector3 bossPos = new Vector3(spawnX, spawnY, 0f);

            GameObject boss = Instantiate(bossPrefab, bossPos, Quaternion.identity);

            // set referensi player ke boss
            BossController bc = boss.GetComponent<BossController>();
            if (bc != null)
            {
                bc.player = player.transform;
            }
        }

        // 7. Switch player ke mode boss fight
        isBossFight = true;
        player.EnterBossFight(arenaLeftBound, arenaRightBound);

        // 8. Lock kamera di posisi arena
        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
            cam.LockCamera();

        // 9. Tampilkan Boss HP bar
        if (UIManager.instance != null)
            UIManager.instance.ShowBossHP();

        Debug.Log("Arena bounds: " + arenaLeftBound + " to " + arenaRightBound);
    }
}