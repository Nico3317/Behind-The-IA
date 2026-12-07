using UnityEngine;

// Virus que va y viene entre el puntoA y el puntoB arriba de una plataforma del parkour.
public class EnemigoParkour : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 3f;
    public Color color = new Color(0.1f, 0.8f, 0.9f);

    private Transform jugador;
    private Transform destino;

    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;
        destino = puntoB;
        GetComponent<ModeloEnemigo>().Pintar(color);
        GetComponent<Collider>().isTrigger = true;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, destino.position, velocidad * Time.deltaTime);

        if (transform.position == destino.position)
        {
            if (destino == puntoA)
            {
                destino = puntoB;
            }
            else
            {
                destino = puntoA;
            }
        }

        if (Vector3.Distance(transform.position, jugador.position) < 1.3f)
        {
            jugador.GetComponent<VidaJugador>().Morir();
        }
    }
}
