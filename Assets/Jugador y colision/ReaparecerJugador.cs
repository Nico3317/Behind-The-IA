using UnityEngine;

// Se encarga de lo que pasa cuando un enemigo atrapa al jugador:
// muestra el menu de muerte (o lo hace reaparecer) y le da unos segundos sin que lo puedan atrapar.
public class ReaparecerJugador : MonoBehaviour
{
    public Transform puntoDeReaparicion;   // si esta vacio, reaparece donde empezo
    public float tiempoInvulnerable = 2f;  // segundos en que no lo pueden atrapar despues de reaparecer
    public bool mostrarMenuAlMorir = true; // true = sale el menu "Te atraparon"

    private Vector3 posicionInicial;
    private float tiempoQueFaltaInvulnerable = 0f;

    void Awake()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (tiempoQueFaltaInvulnerable > 0f)
        {
            tiempoQueFaltaInvulnerable = tiempoQueFaltaInvulnerable - Time.deltaTime;
        }
    }

    // Devuelve true si en este momento los enemigos no lo pueden atrapar
    public bool EstaInvulnerable()
    {
        if (PantallaFinal.juegoTerminado)
        {
            return true;
        }
        return tiempoQueFaltaInvulnerable > 0f;
    }

    // Al guardar o cargar una partida, el jugador pasa a reaparecer en ese lugar
    public void FijarPuntoDeReaparicion(Vector3 posicion)
    {
        puntoDeReaparicion = null;
        posicionInicial = posicion;
    }

    public void DarInvulnerabilidad()
    {
        tiempoQueFaltaInvulnerable = tiempoInvulnerable;
    }

    // La llaman los enemigos cuando atrapan al jugador
    public void Reaparecer()
    {
        if (EstaInvulnerable() || MenuMuerte.activo)
        {
            return;
        }

        if (mostrarMenuAlMorir)
        {
            MenuMuerte.Mostrar();
            return;
        }

        Vector3 destino = posicionInicial;
        if (puntoDeReaparicion != null)
        {
            destino = puntoDeReaparicion.position;
        }

        // Para mover un CharacterController hay que apagarlo, moverlo y prenderlo
        CharacterController control = GetComponent<CharacterController>();
        control.enabled = false;
        transform.position = destino;
        control.enabled = true;

        DarInvulnerabilidad();
    }
}
