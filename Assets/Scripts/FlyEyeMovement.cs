using UnityEngine;
using System.Collections;

public class FlyEyeMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 2.2f;
    public float chaseSpeed = 3f;
    public float chaseDistance = 6f;
    public float followOffsetY = 0f;
    public float stopDistance = 0.2f;

    [Header("Combate")]
    public float retreatDistance = 1.5f;
    public float retreatSpeed = 3.5f;
    public float pauseAfterRetreat = 0.5f;

    [Header("Knockback por impacto")]
    public float hitKnockbackDistance = 1f;
    public float hitKnockbackSpeed = 4f;

    private int direction = 1;
    private Transform player;

    private bool isDead = false;
    private bool isRetreating = false;
    private bool isPaused = false;
    private bool isHitKnockback = false;

    private Vector3 retreatTarget;
    private Vector3 hitKnockbackTarget;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        ApplyFacing();
    }

    void Update()
    {
        if (isDead || player == null) return;

        if (isHitKnockback)
        {
            HandleHitKnockback();
            return;
        }

        if (isRetreating)
        {
            HandleRetreat();
            return;
        }

        if (isPaused)
        {
            return;
        }

        HandleChase();
    }

    void HandleChase()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseDistance)
        {
            Vector3 targetPosition = new Vector3(
                player.position.x,
                player.position.y + followOffsetY,
                transform.position.z
            );

            float distanceToTarget = Vector2.Distance(transform.position, targetPosition);

            if (distanceToTarget > stopDistance)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    chaseSpeed * Time.deltaTime
                );
            }

            if (player.position.x > transform.position.x)
                direction = 1;
            else
                direction = -1;

            ApplyFacing();
        }
        else
        {
            transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
        }
    }

    void HandleRetreat()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            retreatTarget,
            retreatSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, retreatTarget) < 0.05f)
        {
            isRetreating = false;
            StartCoroutine(PauseBeforeNextAttack());
        }
    }

    void HandleHitKnockback()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            hitKnockbackTarget,
            hitKnockbackSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, hitKnockbackTarget) < 0.05f)
        {
            isHitKnockback = false;
        }
    }

    IEnumerator PauseBeforeNextAttack()
    {
        isPaused = true;
        yield return new WaitForSeconds(pauseAfterRetreat);
        isPaused = false;
    }

    public void StartRetreat()
    {
        if (player == null) return;

        isRetreating = true;
        isPaused = false;

        Vector2 awayDirection = ((Vector2)transform.position - (Vector2)player.position).normalized;

        if (awayDirection == Vector2.zero)
        {
            awayDirection = Vector2.right * -direction;
        }

        retreatTarget = transform.position + (Vector3)(awayDirection * retreatDistance);

        if (awayDirection.x > 0)
            direction = 1;
        else
            direction = -1;

        ApplyFacing();
    }

    public void StartHitKnockback(Vector2 hitDirection)
{
    isHitKnockback = true;
    isRetreating = false;
    isPaused = false;

    // Retrocede al lado contrario de hacia donde iba moviéndose
    Vector2 knockbackDirection = new Vector2(-direction, 0.5f).normalized;

    hitKnockbackTarget = transform.position + (Vector3)(knockbackDirection * hitKnockbackDistance);
}

    public void SetMoveDirection(int dir)
    {
        direction = dir;
        ApplyFacing();
    }

    void ApplyFacing()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * -direction;
        transform.localScale = scale;
    }

    public void StopMovement()
    {
        isDead = true;
    }
}