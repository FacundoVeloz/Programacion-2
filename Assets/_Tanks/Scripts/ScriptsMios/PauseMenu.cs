using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Panel de Pausa")]
    public GameObject panelPause;

    [Header("Escenas y Referencias")]
    public string mainMenuSceneName = "MenuPrincipalTanques";
    public GameOverManager gameOverManager;

    private bool isPaused = false;

    void Start()
    {
        if (gameOverManager == null)
            gameOverManager = FindFirstObjectByType<GameOverManager>();

        if (panelPause != null)
            panelPause.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
        SetCursorForGameplay(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gameOverManager != null && gameOverManager.IsGameEnded)
                return;

            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        if (panelPause != null)
            panelPause.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;
        SetCursorForGameplay(false);
    }

    public void ResumeGame()
    {
        if (panelPause != null)
            panelPause.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
        SetCursorForGameplay(true);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SetCursorForGameplay(false);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
        Debug.Log("Salir del juego");
    }

    private void SetCursorForGameplay(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
