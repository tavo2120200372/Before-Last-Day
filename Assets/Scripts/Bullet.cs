using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 2f;
    public int damage = 1;

    private int direction = 1;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
    }

    public void SetDirection(int dir)
    {
        direction = dir;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * dir;
        transform.localScale = scale;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Primero revisar si golpeó al boss
        BossHealth bossHealth = other.GetComponent<BossHealth>();
        if (bossHealth != null)
        {
            bossHealth.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Luego revisar enemigos normales
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                Vector2 hitDirection = (other.transform.position - transform.position).normalized;
                enemy.TakeDamage(damage, hitDirection);
            }

            Destroy(gameObject);
            return;
        }

        // Destruir bala al tocar el suelo
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
            return;
        }
    }
}