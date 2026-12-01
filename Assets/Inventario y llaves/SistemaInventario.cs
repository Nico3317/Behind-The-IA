using System.Collections.Generic;
using UnityEngine;

// Guarda las llaves que junto el jugador. Se usa asi: SistemaInventario.Instance
public class SistemaInventario : MonoBehaviour
{
    public static SistemaInventario Instance;
    public List<DataItemInventario> llaves = new List<DataItemInventario>();

    void Awake()
    {
        Instance = this;
    }

    public bool Tiene(DataItemInventario llave)
    {
        return llaves.Contains(llave);
    }

    public void Agregar(DataItemInventario llave)
    {
        if (Tiene(llave) == false)
        {
            llaves.Add(llave);
        }
    }
}
