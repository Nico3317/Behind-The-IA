using UnityEngine;

// Va en cada llave del mapa. Si el jugador esta cerca y aprieta E, la agarra.
public class RecogerRecompensa : MonoBehaviour
{
    public DataItemInventario ItemData;

    // true mientras el jugador esta tocando la zona de la llave
    public bool jugadorCerca = false;

    // Ultimo momento en que el jugador toco la zona (la llave tiene varias zonas)
    private float ultimoContacto = -10f;

    void OnTriggerStay(Collider otro)
    {
        if (otro.CompareTag("Player"))
        {
            ultimoContacto = Time.time;
        }
    }

    void Update()
    {
        // Si lo toco hace muy poquito, esta cerca
        if (Time.time - ultimoContacto < 0.15f)
        {
            jugadorCerca = true;
        }
        else
        {
            jugadorCerca = false;
        }

        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            Agarrar();
        }
    }

    void Agarrar()
    {
        if (SistemaInventario.Instance == null)
        {
            return;
        }
        SistemaInventario.Instance.Agregar(ItemData);
        Destroy(gameObject);
    }
}
