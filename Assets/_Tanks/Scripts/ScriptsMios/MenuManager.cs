using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject panelControles;
    public GameObject textoFondo;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("NivelTanques");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void MostrarControles()
    {
        if (panelControles != null)
            panelControles.SetActive(true);

        if (textoFondo != null)
            textoFondo.SetActive(false);
    }

    public void VolverMenu()
    {
        if (panelControles != null)
            panelControles.SetActive(false);

        if (textoFondo != null)
            textoFondo.SetActive(true);
    }
}
