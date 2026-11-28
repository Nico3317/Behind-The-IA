using System.Collections.Generic;
using UnityEngine;

// Dron que recorre una ruta de puntos por las calles, uno detras de otro.
// Si ve al jugador, lo sigue y le dispara. Si lo pierde de vista un rato, sigue con su ruta.
public class EnemigoPatrulla : MonoBehaviour
{
    public List<Transform> puntosDePatrulla = new List<Transform>();
    public bool idaYVuelta = false;          // true = va y vuelve por la ruta. false = da vueltas
    public float velocidad = 4f;
    public float velocidadGiro = 8f;
    public float esperaEnPunto = 0.5f;       // segundos que se queda quieto en cada punto
    public float tiempoMaximoTrabado = 3f;   // si no avanza en este tiempo, pasa al punto siguiente
    public float radioVision = 20f;          // distancia a la que ve al jugador
    public float distanciaMaximaDeRuta = 30f;// si se aleja mas que esto de su ruta, deja de seguir al jugador
    public float tiempoParaOlvidar = 2.5f;   // segundos sin ver al jugador para volver a la ruta
    public float distanciaDeAtaque = 8f;     // no se acerca al jugador mas que esto
    public float velocidadAtaque = 5f;
    public float tiempoEntreDisparos = 1.2f;
    public float velocidadDisparo = 14f;
    public int danioDisparo = 20;
    public float margenAtrapar = 0.3f;
    public Color color = new Color(0.6f, 0.1f, 0.9f);
    public Color colorAlerta = new Color(0.9f, 0.1f, 0.2f);

    // Ruta
    private int puntoActual = 0;
    private int sentido = 1;                 // 1 = hacia adelante, -1 = hacia atras (solo en ida y vuelta)
    private float tiempoEsperando = 0f;
    private float tiempoTrabado = 0f;
    private float distanciaAnterior = 9999f;

    // Ataque
    private bool atacando = false;
    private Vector3 dondeDejoLaRuta;
    private float tiempoSinVerlo = 0f;
    private float tiempoParaDisparar = 0f;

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
        Pintar(color);

        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
            jugadorCC = objetoJugador.GetComponent<CharacterController>();
        }
    }

    void Update()
    {
        Vector3 movimiento = Vector3.zero;

        if (jugador != null)
        {
            RevisarSiVeAlJugador();
        }

        if (atacando)
        {
            movimiento = Atacar();
        }
        else
        {
            movimiento = Patrullar();
        }

        // Gravedad
        if (control.isGrounded && velocidadCaida < 0f)
        {
            velocidadCaida = -2f;
        }
        velocidadCaida = velocidadCaida - 20f * Time.deltaTime;
        movimiento.y = velocidadCaida;
        control.Move(movimiento * Time.deltaTime);

        if (TocaAlJugador())
        {
            ReaparecerJugador reaparecer = jugador.GetComponent<ReaparecerJugador>();
            reaparecer.Reaparecer();
        }
    }

    // ---------- Patrullar ----------

    Vector3 Patrullar()
    {
        if (puntosDePatrulla.Count == 0)
        {
            return Vector3.zero;
        }

        // Esperando en un punto
        if (tiempoEsperando > 0f)
        {
            tiempoEsperando = tiempoEsperando - Time.deltaTime;
            return Vector3.zero;
        }

        Vector3 haciaElPunto = puntosDePatrulla[puntoActual].position - transform.position;
        haciaElPunto.y = 0f;
        float distancia = haciaElPunto.magnitude;

        // Llego al punto
        if (distancia < 0.5f)
        {
            PasarAlPuntoSiguiente();
            tiempoEsperando = esperaEnPunto;
            return Vector3.zero;
        }

        // Si hace rato que no se acerca al punto (se trabo con algo), pasa al siguiente
        if (distancia < distanciaAnterior - 0.05f)
        {
            distanciaAnterior = distancia;
            tiempoTrabado = 0f;
        }
        else
        {
            tiempoTrabado = tiempoTrabado + Time.deltaTime;
            if (tiempoTrabado > tiempoMaximoTrabado)
            {
                PasarAlPuntoSiguiente();
            }
        }

        Mirar(haciaElPunto);
        return haciaElPunto.normalized * velocidad;
    }

    void PasarAlPuntoSiguiente()
    {
        tiempoTrabado = 0f;
        distanciaAnterior = 9999f;

        if (idaYVuelta)
        {
            // Si llego a una punta de la ruta, da la vuelta
            if (puntoActual + sentido >= puntosDePatrulla.Count || puntoActual + sentido < 0)
            {
                sentido = -sentido;
            }
            puntoActual = puntoActual + sentido;
        }
        else
        {
            // Despues del ultimo punto vuelve al primero
            puntoActual = puntoActual + 1;
            if (puntoActual >= puntosDePatrulla.Count)
            {
                puntoActual = 0;
            }
        }
    }

    // ---------- Ver y atacar al jugador ----------

    void RevisarSiVeAlJugador()
    {
        bool loVe = VeAlJugador();

        if (atacando == false)
        {
            if (loVe)
            {
                // Lo vio: empieza a atacar
                atacando = true;
                dondeDejoLaRuta = transform.position;
                tiempoSinVerlo = 0f;
                tiempoParaDisparar = tiempoEntreDisparos / 2f;
                Pintar(colorAlerta);
            }
            return;
        }

        if (loVe)
        {
            tiempoSinVerlo = 0f;
        }
        else
        {
            tiempoSinVerlo = tiempoSinVerlo + Time.deltaTime;
        }

        // Si hace rato que no lo ve, o se alejo mucho de su ruta, vuelve a patrullar
        Vector3 distanciaALaRuta = transform.position - dondeDejoLaRuta;
        distanciaALaRuta.y = 0f;
        if (tiempoSinVerlo > tiempoParaOlvidar || distanciaALaRuta.magnitude > distanciaMaximaDeRuta)
        {
            atacando = false;
            distanciaAnterior = 9999f;
            Pintar(color);
        }
    }

    bool VeAlJugador()
    {
        ReaparecerJugador reaparecer = jugador.GetComponent<ReaparecerJugador>();
        if (MenuMuerte.activo || (reaparecer != null && reaparecer.EstaInvulnerable()))
        {
            return false;
        }

        Vector3 ojo = transform.position + Vector3.up * 0.2f;
        Vector3 haciaElJugador = jugadorCC.bounds.center - ojo;
        if (haciaElJugador.magnitude > radioVision)
        {
            return false;
        }

        // Tiro una linea invisible hacia el jugador: si lo primero que toca es el jugador, lo ve
        RaycastHit golpe;
        bool toca = Physics.Raycast(ojo, haciaElJugador, out golpe, radioVision, ~0, QueryTriggerInteraction.Ignore);
        return toca && golpe.collider.CompareTag("Player");
    }

    Vector3 Atacar()
    {
        Vector3 haciaElJugador = jugadorCC.bounds.center - transform.position;
        haciaElJugador.y = 0f;
        Mirar(haciaElJugador);

        // Dispara cada tanto, solo si lo esta viendo
        tiempoParaDisparar = tiempoParaDisparar - Time.deltaTime;
        if (tiempoParaDisparar <= 0f && tiempoSinVerlo == 0f)
        {
            tiempoParaDisparar = tiempoEntreDisparos;
            Vector3 ojo = transform.position + Vector3.up * 0.2f;
            DisparoEnemigo.Crear(ojo, jugadorCC.bounds.center - ojo, velocidadDisparo, danioDisparo);
        }

        // Se acerca hasta la distancia de ataque y ahi se queda
        if (haciaElJugador.magnitude <= distanciaDeAtaque)
        {
            return Vector3.zero;
        }
        return haciaElJugador.normalized * velocidadAtaque;
    }

    // ---------- Ayudas ----------

    void Mirar(Vector3 direccion)
    {
        if (direccion.magnitude < 0.01f)
        {
            return;
        }
        Quaternion giro = Quaternion.LookRotation(direccion);
        transform.rotation = Quaternion.Slerp(transform.rotation, giro, Time.deltaTime * velocidadGiro);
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

    void Pintar(Color nuevoColor)
    {
        if (modelo != null)
        {
            modelo.PintarCuerpo(nuevoColor);
        }
    }
}
