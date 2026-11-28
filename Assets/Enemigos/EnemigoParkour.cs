using UnityEngine;

// Virus que va y viene sobre una plataforma del parkour, entre el puntoA y el puntoB.
// El jugador lo tiene que saltar o esquivar.
public class EnemigoParkour : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 3f;
    public float velocidadGiro = 12f;
    public float pausaEnPuntas = 0.6f;   // segundos que se queda quieto en cada punta
    public float margenAtrapar = 0.3f;
    public Color color = new Color(0.1f, 0.8f, 0.9f);

    private bool yendoHaciaB = true;
    private float tiempoDePausa = 0f;

    private Collider miCollider;
    private Transform jugador;
    private CharacterController jugadorCC;

    void Start()
    {
        miCollider = GetComponent<Collider>();
        // Trigger = no empuja al jugador, solo lo detecta
        miCollider.isTrigger = true;

        ModeloEnemigo modelo = GetComponent<ModeloEnemigo>();
        if (modelo != null)
        {
            modelo.PintarCuerpo(color);
        }

        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
            jugadorCC = objetoJugador.GetComponent<CharacterController>();
        }
    }

    void Update()
    {
        if (tiempoDePausa > 0f)
        {
            // Esta quieto en una punta
            tiempoDePausa = tiempoDePausa - Time.deltaTime;
        }
        else
        {
            Vector3 destino = puntoA.position;
            if (yendoHaciaB)
            {
                destino = puntoB.position;
            }

            // Mira hacia donde va y avanza
            Vector3 direccion = destino - transform.position;
            direccion.y = 0f;
            if (direccion.magnitude > 0.01f)
            {
                Quaternion giro = Quaternion.LookRotation(direccion);
                transform.rotation = Quaternion.Slerp(transform.rotation, giro, Time.deltaTime * velocidadGiro);
            }
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

            // Llego a la punta: se da vuelta y espera un poquito
            if (Vector3.Distance(transform.position, destino) < 0.05f)
            {
                yendoHaciaB = !yendoHaciaB;
                tiempoDePausa = pausaEnPuntas;
            }
        }

        if (TocaAlJugador())
        {
            ReaparecerJugador reaparecer = jugador.GetComponent<ReaparecerJugador>();
            reaparecer.Reaparecer();
        }
    }

    bool TocaAlJugador()
    {
        if (jugador == null)
        {
            return false;
        }
        ReaparecerJugador reaparecer = jugador.GetComponent<ReaparecerJugador>();
        if (reaparecer == null || reaparecer.EstaInvulnerable())
        {
            return false;
        }
        // Agrando un poquito la caja del enemigo y me fijo si choca con la del jugador
        Bounds misBordes = miCollider.bounds;
        misBordes.Expand(margenAtrapar * 2f);
        return misBordes.Intersects(jugadorCC.bounds);
    }
}
