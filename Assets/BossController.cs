using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    public static BossController instance;

    [Header("Stats")]
    public int maxHP = 20;
    private int currentHP;

    [Header("Movement")]
    public float walkSpeed = 2f;
    public float minDistanceToPlayer = 3f; // jarak minimum sebelum serang melee

    [Header("Attack Settings")]
    public float attackCooldown = 3f;       // waktu antar serangan
    public float cleaveRange = 2.5f;        // jarak cleave bisa kena player
    public float cleaveDamageDelay = 0.5f;  // delay sebelum damage cleave

    [Header("Projectile Attack")]
    public GameObject projectilePrefab;     // prefab projectile boss
    public Transform projectileSpawnPoint;  // titik spawn projectile
    public int projectileCount = 3;         // jumlah projectile per serangan

    [Header("Ground Slam")]
    public GameObject slamObstaclePrefab;   // obstacle yang spawn di posisi player

    [Header("References")]
    public Transform player;

    // State
    private enum BossState { Idle, Walking, Attacking, TakeHit, Dead }
    private BossState currentState = BossState.Idle;

    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private float attackTimer;
    private bool isDead = false;
    private bool isEntering = true; // boss sedang masuk arena

    // posisi arena boss
    private float arenaRightBound;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentHP = maxHP;
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        attackTimer = attackCooldown;

        // update UI
        if (UIManager.instance != null)
            UIManager.instance.UpdateBossHP(currentHP, maxHP);

        // mulai entrance — boss jalan masuk dari kanan
        StartCoroutine(BossEntrance());
    }

    IEnumerator BossEntrance()
    {
        isEntering = true;
        currentState = BossState.Walking;

        if (anim != null)
            anim.SetBool("isWalking", true);

        // tentukan posisi tujuan (beberapa unit di depan player)
        float targetX = player.position.x + 8f;
        arenaRightBound = targetX + 2f;

        // jalan ke posisi target
        while (transform.position.x > targetX)
        {
            transform.Translate(Vector2.left * walkSpeed * Time.deltaTime);
            yield return null;
        }

        if (anim != null)
            anim.SetBool("isWalking", false);

        currentState = BossState.Idle;
        isEntering = false;
    }

    void Update()
    {
        if (isDead || isEntering) return;

        // hadap ke player
        FacePlayer();

        // timer serangan
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f && currentState == BossState.Idle)
        {
            ChooseRandomAttack();
            attackTimer = Random.Range(attackCooldown * 0.7f, attackCooldown * 1.3f);
        }
    }

    void FacePlayer()
    {
        if (player == null || spriteRenderer == null) return;

        // flip sprite berdasarkan posisi player
        if (player.position.x < transform.position.x)
            spriteRenderer.flipX = false; // hadap kiri (default)
        else
            spriteRenderer.flipX = true; // hadap kanan
    }

    void ChooseRandomAttack()
    {
        int attack = Random.Range(0, 3);

        switch (attack)
        {
            case 0:
                StartCoroutine(CleaveAttack());
                break;
            case 1:
                StartCoroutine(ProjectileAttack());
                break;
            case 2:
                StartCoroutine(GroundSlamAttack());
                break;
        }
    }

    // === SERANGAN 1: Walk + Cleave ===
    IEnumerator CleaveAttack()
    {
        currentState = BossState.Walking;

        if (anim != null)
            anim.SetBool("isWalking", true);

        // jalan ke arah player sampai cukup dekat
        float walkDuration = 1.5f;
        float elapsed = 0f;

        while (elapsed < walkDuration)
        {
            if (isDead) yield break;

            float direction = (player.position.x < transform.position.x) ? -1f : 1f;
            transform.Translate(Vector2.right * direction * walkSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;

            // kalau sudah cukup dekat, langsung serang
            float dist = Mathf.Abs(transform.position.x - player.position.x);
            if (dist <= cleaveRange)
                break;

            yield return null;
        }

        if (anim != null)
            anim.SetBool("isWalking", false);

        // Cleave!
        currentState = BossState.Attacking;
        if (anim != null)
            anim.SetTrigger("cleave");

        // tunggu sebentar lalu cek apakah player kena
        yield return new WaitForSeconds(cleaveDamageDelay);

        if (!isDead)
        {
            float dist = Mathf.Abs(transform.position.x - player.position.x);
            if (dist <= cleaveRange)
            {
                // player kena cleave!
                PlayerController pc = player.GetComponent<PlayerController>();
                if (pc != null)
                    pc.TakeBossHit();
            }
        }

        yield return new WaitForSeconds(0.5f);

        // kembali ke posisi semula (jalan mundur)
        if (!isDead)
        {
            StartCoroutine(ReturnToPosition());
        }
    }

    // === SERANGAN 2: Spawn Projectile ===
    IEnumerator ProjectileAttack()
    {
        currentState = BossState.Attacking;

        if (anim != null)
            anim.SetTrigger("cleave"); // pakai animasi cleave untuk aksi serang

        yield return new WaitForSeconds(0.3f);

        // spawn projectile ke arah player
        for (int i = 0; i < projectileCount; i++)
        {
            if (isDead) yield break;

            if (projectilePrefab != null)
            {
                Vector3 spawnPos = projectileSpawnPoint != null ?
                    projectileSpawnPoint.position : transform.position;

                // variasi posisi Y
                spawnPos.y += Random.Range(-1f, 1f);

                GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
                BossProjectile bp = proj.GetComponent<BossProjectile>();
                if (bp != null)
                {
                    Vector2 dir = (player.position - transform.position).normalized;
                    bp.SetDirection(dir);
                }
            }

            yield return new WaitForSeconds(0.3f);
        }

        yield return new WaitForSeconds(0.5f);
        if (!isDead)
            currentState = BossState.Idle;
    }

    // === SERANGAN 3: Ground Slam ===
    IEnumerator GroundSlamAttack()
    {
        currentState = BossState.Attacking;

        if (anim != null)
            anim.SetTrigger("cleave"); // pakai animasi cleave

        yield return new WaitForSeconds(0.4f);

        if (!isDead && slamObstaclePrefab != null)
        {
            // spawn obstacle di posisi player (sedikit di depan)
            Vector3 slamPos = player.position + new Vector3(Random.Range(-1f, 2f), 2f, 0f);
            Instantiate(slamObstaclePrefab, slamPos, Quaternion.identity);
        }

        yield return new WaitForSeconds(0.8f);
        if (!isDead)
            currentState = BossState.Idle;
    }

    // Kembali ke posisi arena kanan
    IEnumerator ReturnToPosition()
    {
        currentState = BossState.Walking;

        if (anim != null)
            anim.SetBool("isWalking", true);

        float targetX = player.position.x + 6f;
        float direction = (targetX > transform.position.x) ? 1f : -1f;

        float elapsed = 0f;
        while (elapsed < 2f)
        {
            if (isDead) yield break;

            transform.Translate(Vector2.right * direction * walkSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;

            if (Mathf.Abs(transform.position.x - targetX) < 0.5f)
                break;

            yield return null;
        }

        if (anim != null)
            anim.SetBool("isWalking", false);

        currentState = BossState.Idle;
    }

    // === KENA TEMBAK ===
    public void TakeHit()
    {
        if (isDead) return;

        currentHP--;

        // update UI
        if (UIManager.instance != null)
            UIManager.instance.UpdateBossHP(currentHP, maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(TakeHitEffect());
        }
    }

    IEnumerator TakeHitEffect()
    {
        if (anim != null)
            anim.SetTrigger("takeHit");

        // flash merah
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.color = Color.white;
        }
    }

    void Die()
    {
        isDead = true;
        currentState = BossState.Dead;

        // stop semua coroutine serangan
        StopAllCoroutines();

        if (anim != null)
        {
            anim.SetBool("isWalking", false);
            anim.SetTrigger("death");
        }

        // matikan collider
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        // tampilkan victory setelah animasi death
        StartCoroutine(VictoryDelay());
    }

    IEnumerator VictoryDelay()
    {
        yield return new WaitForSeconds(2f);

        if (UIManager.instance != null)
            UIManager.instance.ShowVictory();
    }
}
