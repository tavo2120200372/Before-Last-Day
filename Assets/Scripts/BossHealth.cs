using UnityEngine;
using System.Collections;

public class BossHealth : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 20;
    private int currentHealth;

    [Header("Parpadeo al recibir daño")]
    public Color hitColor = Color.white;
    public float flashDuration = 0.08f;
    public int flashCount = 2;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isDead = false;
    private Coroutine flashCoroutine;
    private BossMovement bossMovement;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossMovement = GetComponent<BossMovement>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (spriteRenderer != null)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
                spriteRenderer.color = originalColor;
            }

            flashCoroutine = StartCoroutine(FlashEffect());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator FlashEffect()
    {
        if (spriteRenderer == null) yield break;

        for (int i = 0; i < flashCount; i++)
        {
            spriteRenderer.color = hitColor;
            yield return new WaitForSeconds(flashDuration);

            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(flashDuration);
        }

        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        if (bossMovement != null)
            bossMovement.StopBoss();

        FindObjectOfType<BossLevelManager>()?.BossDefeated();

        Destroy(gameObject, 0.4f);
    }
}