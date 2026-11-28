using UnityEngine;

// Robot que espera en su lugar. Si el jugador se acerca, lo persigue.
// Si el jugador se aleja mucho, deja de perseguirlo y vuelve a su lugar.
public class EnemigoPerseguidor : MonoBehaviour
{
    public float radioDeteccion = 15f;        // si el jugador entra en este radio, lo persigue
    public float radioPerdida = 30f;          // si el jugador sale de este radio, lo deja
    public float alturaMaximaDeteccion = 4f;  // asi no persigue al jugador si esta arriba de un edificio
    public float velocidadPersecucion = 5.5f;
    public float velocidadRegreso = 3f;
    public float velocidadGiro = 10f;
    public float margenAtrapar = 0.3f;        // distancia extra a la que atrapa al jugador
    public Color colorTranquilo = new Color(1f, 0.55f, 0f);
    public Color colorAlerta = Color.red;

    private bool persiguiendo = false;
    private Vector3 posicionInicial;
    private float velocidadCaida = 0f;

    private CharacterController control;
    private Collider miCollider;
    private ModeloEnemigo modelo;
    private Transform jugador;
    private CharacterController jugadorCC;

    void Start()
    {
        control = GetComponent<CharacterController>();
        miCollider = GetComponent<Collider>();
        modelo = GetComponent<ModeloEnemigo>();
        posicionInicial = transform.position;
        Pintar(colorTranquilo);

        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
            jugadorCC = objetoJugador.GetComponent<CharacterController>();
        }
    }

    void Update()
    {
        if (jugador == null)
        {
            return;
        }

        if (persiguiendo)
        {
            if (JugadorEstaCerca(radioPerdida) == false)
            {
                // Se alejo mucho: lo deja
                persiguiendo = false;
                Pintar(colorTranquilo);
            }
            else
            {
                Mover(jugadorCC.bounds.center - transform.position, velocidadPersecucion);
                if (TocaAlJugador())
                {
                    AtraparAlJugador();
                    persiguiendo = false;
                    Pintar(colorTranquilo);
                }
            }
        }
        else
        {
            if (JugadorEstaCerca(radioDeteccion))
            {
                // Lo vio: lo empieza a perseguir
                persiguiendo = true;
                Pintar(colorAlerta);
            }
            else
            {
                // Vuelve a su lugar (si ya llego, se queda quieto)
                Vector3 haciaSuLugar = posicionInicial - transform.position;
                haciaSuLugar.y = 0f;
                if (haciaSuLugar.magnitude > 0.5f)
                {
                    Mover(haciaSuLugar, velocidadRegreso);
                }
                else
                {
                    Mover(Vector3.zero, 0f);
                }
            }
        }
    }

    // ¿El jugador esta a menos de "radio" metros del lugar del enemigo (y mas o menos a la misma altura)?
    bool JugadorEstaCerca(float radio)
    {
        Vector3 diferencia = jugadorCC.bounds.center - posicionInicial;
        if (Mathf.Abs(diferencia.y) > alturaMaximaDeteccion + control.height)
        {
            return false;
        }
        diferencia.y = 0f;
        return diferencia.magnitude <= radio;
    }

    // Camina en esa direccion (y cae si no esta en el piso)
    void Mover(Vector3 direccion, float velocidad)
    {
        direccion.y = 0f;
        Vector3 movimiento = Vector3.zero;
        if (direccion.magnitude > 0.1f)
        {
            movimiento = direccion.normalized * velocidad;
            Quaternion giro = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, giro, Time.deltaTime * velocidadGiro);
        }

        // Gravedad
        if (control.isGrounded && velocidadCaida < 0f)
        {
            velocidadCaida = -2f;
        }
        velocidadCaida = velocidadCaida - 20f * Time.deltaTime;
        movimiento.y = velocidadCaida;

        control.Move(movimiento * Time.deltaTime);
    }

    bool TocaAlJugador()
    {
        ReaparecerJugador reaparecer = jugador.GetComponent<ReaparecerJugador>();
        if (reaparecer != null && reaparecer.EstaInvulnerable())
        {
            return false;
        }
        // Agrando un poquito la caja del enemigo y me fijo si choca con la del jugador
        Bounds misBordes = miCollider.bounds;
        misBordes.Expand(margenAtrapar * 2f);
        return misBordes.Intersects(jugadorCC.bounds);
    }

    void AtraparAlJugador()
    {
        ReaparecerJugador reaparecer = jugador.GetComponent<ReaparecerJugador>();
        if (reaparecer != null)
        {
            reaparecer.Reaparecer();
        }
    }

    void Pintar(Color color)
    {
        if (modelo != null)
        {
            modelo.PintarCuerpo(color);
        }
    }
}
