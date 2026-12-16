
using UnityEngine;
using System.Collections.Generic;

public class ChangeManager : MonoBehaviour
{
    public ChangeableObject[] objetos;

    public int numeroCambios = 5;

    public int AplicarCambios()
    {
        List<ChangeableObject> disponibles =
            new List<ChangeableObject>();

        foreach (ChangeableObject objeto in objetos)
        {
            if (objeto != null &&
                objeto.isActiveAndEnabled &&
                !objeto.haCambiado &&
                !disponibles.Contains(objeto))
            {
                disponibles.Add(objeto);
            }
        }

        int aplicados = 0;

        while (aplicados < numeroCambios &&
               disponibles.Count > 0)
        {
            int indice =
                Random.Range(0, disponibles.Count);

            ChangeableObject objeto =
                disponibles[indice];

            disponibles.RemoveAt(indice);

            objeto.AplicarCambio();

            if (objeto.haCambiado)
                aplicados++;
        }

        return aplicados;
    }

    public void RestaurarObjetos()
    {
        foreach (ChangeableObject objeto in objetos)
        {
            if (objeto != null &&
                objeto.isActiveAndEnabled)
                objeto.Restaurar();
        }
    }
}
