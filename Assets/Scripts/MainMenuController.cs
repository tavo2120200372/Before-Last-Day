using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Escena a cargar")]
    public string firstLevelName = "Nivel1";

    [Header("Botón opcional")]
    public GameObject startButton;

    void Start()
    {
        if (startButton != null)
            startButton.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene(firstLevelName);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}