using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Paneles de Game Over")]
    public GameObject winPanel;       // Panel que aparece al ganar
    public GameObject losePanel;      // Panel que aparece al perder

    [Header("Referencias de juego")]
    public Health playerHealth;       // Script de vida del jugador

    private bool gameEnded = false;
    public bool IsGameEnded => gameEnded;

    void Start()
    {
        // Al inicio los paneles deben estar ocultos
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        if (playerHealth == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerHealth = p.GetComponent<Health>();
        }
    }

    void Update()
    {
        if (gameEnded) return;

        // Revisar derrota
        if (playerHealth != null && playerHealth.CurrentHealth <= 0)
        {
            ShowLosePanel();
            gameEnded = true;
            return;
        }

        // Revisar victoria: no quedan enemigos
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            ShowWinPanel();
            gameEnded = true;
        }
    }

    // ------------------ PANELES ------------------
    public void ShowWinPanel()
    {
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f; // Pausa el juego
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShowLosePanel()
    {
        if (losePanel != null) losePanel.SetActive(true);
        Time.timeScale = 0f; // Pausa el juego
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ------------------ BOTONES ------------------
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MenuPrincipalTanques");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
