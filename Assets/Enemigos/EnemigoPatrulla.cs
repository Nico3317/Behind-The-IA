using System.Collections.Generic;
using UnityEngine;

// Dron que recorre unos puntos por las calles, uno detras de otro.
// Si ve al jugador, lo sigue y le dispara.
public class EnemigoPatrulla : MonoBehaviour
{
    public List<Transform> puntosDePatrulla = new List<Transform>();
    public float velocidad = 4f;
    public float radioVision = 20f;
    public float distanciaDeAtaque = 8f;
    public float tiempoEntreDisparos = 1.2f;
    public float velocidadDisparo = 14f;
    public int danioDisparo = 20;
    public Color color = new Color(0.6f, 0.1f, 0.9f);
    public Color colorAlerta = new Color(0.9f, 0.1f, 0.2f);

    private Transform jugador;
    private int puntoActual = 0;
    private float tiempoYendoAlPunto = 0f;
    private float tiempoParaDisparar = 0f;

    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (VeAlJugador())
        {
            Atacar();
        }
        else
        {
            Patrullar();
        }

        if (Vector3.Distance(transform.position, jugador.position) < 1.5f)
        {
            jugador.GetComponent<VidaJugador>().Morir();
        }
    }

    void Patrullar()
    {
        GetComponent<ModeloEnemigo>().Pintar(color);
        Transform punto = puntosDePatrulla[puntoActual];
        tiempoYendoAlPunto = tiempoYendoAlPunto + Time.deltaTime;

        Vector3 falta = punto.position - transform.position;
        falta.y = 0f;
        if (falta.magnitude < 0.5f || tiempoYendoAlPunto > 15f)
        {
            puntoActual = puntoActual + 1;
            if (puntoActual >= puntosDePatrulla.Count)
            {
                puntoActual = 0;
            }
            tiempoYendoAlPunto = 0f;
        }

        Caminar(punto.position, velocidad);
    }

    void Atacar()
    {
        GetComponent<ModeloEnemigo>().Pintar(colorAlerta);

        if (Vector3.Distance(transform.position, jugador.position) > distanciaDeAtaque)
        {
            Caminar(jugador.position, velocidad);
        }
        else
        {
            transform.LookAt(new Vector3(jugador.position.x, transform.position.y, jugador.position.z));
        }

        tiempoParaDisparar = tiempoParaDisparar - Time.deltaTime;
        if (tiempoParaDisparar <= 0f)
        {
            DisparoEnemigo.Crear(transform.position, jugador.position, velocidadDisparo, danioDisparo);
            tiempoParaDisparar = tiempoEntreDisparos;
        }
    }

    bool VeAlJugador()
    {
        if (jugador.GetComponent<VidaJugador>().EstaProtegido())
        {
            return false;
        }
        Vector3 haciaElJugador = jugador.position - transform.position;
        if (haciaElJugador.magnitude > radioVision)
        {
            return false;
        }
        RaycastHit golpe;
        Physics.Raycast(transform.position, haciaElJugador, out golpe, radioVision, ~0, QueryTriggerInteraction.Ignore);
        return golpe.collider != null && golpe.collider.CompareTag("Player");
    }

    void Caminar(Vector3 destino, float rapidez)
    {
        Vector3 direccion = destino - transform.position;
        direccion.y = 0f;
        if (direccion.magnitude < 0.1f)
        {
            return;
        }
        transform.rotation = Quaternion.LookRotation(direccion);
        GetComponent<CharacterController>().SimpleMove(direccion.normalized * rapidez);
    }
}
