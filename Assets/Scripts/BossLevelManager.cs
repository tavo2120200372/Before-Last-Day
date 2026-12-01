using UnityEngine;
using UnityEngine.SceneManagement;

public class BossLevelManager : MonoBehaviour
{
    [Header("Después del boss")]
    public float delayBeforeNextScene = 2f;
    public string nextSceneName = "Menu";

    public void BossDefeated()
    {
        Debug.Log("Boss derrotado");
        Invoke(nameof(LoadNextScene), delayBeforeNextScene);
    }

    void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}