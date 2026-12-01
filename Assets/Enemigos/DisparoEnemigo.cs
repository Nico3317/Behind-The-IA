using UnityEngine;

// Bala de los drones: va derecho. Si le pega al jugador le saca vida. Si choca algo, desaparece.
public class DisparoEnemigo : MonoBehaviour
{
    private Vector3 direccion;
    private float velocidad;
    private int danio;

    // La llama el dron para disparar
    public static void Crear(Vector3 desde, Vector3 hacia, float velocidad, int danio)
    {
        GameObject bala = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(bala.GetComponent<Collider>());
        bala.transform.position = desde;
        bala.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        bala.GetComponent<Renderer>().material.color = Color.red;

        DisparoEnemigo disparo = bala.AddComponent<DisparoEnemigo>();
        disparo.direccion = (hacia - desde).normalized;
        disparo.velocidad = velocidad;
        disparo.danio = danio;
        Destroy(bala, 4f);   // a los 4 segundos desaparece igual
    }

    void Update()
    {
        float paso = velocidad * Time.deltaTime;

        // ¿Choca con algo en este paso?
        RaycastHit golpe;
        if (Physics.Raycast(transform.position, direccion, out golpe, paso, ~0, QueryTriggerInteraction.Ignore))
        {
            if (golpe.collider.CompareTag("Player"))
            {
                golpe.collider.GetComponent<VidaJugador>().RecibirDanio(danio);
            }
            Destroy(gameObject);
        }

        transform.position = transform.position + direccion * paso;
    }
}
