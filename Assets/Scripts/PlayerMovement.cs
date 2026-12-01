using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5f;
    public float jumpForce = 8f;

    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.25f;

    [Header("Audio")]
    public AudioClip shootSound;
    private AudioSource audioSource;

    [Header("Slide")]
    public float slideSpeed = 10f;
    public float slideDuration = 0.45f;

    [Header("Gravedad")]
    public float fallMultiplier = 2.5f;
    public float fastFallMultiplier = 5f;

    private float lastFireTime;

    private bool isFacingRight = true;
    private bool isGrounded;
    private bool isSliding = false;

    private Rigidbody2D rb;
    private Animator animator;

    private float moveX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");

        bool isCrouching = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool fastFallInput = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);

        // Si está en slide, solo permitir cancelar con salto
        if (isSliding)
        {
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                StopAllCoroutines();
                EndSlide();
                Jump();
                return;
            }

            animator.SetFloat("yVelocity", rb.velocity.y);
            ApplyBetterGravity(fastFallInput);
            return;
        }

        // Slide o salto con Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isCrouching && isGrounded)
            {
                StartCoroutine(Slide());
                return;
            }

            if (isGrounded)
            {
                Jump();
            }
        }

        // Si está agachado, no se mueve horizontalmente
        if (isCrouching && isGrounded)
        {
            moveX = 0;
        }

        rb.velocity = new Vector2(moveX * speed, rb.velocity.y);

        animator.SetBool("isRunning", moveX != 0 && isGrounded && !isCrouching);
        animator.SetBool("isCrouching", isCrouching && isGrounded);
        animator.SetFloat("yVelocity", rb.velocity.y);

        if (moveX > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
            isFacingRight = true;
        }
        else if (moveX < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            isFacingRight = false;
        }

        // Disparo
        if (Input.GetKeyDown(KeyCode.F) &&
            Time.time >= lastFireTime + fireCooldown &&
            !isSliding)
        {
            lastFireTime = Time.time;
            animator.SetBool("isShooting", true);
            Shoot();
            Invoke(nameof(StopShooting), 0.2f);
        }

        ApplyBetterGravity(fastFallInput);
    }

    void ApplyBetterGravity(bool fastFallInput)
    {
        if (rb.velocity.y < 0)
        {
            float multiplier = fastFallInput ? fastFallMultiplier : fallMultiplier;
            rb.velocity += Vector2.up * Physics2D.gravity.y * (multiplier - 1) * Time.deltaTime;
        }
        else if (rb.velocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
    }

    IEnumerator Slide()
    {
        isSliding = true;
        animator.SetBool("isSliding", true);

        animator.SetBool("isRunning", false);
        animator.SetBool("isCrouching", false);
        animator.SetBool("isShooting", false);

        float direction = isFacingRight ? 1f : -1f;
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            rb.velocity = new Vector2(direction * slideSpeed, rb.velocity.y);
            elapsed += Time.deltaTime;
            yield return null;
        }

        EndSlide();
    }

    void EndSlide()
    {
        isSliding = false;
        animator.SetBool("isSliding", false);
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        animator.SetBool("isJumping", true);
        isGrounded = false;
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        Vector3 offset = isFacingRight
            ? new Vector3(0.12f, 0f, 0f)
            : new Vector3(-0.12f, 0f, 0f);

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position + offset,
            Quaternion.identity
        );

        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            int direction = isFacingRight ? 1 : -1;
            bulletScript.SetDirection(direction);
        }

        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
    }

    void StopShooting()
    {
        animator.SetBool("isShooting", false);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isJumping", false);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}