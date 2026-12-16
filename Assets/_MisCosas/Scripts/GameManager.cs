
using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public enum Fase
    {
        Observacion,
        Transicion,
        Busqueda,
        Finalizada
    }

    public Fase faseActual;

    public float tiempoObservacion = 60f;
    public float tiempoBusqueda = 120f;
    public float tiempoTransicion = 2f;

    public ChangeManager changeManager;

    public GameObject pantallaNegra;

    public Behaviour[] controlesJugador;

    public TMP_Text textoFase;
    public TMP_Text textoTiempo;
    public TMP_Text textoAciertos;
    public TMP_Text textoErrores;
    public TMP_Text textoPuntuacion;
    public TMP_Text mensaje;

    [Header("Sistema de niveles")]
    public LevelManager levelManager;
    public TMP_Text textoNivel;

    [Header("Panel de resultados")]
    public GameObject panelResultados;
    public TMP_Text tituloResultado;
    public TMP_Text textoResultado;
    public TMP_Text textoDesbloqueo;
    public GameObject botonSiguienteNivel;

    private float tiempoRestante;

    private int aciertos;
    private int errores;
    private int puntuacion;
    private int cambiosTotales;

    void Start()
    {
        IniciarPartida();
    }

    public void IniciarPartida()
    {
        StopAllCoroutines();

        changeManager.RestaurarObjetos();

        levelManager.ConfigurarNivel();
        tiempoObservacion = levelManager.TiempoObservacion;
        tiempoBusqueda = levelManager.TiempoBusqueda;
        changeManager.objetos = levelManager.ObtenerObjetosDisponibles();
        changeManager.numeroCambios = levelManager.NumeroCambios;

        panelResultados.SetActive(false);
        botonSiguienteNivel.SetActive(false);

        string[] habitaciones = { "Salón", "Salón y dormitorio", "Casa completa" };
        string[] dificultades = { "Fácil", "Normal", "Difícil" };
        textoNivel.text = "Nivel " + levelManager.NivelActual + " - " +
            habitaciones[levelManager.NivelActual - 1] + " | " +
            dificultades[levelManager.Dificultad];

        aciertos = 0;
        errores = 0;
        puntuacion = 0;
        cambiosTotales = levelManager.NumeroCambios;

        pantallaNegra.SetActive(false);

        faseActual = Fase.Observacion;

        tiempoRestante = tiempoObservacion;

        textoFase.text = "Memoriza la habitacion";
        mensaje.text = "";

        ActivarControles(true);

        ActualizarInterfaz();
    }

    void Update()
    {
        if (faseActual != Fase.Observacion &&
            faseActual != Fase.Busqueda)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0)
        {
            tiempoRestante = 0;

            if (faseActual == Fase.Observacion)
                StartCoroutine(RealizarTransicion());
            else
                TerminarPartida();
        }

        ActualizarInterfaz();
    }

    IEnumerator RealizarTransicion()
    {
        faseActual = Fase.Transicion;

        ActivarControles(false);

        pantallaNegra.SetActive(true);

        mensaje.text = "";

        yield return new WaitForSeconds(0.5f);

        cambiosTotales =
            changeManager.AplicarCambios();

        if (cambiosTotales != levelManager.NumeroCambios)
            Debug.LogWarning("Cambios válidos: " + cambiosTotales +
                " de " + levelManager.NumeroCambios + " previstos.");

        yield return new WaitForSeconds(
            Mathf.Max(0.5f, tiempoTransicion - 0.5f)
        );

        pantallaNegra.SetActive(false);

        if (cambiosTotales == 0)
        {
            TerminarPartida();

            yield break;
        }

        faseActual = Fase.Busqueda;

        tiempoRestante = tiempoBusqueda;

        textoFase.text = "Busca las diferencias";

        ActivarControles(true);

        ActualizarInterfaz();
    }

    public bool PuedeSeleccionar()
    {
        return faseActual == Fase.Busqueda;
    }

    public bool PuedeMoverse()
    {
        return faseActual == Fase.Observacion ||
               faseActual == Fase.Busqueda;
    }

    public void ComprobarObjeto(ChangeableObject objeto)
    {
        if (!PuedeSeleccionar() || objeto == null)
            return;

        if (objeto.encontrado)
        {
            mensaje.text = "Ya encontrado";
            return;
        }

        if (objeto.haCambiado)
        {
            objeto.MarcarEncontrado();

            aciertos++;

            puntuacion += 100;

            mensaje.text = "Correcto! +100 puntos";

            mensaje.color = Color.green;
        }
        else
        {
            errores++;

            puntuacion -= 50;

            mensaje.text = "Incorrecto! -50 puntos";

            mensaje.color = Color.red;
        }

        ActualizarInterfaz();

        if (aciertos >= cambiosTotales)
            TerminarPartida();
    }

    void TerminarPartida()
    {
        if (faseActual == Fase.Finalizada)
            return;

        bool victoria = cambiosTotales > 0 && aciertos >= cambiosTotales;
        faseActual = Fase.Finalizada;

        ActivarControles(false);

        textoFase.text = "Partida finalizada";

        mensaje.color = Color.white;

        mensaje.text =
            "Puntuacion final: " + puntuacion;

        ActualizarInterfaz();

        pantallaNegra.SetActive(false);
        levelManager.RegistrarResultado(victoria);
        textoResultado.text = "Aciertos: " + aciertos + "/" + cambiosTotales +
            "\nErrores: " + errores + "\nPuntos: " + puntuacion;
        botonSiguienteNivel.SetActive(victoria && levelManager.NivelActual < 3);

        if (victoria)
        {
            tituloResultado.text = levelManager.NivelActual == 3
                ? "¡JUEGO COMPLETADO!" : "¡NIVEL SUPERADO!";
            textoDesbloqueo.text = levelManager.NivelActual == 1
                ? "Nueva habitación desbloqueada: Dormitorio"
                : levelManager.NivelActual == 2
                    ? "Nueva habitación desbloqueada: Cocina"
                    : "Has superado todos los niveles";
            textoDesbloqueo.color = new Color32(131, 184, 138, 255);
        }
        else
        {
            tituloResultado.text = cambiosTotales == 0
                ? "NO HAY CAMBIOS VÁLIDOS" : "¡TIEMPO AGOTADO!";
            textoDesbloqueo.text = cambiosTotales == 0
                ? "Revisa los objetos del LevelManager" : "Vuelve a intentarlo";
            textoDesbloqueo.color = new Color32(205, 133, 128, 255);
        }

        panelResultados.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ActivarControles(bool activar)
    {
        foreach (Behaviour control in controlesJugador)
        {
            if (control != null)
            {
                control.enabled = activar;
                if (!activar)
                {
                    Rigidbody cuerpo = control.GetComponentInParent<Rigidbody>();
                    if (cuerpo != null && !cuerpo.isKinematic)
                    {
                        cuerpo.linearVelocity = Vector3.zero;
                        cuerpo.angularVelocity = Vector3.zero;
                    }
                }
            }
        }

        if (activar)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void ActualizarInterfaz()
    {
        textoTiempo.text =
            Mathf.CeilToInt(tiempoRestante) + " s";

        textoAciertos.text =
            "Aciertos: " + aciertos +
            "/" + cambiosTotales;

        textoErrores.text =
            "Errores: " + errores;

        textoPuntuacion.text =
            "Puntos: " + puntuacion;
    }
}
