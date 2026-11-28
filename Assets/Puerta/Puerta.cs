using UnityEngine;

// Puerta del edificio final: si el jugador llega con las 3 llaves, se abre (sube).
public class Puerta : MonoBehaviour
{
    [SerializeField] private DataItemInventario llave1Data;
    [SerializeField] private DataItemInventario llave2Data;
    [SerializeField] private DataItemInventario llave3Data;

    public float distanciaMovimiento = 3f;  // cuanto sube al abrirse
    public float velocidadApertura = 1f;

    private bool estaAbierta = false;
    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (estaAbierta)
        {
            // Sube de a poco hasta su lugar de abierta
            Vector3 posicionAbierta = posicionInicial + Vector3.up * distanciaMovimiento;
            transform.position = Vector3.Lerp(transform.position, posicionAbierta, Time.deltaTime * velocidadApertura);
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player") == false || SistemaInventario.Instance == null)
        {
            return;
        }

        bool tieneLlave1 = SistemaInventario.Instance.Tiene(llave1Data);
        bool tieneLlave2 = SistemaInventario.Instance.Tiene(llave2Data);
        bool tieneLlave3 = SistemaInventario.Instance.Tiene(llave3Data);

        if (tieneLlave1 && tieneLlave2 && tieneLlave3)
        {
            estaAbierta = true;
        }
    }
}
