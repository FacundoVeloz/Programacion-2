using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Paneles de Game Over")]
    public GameObject winPanel;      
    public GameObject losePanel;      

    [Header("Referencias de juego")]
    public Health playerHealth;       

    private bool gameEnded = false;
    public bool IsGameEnded => gameEnded;

    void Start()
    {
       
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

      
        if (playerHealth != null && playerHealth.CurrentHealth <= 0)
        {
            ShowLosePanel();
            gameEnded = true;
            return;
        }

       
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            ShowWinPanel();
            gameEnded = true;
        }
    }

    
    public void ShowWinPanel()
    {
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShowLosePanel()
    {
        if (losePanel != null) losePanel.SetActive(true);
        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    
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
