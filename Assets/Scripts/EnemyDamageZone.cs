using UnityEngine;
using System.Collections;

public class EnemyDamageZone : MonoBehaviour
{
    public int damage = 1;
    public float damageCooldown = 1f;

    private bool canDamage = true;
    private FlyEyeMovement enemyMovement;

    void Start()
    {
        enemyMovement = GetComponentInParent<FlyEyeMovement>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canDamage) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);

                if (enemyMovement != null)
                {
                    enemyMovement.StartRetreat();
                }

                StartCoroutine(DamageCooldownCoroutine());
            }
            else
            {
                Debug.LogWarning("Se detectó al Player, pero no se encontró PlayerHealth.");
            }
        }
    }

    IEnumerator DamageCooldownCoroutine()
    {
        canDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canDamage = true;
    }
}