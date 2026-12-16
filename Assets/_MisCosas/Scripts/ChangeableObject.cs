
using UnityEngine;

public class ChangeableObject : MonoBehaviour
{
    public enum TipoCambio
    {
        Posicion,
        Rotacion,
        Escala,
        Material,
        Visibilidad,
        Iluminacion
    }

    public TipoCambio tipoCambio;

    public Vector3 desplazamiento = new Vector3(0.3f, 0, 0);
    public Vector3 giro = new Vector3(0, 15, 0);
    public float factorEscala = 1.2f;

    public Renderer rendererObjetivo;
    public Material materialAlternativo;

    public GameObject parteVisible;

    public Light luzObjetivo;
    public float intensidadAlternativa = 0f;

    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;
    private Vector3 escalaOriginal;

    private Material materialOriginal;
    private bool visibilidadOriginal;
    private float intensidadOriginal;

    public bool haCambiado { get; private set; }
    public bool encontrado { get; private set; }

    void Awake()
    {
        posicionOriginal = transform.localPosition;
        rotacionOriginal = transform.localRotation;
        escalaOriginal = transform.localScale;

        if (rendererObjetivo == null)
            rendererObjetivo =
                GetComponentInChildren<Renderer>();

        if (rendererObjetivo != null)
            materialOriginal =
                rendererObjetivo.sharedMaterial;

        if (parteVisible != null)
            visibilidadOriginal =
                parteVisible.activeSelf;

        if (luzObjetivo != null)
            intensidadOriginal =
                luzObjetivo.intensity;
    }

    public virtual void AplicarCambio()
    {
        if (haCambiado)
            return;

        switch (tipoCambio)
        {
            case TipoCambio.Posicion:

                if (desplazamiento == Vector3.zero)
                    return;

                transform.localPosition =
                    posicionOriginal + desplazamiento;
                break;

            case TipoCambio.Rotacion:

                if (giro == Vector3.zero)
                    return;

                transform.localRotation =
                    rotacionOriginal *
                    Quaternion.Euler(giro);
                break;

            case TipoCambio.Escala:

                if (factorEscala <= 0 ||
                    Mathf.Approximately(factorEscala, 1f))
                    return;

                transform.localScale =
                    escalaOriginal * factorEscala;
                break;

            case TipoCambio.Material:

                if (rendererObjetivo == null ||
                    materialAlternativo == null ||
                    materialAlternativo == materialOriginal)
                    return;

                rendererObjetivo.sharedMaterial =
                    materialAlternativo;
                break;

            case TipoCambio.Visibilidad:

                if (parteVisible == null ||
                    parteVisible == gameObject ||
                    !parteVisible.transform.IsChildOf(transform))
                    return;

                parteVisible.SetActive(!visibilidadOriginal);
                break;

            case TipoCambio.Iluminacion:

                if (luzObjetivo == null ||
                    Mathf.Approximately(
                        intensidadOriginal,
                        intensidadAlternativa))
                    return;

                luzObjetivo.intensity =
                    intensidadAlternativa;
                break;
        }

        RegistrarCambio();
    }

    protected void RegistrarCambio()
    {
        haCambiado = true;
        encontrado = false;
    }

    public void MarcarEncontrado()
    {
        encontrado = true;
    }

    public virtual void Restaurar()
    {
        transform.localPosition = posicionOriginal;
        transform.localRotation = rotacionOriginal;
        transform.localScale = escalaOriginal;

        if (rendererObjetivo != null)
            rendererObjetivo.sharedMaterial =
                materialOriginal;

        if (parteVisible != null &&
            parteVisible != gameObject &&
            parteVisible.transform.IsChildOf(transform))
            parteVisible.SetActive(visibilidadOriginal);

        if (luzObjetivo != null)
            luzObjetivo.intensity =
                intensidadOriginal;

        haCambiado = false;
        encontrado = false;
    }
}
