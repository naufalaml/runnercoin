using UnityEngine;

public class BirdMove : MonoBehaviour
{
    public float speed = 7f;

    void Update()
    {
        // bird terbang ke kiri
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // hancurkan kalau sudah jauh di belakang kamera
        float camLeft = Camera.main.transform.position.x - 15f;
        if (transform.position.x < camLeft)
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
    }
}
