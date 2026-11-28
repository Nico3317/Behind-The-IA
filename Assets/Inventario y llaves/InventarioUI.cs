using UnityEngine;
using UnityEngine.UI;

// Barra vieja de llaves: pinta de naranja el icono de cada llave que ya tiene el jugador.
public class InventarioUI : MonoBehaviour
{
    [SerializeField] private Image iconoLlave1;
    [SerializeField] private Image iconoLlave2;
    [SerializeField] private Image iconoLlave3;

    [SerializeField] private DataItemInventario dataLlave1;
    [SerializeField] private DataItemInventario dataLlave2;
    [SerializeField] private DataItemInventario dataLlave3;

    public Color colorGris = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    public Color colorNaranja = new Color(1f, 0.65f, 0f, 1f);

    void Update()
    {
        Pintar(iconoLlave1, dataLlave1);
        Pintar(iconoLlave2, dataLlave2);
        Pintar(iconoLlave3, dataLlave3);
    }

    void Pintar(Image icono, DataItemInventario llave)
    {
        if (SistemaInventario.Instance == null)
        {
            return;
        }
        if (SistemaInventario.Instance.Tiene(llave))
        {
            icono.color = colorNaranja;
        }
        else
        {
            icono.color = colorGris;
        }
    }
}
