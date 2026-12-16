
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [Header("Puertas")]
    public GameObject puertaDormitorio;
    public GameObject puertaCocina;

    [Header("Objetos por habitacion")]
    public ChangeableObject[] objetosSalon;
    public ChangeableObject[] objetosDormitorio;
    public ChangeableObject[] objetosCocina;

    public int NivelActual { get; private set; }
    public int Dificultad { get; private set; }

    public float TiempoObservacion { get; private set; }
    public float TiempoBusqueda { get; private set; }
    public int NumeroCambios { get; private set; }

    private bool nivelSuperado = false;

    public void ConfigurarNivel()
    {
        nivelSuperado = false;

        NivelActual = Mathf.Clamp(
            PlayerPrefs.GetInt("NivelActual", 1), 1, 3);

        Dificultad = Mathf.Clamp(
            PlayerPrefs.GetInt("Dificultad", 1), 0, 2);

        puertaDormitorio.SetActive(NivelActual < 2);
        puertaCocina.SetActive(NivelActual < 3);

        ConfigurarDificultad();

        Debug.Log("Nivel actual: " + NivelActual);
        Debug.Log("Numero de cambios: " + NumeroCambios);
    }

    void ConfigurarDificultad()
    {
        int[,] observacion =
        {
            { 45, 60, 90 },
            { 30, 45, 60 },
            { 20, 30, 45 }
        };

        int[,] busqueda =
        {
            { 90, 120, 150 },
            { 60, 90, 120 },
            { 40, 60, 90 }
        };

        int[,] cambios =
        {
            { 2, 4, 6 },
            { 3, 5, 7 },
            { 4, 7, 10 }
        };

        TiempoObservacion =
            observacion[Dificultad, NivelActual - 1];

        TiempoBusqueda =
            busqueda[Dificultad, NivelActual - 1];

        NumeroCambios =
            cambios[Dificultad, NivelActual - 1];
    }

    public ChangeableObject[] ObtenerObjetosDisponibles()
    {
        List<ChangeableObject> disponibles =
            new List<ChangeableObject>();

        disponibles.AddRange(objetosSalon);

        if (NivelActual >= 2)
        {
            disponibles.AddRange(objetosDormitorio);
        }

        if (NivelActual >= 3)
        {
            disponibles.AddRange(objetosCocina);
        }

        return disponibles.ToArray();
    }

    public void RegistrarResultado(bool superado)
    {
        nivelSuperado = superado;
    }

    public void SiguienteNivel()
    {
        if (!nivelSuperado || NivelActual >= 3)
            return;

        PlayerPrefs.SetInt("NivelActual", NivelActual + 1);
        PlayerPrefs.Save();

        Time.timeScale = 1;
        SceneManager.LoadScene("Casa");
    }

    public void RepetirNivel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Casa");
    }

    public void VolverMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MenuPrincipal");
    }
}
