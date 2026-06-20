using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float speed = 8f;
    public float lifetime = 5f;

    private Vector2 direction;

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
    }

    void Start()
    {
        // otomatis hancurkan setelah beberapa detik
        Destroy(gameObject, lifetime);

        // pastikan ada default direction (ke kiri)
        if (direction == Vector2.zero)
            direction = Vector2.left;
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController pc = collision.GetComponent<PlayerController>();
            if (pc != null)
                pc.TakeBossHit();

            Destroy(gameObject);
        }

        // hancurkan kalau kena ground
        if (collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
