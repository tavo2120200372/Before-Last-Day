using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Objetivo del nivel")]
    public int enemiesDestroyed = 0;
    public int targetKills = 20;

    [Header("Cambio de nivel")]
    public float nextLevelDelay = 2f;

    private bool levelCompleted = false;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void EnemyKilled()
    {
        if (levelCompleted) return;

        enemiesDestroyed++;
        Debug.Log("Enemigos eliminados: " + enemiesDestroyed + " / " + targetKills);

        if (enemiesDestroyed >= targetKills)
        {
            CompleteLevel();
        }
    }

    void CompleteLevel()
    {
        levelCompleted = true;
        Debug.Log("¡Nivel completado! Cargando siguiente nivel...");
        Invoke(nameof(LoadNextLevel), nextLevelDelay);
    }

    void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("No hay más niveles configurados en Build Settings.");
        }
    }

    public bool CanSpawnMore()
    {
        return !levelCompleted && enemiesDestroyed < targetKills;
    }
}