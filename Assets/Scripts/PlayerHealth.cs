using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vidas")]
    public int maxLives = 3;
    private int currentLives;

    [Header("UI Corazones")]
    public Image[] hearts;

    [Header("Daño")]
    public float invulnerabilityTime = 1f;
    private bool isInvulnerable = false;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    [Header("Parpadeo")]
    public float blinkInterval = 0.1f;
    private SpriteRenderer spriteRenderer;

    private Animator animator;

    private void Start()
    {
        currentLives = maxLives;
        UpdateHearts();

        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;

        currentLives -= damage;

        if (currentLives < 0)
            currentLives = 0;

        if (animator != null)
        {
            animator.SetTrigger("takeHit");
        }

        UpdateHearts();

        if (currentLives <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(InvulnerabilityCoroutine());
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < currentLives;
        }
    }

    void Die()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        gameObject.SetActive(false);
    }

    IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        float elapsed = 0f;

        while (elapsed < invulnerabilityTime)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        spriteRenderer.enabled = true;
        isInvulnerable = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Lava"))
        {
            Die();
            return;
        }

        if (other.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}