using System.Collections.Generic;
using UnityEngine;

// Guarda las llaves que junto el jugador.
// Hay uno solo en la escena y los demas scripts lo usan con SistemaInventario.Instance
public class SistemaInventario : MonoBehaviour
{
    public static SistemaInventario Instance;

    // Lista de las llaves que ya tiene el jugador
    public List<DataItemInventario> llaves = new List<DataItemInventario>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // Ya habia otro inventario: este sobra
            Destroy(gameObject);
        }
    }

    // Devuelve true si el jugador ya tiene esa llave
    public bool Tiene(DataItemInventario llave)
    {
        return llaves.Contains(llave);
    }

    // Agrega una llave (si ya la tenia, no hace nada)
    public void Agregar(DataItemInventario llave)
    {
        if (llave == null)
        {
            return;
        }
        if (Tiene(llave) == false)
        {
            llaves.Add(llave);
        }
    }

    // Cuantas llaves tiene el jugador
    public int Cantidad()
    {
        return llaves.Count;
    }
}
