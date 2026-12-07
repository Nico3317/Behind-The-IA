using UnityEngine;

// Robot que espera en su lugar. Si el jugador se acerca, lo persigue. Si se aleja mucho, vuelve.
public class EnemigoPerseguidor : MonoBehaviour
{
    public float radioDeteccion = 15f;
    public float radioPerdida = 30f;
    public float velocidadPersecucion = 5.5f;
    public float velocidadRegreso = 3f;
    public Color colorTranquilo = new Color(1f, 0.55f, 0f);
    public Color colorAlerta = Color.red;

    private Transform jugador;
    private Vector3 suLugar;
    private bool persiguiendo = false;

    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;
        suLugar = transform.position;
        GetComponent<ModeloEnemigo>().Pintar(colorTranquilo);
    }

    void Update()
    {
        float distanciaDesdeSuLugar = Vector3.Distance(suLugar, jugador.position);

        if (distanciaDesdeSuLugar < radioDeteccion && persiguiendo == false)
        {
            persiguiendo = true;
            GetComponent<ModeloEnemigo>().Pintar(colorAlerta);
        }
        if (distanciaDesdeSuLugar > radioPerdida && persiguiendo)
        {
            persiguiendo = false;
            GetComponent<ModeloEnemigo>().Pintar(colorTranquilo);
        }

        if (persiguiendo)
        {
            Caminar(jugador.position, velocidadPersecucion);
        }
        else
        {
            Caminar(suLugar, velocidadRegreso);
        }

        if (Vector3.Distance(transform.position, jugador.position) < 1.5f)
        {
            jugador.GetComponent<VidaJugador>().Morir();
        }
    }

    void Caminar(Vector3 destino, float velocidad)
    {
        Vector3 direccion = destino - transform.position;
        direccion.y = 0f;
        if (direccion.magnitude < 0.5f)
        {
            return;
        }
        transform.rotation = Quaternion.LookRotation(direccion);
        GetComponent<CharacterController>().SimpleMove(direccion.normalized * velocidad);
    }
}
