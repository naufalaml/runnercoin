using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float bonusSpeed = 10f; // speed tambahan di atas speed player
    public float maxDistance = 20f;

    private float speed;
    private Vector3 spawnPosition;

    // dipanggil oleh PlayerController setelah Instantiate
    public void SetSpeed(float playerSpeed)
    {
        speed = playerSpeed + bonusSpeed;
    }

    void Start()
    {
        spawnPosition = transform.position;
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        // hapus kalau sudah terlalu jauh dari titik spawn
        float distanceTraveled = transform.position.x - spawnPosition.x;
        if (distanceTraveled > maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            return;
        }

        // kena boss
        if (collision.CompareTag("Boss"))
        {
            BossController boss = collision.GetComponent<BossController>();
            if (boss != null)
            {
                boss.TakeHit();
            }
            Destroy(gameObject);
            return;
        }

        // kena obstacle
        if (collision.CompareTag("Obstacle"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}