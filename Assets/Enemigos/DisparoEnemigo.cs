using UnityEngine;

// Bala que tiran los drones: va derecho, si le pega al jugador le saca vida, y si choca algo desaparece.
public class DisparoEnemigo : MonoBehaviour
{
    private Vector3 direccion;
    private float velocidad;
    private int danio;

    // La llama el dron (EnemigoPatrulla) para crear una bala
    public static void Crear(Vector3 origen, Vector3 direccion, float velocidad, int danio)
    {
        GameObject bala = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bala.name = "Disparo";
        Destroy(bala.GetComponent<Collider>());   // la bala se fija sola si choca (abajo)
        bala.transform.position = origen;
        bala.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        bala.GetComponent<Renderer>().material.color = new Color(1f, 0.1f, 0.3f);

        DisparoEnemigo disparo = bala.AddComponent<DisparoEnemigo>();
        disparo.direccion = direccion.normalized;
        disparo.velocidad = velocidad;
        disparo.danio = danio;

        Destroy(bala, 4f);   // si no choca con nada, a los 4 segundos desaparece igual
    }

    void Update()
    {
        float paso = velocidad * Time.deltaTime;   // cuanto avanza en este frame

        // Me fijo si en este paso choca con algo
        RaycastHit golpe;
        bool choca = Physics.Raycast(transform.position, direccion, out golpe, paso, ~0, QueryTriggerInteraction.Ignore);
        if (choca)
        {
            if (golpe.collider.CompareTag("Player"))
            {
                VidaJugador vida = golpe.collider.GetComponent<VidaJugador>();
                if (vida != null)
                {
                    vida.RecibirDanio(danio);
                }
            }
            Destroy(gameObject);
            return;
        }

        transform.position = transform.position + direccion * paso;
    }
}
