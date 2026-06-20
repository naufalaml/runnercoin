using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;
    public int maxJump = 2;
    public float distance = 0f;

    public GameObject bulletPrefab;
    public Transform shootPoint;

    private float startX;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private int jumpCount;
    private bool isGrounded;
    private bool hasShield;
    public TextMeshProUGUI distanceText;

    [Header("Boss Fight")]
    private bool isBossFight = false;
    public float bossFightMoveSpeed = 5f; // kecepatan gerak saat boss fight
    private float arenaLeftBound;
    private float arenaRightBound;
    private int shieldCount = 0; // jumlah shield (bisa stack)

    void Start()
    {
        startX = transform.position.x;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        jumpCount = 0;
        anim.SetBool("isJumping", false);

        // cek apakah punya shield dari store
        hasShield = PlayerPrefs.GetInt("HasShield", 0) == 1;
    }

    void Update()
    {
        //  hitung jarak
        distance = transform.position.x - startX;

        // kirim ke UI
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.UpdateDistance(distance);
        }

        if (isBossFight)
        {
            BossFightUpdate();
        }
        else
        {
            RunModeUpdate();
        }
    }

    // === MODE ENDLESS RUN ===
    void RunModeUpdate()
    {
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);

        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Jump();
        }
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    // === MODE BOSS FIGHT ===
    void BossFightUpdate()
    {
        float moveX = 0f;

        // gerak kiri-kanan pakai Arrow Keys atau A/D
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            moveX = -1f;
            if (spriteRenderer != null) spriteRenderer.flipX = true;
        }
        else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            moveX = 1f;
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }

        rb.linearVelocity = new Vector2(moveX * bossFightMoveSpeed, rb.linearVelocity.y);

        // batasi posisi dalam arena
        float clampedX = Mathf.Clamp(transform.position.x, arenaLeftBound, arenaRightBound);
        if (transform.position.x != clampedX)
        {
            transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        // lompat
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Jump();
        }

        // tembak pakai klik kiri mouse atau F
        if (Mouse.current.leftButton.wasPressedThisFrame ||
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            Shoot();
        }

        // restart
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // Dipanggil oleh GameManager saat boss fight dimulai
    public void EnterBossFight(float leftBound, float rightBound)
    {
        isBossFight = true;
        arenaLeftBound = leftBound;
        arenaRightBound = rightBound;
        speed = 0f;

        // reset velocity
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        Debug.Log("Player masuk mode Boss Fight!");
    }

    void Jump()
    {
        if (jumpCount < maxJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;

            anim.SetBool("isJumping", true);
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("bulletPrefab belum di-assign di Inspector!");
            return;
        }
        if (shootPoint == null)
        {
            Debug.LogError("shootPoint belum di-assign di Inspector!");
            return;
        }
        Debug.Log("Shooting bullet from: " + shootPoint.position);
        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            if (isBossFight)
            {
                // saat boss fight, bullet speed tetap (tidak tergantung player speed)
                bulletScript.SetSpeed(0f);
            }
            else
            {
                bulletScript.SetSpeed(speed);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Nabrak: " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            jumpCount = 0;

            anim.SetBool("isJumping", false);
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            HandleObstacleHit(collision.gameObject);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    // untuk obstacle yang pakai Is Trigger (bird)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            HandleObstacleHit(collision.gameObject);
        }
    }


    void HandleObstacleHit(GameObject obstacle)
    {
        if (hasShield)
        {
            hasShield = false;

            // hapus shield dari save (sudah terpakai)
            PlayerPrefs.SetInt("HasShield", 0);
            PlayerPrefs.Save();

            // hancurkan obstacle yang kena
            Destroy(obstacle);

            Debug.Log("Shield melindungi! Shield habis.");

            // efek visual: player kedip
            StartCoroutine(ShieldBreakEffect());
            return;
        }

        GameOver();
    }

    // Dipanggil oleh BossController atau BossProjectile
    public void TakeBossHit()
    {
        if (hasShield)
        {
            hasShield = false;
            PlayerPrefs.SetInt("HasShield", 0);
            PlayerPrefs.Save();

            Debug.Log("Shield melindungi dari serangan boss!");
            StartCoroutine(ShieldBreakEffect());
            return;
        }

        GameOver();
    }

    System.Collections.IEnumerator ShieldBreakEffect()
    {
        // player kedip 5x sebagai tanda shield pecah
        for (int i = 0; i < 5; i++)
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);
            if (spriteRenderer != null)
                spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
    }

    void GameOver()
    {
        Debug.Log("GAME OVER!");
        UIManager.instance.ShowGameOver();
    }
}