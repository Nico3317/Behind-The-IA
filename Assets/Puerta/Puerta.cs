using UnityEngine;

// Puerta del edificio final: si el jugador llega con las 3 llaves, se abre (sube).
public class Puerta : MonoBehaviour
{
    public float distanciaMovimiento = 3f;   // cuanto sube al abrirse
    public float velocidadApertura = 1f;

    private bool abierta = false;
    private Vector3 lugarAbierta;

    void Start()
    {
        lugarAbierta = transform.position + Vector3.up * distanciaMovimiento;
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player") && SistemaInventario.Instance.llaves.Count >= 3)
        {
            abierta = true;
        }
    }

    void Update()
    {
        // Sube de a poco hasta quedar abierta
        if (abierta)
        {
            transform.position = Vector3.Lerp(transform.position, lugarAbierta, Time.deltaTime * velocidadApertura);
        }
    }
}
