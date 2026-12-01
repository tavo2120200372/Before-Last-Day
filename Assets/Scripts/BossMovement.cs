using UnityEngine;
using System.Collections;

public class BossMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 2f;
    public float chaseDistance = 8f;
    public float stopDistance = 0.2f;
    public float followOffsetY = 0.3f;

    [Header("Retroceso")]
    public float retreatDistance = 1.5f;
    public float retreatSpeed = 4f;
    public float pauseAfterRetreat = 0.4f;

    private Transform player;
    private bool isDead = false;
    private bool isRetreating = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (isDead || player == null || isRetreating) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= chaseDistance)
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
                    speed * Time.deltaTime
                );
            }

            FlipTowardsPlayer();
        }
    }

    void FlipTowardsPlayer()
    {
        if (player == null) return;

        Vector3 scale = transform.localScale;

        if (player.position.x > transform.position.x)
            scale.x = -Mathf.Abs(scale.x);
        else
            scale.x = Mathf.Abs(scale.x);

        transform.localScale = scale;
    }

    public void StartRetreat()
    {
        if (!isRetreating && player != null)
        {
            StartCoroutine(RetreatCoroutine());
        }
    }

    IEnumerator RetreatCoroutine()
    {
        isRetreating = true;

        Vector3 retreatDirection = (transform.position - player.position).normalized;
        Vector3 retreatTarget = transform.position + retreatDirection * retreatDistance;

        while (Vector3.Distance(transform.position, retreatTarget) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                retreatTarget,
                retreatSpeed * Time.deltaTime
            );
            yield return null;
        }

        yield return new WaitForSeconds(pauseAfterRetreat);
        isRetreating = false;
    }

    public void StopBoss()
    {
        isDead = true;
    }
}