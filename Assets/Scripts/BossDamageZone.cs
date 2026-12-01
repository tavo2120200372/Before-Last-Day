using UnityEngine;
using System.Collections;

public class BossDamageZone : MonoBehaviour
{
    public int damage = 1;
    public float damageCooldown = 1f;

    private bool canDamage = true;
    private BossMovement bossMovement;

    void Start()
    {
        bossMovement = GetComponentInParent<BossMovement>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canDamage) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);

                if (bossMovement != null)
                {
                    bossMovement.StartRetreat();
                }

                StartCoroutine(DamageCooldownCoroutine());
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