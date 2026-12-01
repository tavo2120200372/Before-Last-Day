using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2.5f;
    public int maxActiveEnemies = 5;

    public float outsideOffset = 2f;
    public float minSpawnY = 1.2f;
    public float maxSpawnY = 4.2f;

    private float timer;

    void Start()
    {
        SpawnEnemy();
    }

    void Update()
    {
        if (GameManager.instance != null && !GameManager.instance.CanSpawnMore())
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null)
            return;

        if (GameManager.instance != null && !GameManager.instance.CanSpawnMore())
            return;

        if (GameObject.FindGameObjectsWithTag("Enemy").Length >= maxActiveEnemies)
            return;

        Camera cam = Camera.main;
        if (cam == null) return;

        float screenHalfHeight = cam.orthographicSize;
        float screenHalfWidth = screenHalfHeight * cam.aspect;

        float randomY = Random.Range(minSpawnY, maxSpawnY);

        Vector3 spawnPos;
        int moveDirection;

        if (Random.value < 0.5f)
        {
            spawnPos = new Vector3(
                cam.transform.position.x - screenHalfWidth - outsideOffset,
                randomY,
                0f
            );
            moveDirection = 1;
        }
        else
        {
            spawnPos = new Vector3(
                cam.transform.position.x + screenHalfWidth + outsideOffset,
                randomY,
                0f
            );
            moveDirection = -1;
        }

        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        FlyEyeMovement movement = enemy.GetComponent<FlyEyeMovement>();
        if (movement != null)
            movement.SetMoveDirection(moveDirection);
    }
}