using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Final del juego: aparece cuando el jugador sube al 2do piso del edificio final con las 3 llaves.
// Muestra "GANASTE", la camara pasea por los enemigos y el mapa, y hay un boton para volver al menu.
public class PantallaFinal : MonoBehaviour
{
    // Mientras sea true, los enemigos no pueden atrapar al jugador y no se abre la pausa
    public static bool juegoTerminado = false;

    private Camera camara;
    private ModeloEnemigo[] enemigos;
    private Vector3 centroDelMapa;

    private int enemigoQueMira = 0;
    private float tiempoMirando = 0f;
    private float anguloDeLaVuelta = 0f;
    private float tiempoTotal = 0f;

    private CanvasGroup textos;
    private GameObject botonVolver;

    // La llama el portal (Tp.cs)
    public static void Mostrar()
    {
        if (juegoTerminado)
        {
            return;
        }
        juegoTerminado = true;
        GameObject objeto = new GameObject("Pantalla Final");
        objeto.AddComponent<PantallaFinal>();
    }

    void Start()
    {
        // Apago el movimiento del jugador y la camara que lo sigue
        Jugador2 jugador = FindFirstObjectByType<Jugador2>();
        if (jugador != null)
        {
            jugador.enabled = false;
        }
        Camara camaraDelJugador = FindFirstObjectByType<Camara>();
        if (camaraDelJugador != null)
        {
            camaraDelJugador.enabled = false;
        }
        camara = Camera.main;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Busco los enemigos y calculo el centro del mapa (el promedio de donde estan)
        enemigos = FindObjectsByType<ModeloEnemigo>(FindObjectsSortMode.None);
        centroDelMapa = Vector3.zero;
        foreach (ModeloEnemigo enemigo in enemigos)
        {
            centroDelMapa = centroDelMapa + enemigo.transform.position;
        }
        if (enemigos.Length > 0)
        {
            centroDelMapa = centroDelMapa / enemigos.Length;
        }

        ArmarPantalla();
    }

    void Update()
    {
        tiempoTotal = tiempoTotal + Time.deltaTime;

        // Los textos aparecen de a poco (en 2 segundos) y despues el boton
        textos.alpha = tiempoTotal / 2f;
        if (tiempoTotal > 2f)
        {
            botonVolver.SetActive(true);
        }

        if (camara == null)
        {
            return;
        }

        // Primero la camara mira a los primeros 5 enemigos (4 segundos cada uno)
        int cuantosMira = Mathf.Min(enemigos.Length, 5);
        if (enemigoQueMira < cuantosMira)
        {
            MirarEnemigo(enemigos[enemigoQueMira]);
            tiempoMirando = tiempoMirando + Time.deltaTime;
            if (tiempoMirando > 4f)
            {
                enemigoQueMira = enemigoQueMira + 1;
                tiempoMirando = 0f;
            }
        }
        else
        {
            // Despues da vueltas alrededor del mapa
            DarVueltaAlMapa();
        }
    }

    void MirarEnemigo(ModeloEnemigo enemigo)
    {
        Vector3 posicionEnemigo = enemigo.transform.position;
        Vector3 lugarDeLaCamara = posicionEnemigo + new Vector3(7f, 5f, -7f);
        MoverCamara(lugarDeLaCamara, posicionEnemigo);
    }

    void DarVueltaAlMapa()
    {
        anguloDeLaVuelta = anguloDeLaVuelta + 8f * Time.deltaTime;
        float radianes = anguloDeLaVuelta * Mathf.Deg2Rad;
        float x = Mathf.Cos(radianes) * 110f;
        float z = Mathf.Sin(radianes) * 110f;
        Vector3 lugarDeLaCamara = centroDelMapa + new Vector3(x, 70f, z);
        MoverCamara(lugarDeLaCamara, centroDelMapa);
    }

    // Mueve la camara de a poco hacia "destino" y la gira de a poco para mirar a "mirarA"
    void MoverCamara(Vector3 destino, Vector3 mirarA)
    {
        camara.transform.position = Vector3.Lerp(camara.transform.position, destino, Time.deltaTime * 1.5f);
        Quaternion giro = Quaternion.LookRotation(mirarA - camara.transform.position);
        camara.transform.rotation = Quaternion.Slerp(camara.transform.rotation, giro, Time.deltaTime * 2f);
    }

    void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SistemaGuardado.EscenaMenu);
    }

    void OnDestroy()
    {
        juegoTerminado = false;
    }

    void ArmarPantalla()
    {
        Transform pantalla = CrearUI.Canvas("Canvas Final", 300, transform);

        // Barras negras de cine, arriba y abajo
        CrearUI.Imagen("Barra arriba", pantalla, CrearUI.Arriba, new Vector2(0f, -65f), new Vector2(4000f, 130f), Color.black);
        CrearUI.Imagen("Barra abajo", pantalla, CrearUI.Abajo, new Vector2(0f, 65f), new Vector2(4000f, 130f), Color.black);

        // Los textos van en un grupo para poder hacerlos aparecer de a poco
        GameObject grupoTextos = CrearUI.Grupo("Textos", pantalla);
        textos = grupoTextos.AddComponent<CanvasGroup>();
        textos.alpha = 0f;
        CrearUI.Texto(grupoTextos.transform, "¡GANASTE!", 130, CrearUI.Centro, new Vector2(0f, 300f), CrearUI.Celeste);
        CrearUI.Texto(grupoTextos.transform, "Recuperaste las 3 llaves y llegaste al final", 40, CrearUI.Centro, new Vector2(0f, 200f), Color.white);

        Button boton = CrearUI.Boton(pantalla, "VOLVER AL MENU", CrearUI.Abajo, new Vector2(0f, 220f));
        boton.onClick.AddListener(VolverAlMenu);
        botonVolver = boton.gameObject;
        botonVolver.SetActive(false);
    }
}
