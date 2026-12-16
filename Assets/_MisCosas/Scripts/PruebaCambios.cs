using UnityEngine;

public class PruebaCambios : MonoBehaviour
{
    public ChangeManager gestor;

    void Start()
    {
        int cantidad = gestor.AplicarCambios();

        Debug.Log("Cambios aplicados: " + cantidad);
    }
}