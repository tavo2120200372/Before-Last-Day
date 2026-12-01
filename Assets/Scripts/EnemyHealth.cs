using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public int health = 2;

    public Color hitColor = Color.white;
    public float flashDuration = 0.1f;

    private Animator animator;
    private Collider2D enemyCollider;
    private Rigidbody2D rb;
    private FlyEyeMovement movementScript;
    private SpriteRenderer spriteRenderer;

    private bool isDead = false;
    private Color originalColor;
    private Coroutine flashCoroutine;

    void Start()
    {
        animator = GetComponent<Animator>();
        enemyCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<FlyEyeMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void TakeDamage(int damage, Vector2 hitDirection)
    {
        if (isDead) return;

        health -= damage;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            spriteRenderer.color = originalColor;
        }

        flashCoroutine = StartCoroutine(FlashEffect());

        if (movementScript != null)
            movementScript.StartHitKnockback(hitDirection);

        if (health <= 0)
        {
            HandleDeath();
        }
    }

    IEnumerator FlashEffect()
{
    if (spriteRenderer == null) yield break;

    int flashCount = 3;
    float singleFlashTime = flashDuration / (flashCount * 2);

    for (int i = 0; i < flashCount; i++)
    {
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(singleFlashTime);

        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(singleFlashTime);
    }

    spriteRenderer.enabled = true;
    flashCoroutine = null;
}

    void HandleDeath()
    {
        if (isDead) return;

        isDead = true;

        if (movementScript != null)
            movementScript.StopMovement();

        if (enemyCollider != null)
            enemyCollider.enabled = false;

        if (rb != null)
            rb.velocity = Vector2.zero;

        if (animator != null)
            animator.SetTrigger("Die");

        if (GameManager.instance != null)
            GameManager.instance.EnemyKilled();
    }

    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }
}