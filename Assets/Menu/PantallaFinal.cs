using UnityEngine;
using UnityEngine.SceneManagement;

// Final del juego: dice "GANASTE", la camara da vueltas sobre el mapa y hay un boton para volver al menu.
public class PantallaFinal : MonoBehaviour
{
    public static bool juegoTerminado = false;   // mientras sea true no te pueden atrapar

    private Transform camara;
    private float angulo = 0f;

    // La llama el portal (Tp) cuando el jugador sube con las 3 llaves
    public static void Mostrar()
    {
        juegoTerminado = true;
        new GameObject("Pantalla Final").AddComponent<PantallaFinal>();
    }

    void Start()
    {
        // Apago el jugador y su camara, y muestro el mouse
        FindFirstObjectByType<Jugador2>().enabled = false;
        FindFirstObjectByType<Camara>().enabled = false;
        camara = Camera.main.transform;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Transform pantalla = CrearUI.Canvas("Pantalla final", 300, transform);
        CrearUI.Imagen(pantalla, CrearUI.Arriba, new Vector2(0f, -65f), new Vector2(4000f, 130f), Color.black);   // barra de cine
        CrearUI.Imagen(pantalla, CrearUI.Abajo, new Vector2(0f, 65f), new Vector2(4000f, 130f), Color.black);     // barra de cine
        CrearUI.Texto(pantalla, "¡GANASTE!", 130, CrearUI.Centro, new Vector2(0f, 300f));
        CrearUI.Texto(pantalla, "Recuperaste las 3 llaves y llegaste al final", 40, CrearUI.Centro, new Vector2(0f, 200f));
        CrearUI.Boton(pantalla, "VOLVER AL MENU", CrearUI.Abajo, new Vector2(0f, 220f)).onClick.AddListener(VolverAlMenu);
    }

    void Update()
    {
        // La camara da vueltas alrededor del centro del mapa, mirando hacia abajo
        angulo = angulo + 8f * Time.deltaTime;
        camara.position = Quaternion.Euler(0f, angulo, 0f) * new Vector3(0f, 70f, -110f);
        camara.LookAt(Vector3.zero);
    }

    void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    void OnDestroy()
    {
        juegoTerminado = false;
    }
}
