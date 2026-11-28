using UnityEngine;

// Datos de un objeto del inventario (cada llave tiene uno de estos guardado como archivo).
// Se crea desde el menu Assets > Create > Data Item Inventario.
[CreateAssetMenu(menuName = "Data Item Inventario")]
public class DataItemInventario : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    public GameObject prefab;
}
