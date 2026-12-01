using UnityEngine;

// Va en cada llave. Si el jugador esta cerca y aprieta E, la agarra.
public class RecogerRecompensa : MonoBehaviour
{
    public DataItemInventario ItemData;
    public bool jugadorCerca = false;

    private float ultimaVezQueLoToco = -10f;

    // Unity la llama mientras el jugador esta tocando la zona de la llave
    void OnTriggerStay(Collider otro)
    {
        if (otro.CompareTag("Player"))
        {
            ultimaVezQueLoToco = Time.time;
        }
    }

    void Update()
    {
        // Esta cerca si lo toco hace muy poquito
        jugadorCerca = Time.time - ultimaVezQueLoToco < 0.15f;

        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            SistemaInventario.Instance.Agregar(ItemData);
            Destroy(gameObject);
        }
    }
}
