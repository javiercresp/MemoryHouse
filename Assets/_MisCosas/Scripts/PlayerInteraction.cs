
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Camera camaraJugador;

    public float distanciaMaxima = 4f;

    public LayerMask capas = ~0;

    public GameManager gameManager;

    void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            SeleccionarObjeto();
        }
    }

    void SeleccionarObjeto()
    {
        if (gameManager != null &&
            !gameManager.PuedeSeleccionar())
            return;

        Camera camara = camaraJugador;

        if (camara == null ||
            !camara.isActiveAndEnabled)
            camara = Camera.main;

        if (camara == null)
            return;

        Ray rayo = camara.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0)
        );

        RaycastHit impacto;

        if (Physics.Raycast(
            rayo,
            out impacto,
            distanciaMaxima,
            capas,
            QueryTriggerInteraction.Collide))
        {
            ChangeableObject objeto =
                impacto.collider
                .GetComponentInParent<ChangeableObject>();

            if (objeto != null)
            {
                Debug.Log(
                    "Objeto seleccionado: " + objeto.name
                );

                if (gameManager != null)
                    gameManager.ComprobarObjeto(objeto);
            }
        }
    }
}
