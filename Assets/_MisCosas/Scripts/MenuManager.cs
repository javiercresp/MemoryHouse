
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelDificultad;
    public GameObject panelInstrucciones;

    [Header("Textos")]
    public TMP_Text textoDificultadActual;

    void Start()
    {
        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        panelDificultad.SetActive(false);
        panelInstrucciones.SetActive(false);

        ActualizarDificultad();
    }

    public void Jugar()
    {
        PlayerPrefs.SetInt("NivelActual", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Casa");
    }

    public void AbrirDificultad()
    {
        panelInstrucciones.SetActive(false);
        panelDificultad.SetActive(true);
    }

    public void AbrirInstrucciones()
    {
        panelDificultad.SetActive(false);
        panelInstrucciones.SetActive(true);
    }

    public void Volver()
    {
        panelDificultad.SetActive(false);
        panelInstrucciones.SetActive(false);
    }

    public void SeleccionarFacil()
    {
        CambiarDificultad(0);
    }

    public void SeleccionarNormal()
    {
        CambiarDificultad(1);
    }

    public void SeleccionarDificil()
    {
        CambiarDificultad(2);
    }

    void CambiarDificultad(int dificultad)
    {
        PlayerPrefs.SetInt("Dificultad", dificultad);
        PlayerPrefs.Save();

        ActualizarDificultad();
        Volver();
    }

    void ActualizarDificultad()
    {
        int dificultad = Mathf.Clamp(
            PlayerPrefs.GetInt("Dificultad", 1),
            0, 2
        );

        string[] nombres =
        {
            "Fácil",
            "Normal",
            "Difícil"
        };

        textoDificultadActual.text =
            "Dificultad: " + nombres[dificultad];
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego");
        Application.Quit();
    }
}
