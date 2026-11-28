using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu que aparece cuando atrapan al jugador: "Volver a jugar" o "Salir".
public class MenuMuerte : MonoBehaviour
{
    // true mientras el menu esta abierto
    public static bool activo = false;

    // La llama ReaparecerJugador
    public static void Mostrar()
    {
        if (activo)
        {
            return;
        }
        activo = true;
        GameObject objeto = new GameObject("Menu Muerte");
        objeto.AddComponent<MenuMuerte>();
    }

    void Start()
    {
        // Congelo el juego, la camara y el jugador
        Time.timeScale = 0f;
        Camara camara = FindFirstObjectByType<Camara>();
        if (camara != null)
        {
            camara.enabled = false;
        }
        Jugador2 jugador = FindFirstObjectByType<Jugador2>();
        if (jugador != null)
        {
            jugador.enabled = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // La pantalla
        Transform pantalla = CrearUI.Canvas("Canvas Muerte", 100, transform);
        CrearUI.Fondo(pantalla, new Color(0.1f, 0f, 0f, 0.85f));
        CrearUI.Texto(pantalla, "¡Te atraparon!", 110, CrearUI.Centro, new Vector2(0f, 200f), Color.white);
        Button volver = CrearUI.Boton(pantalla, "VOLVER A JUGAR", CrearUI.Centro, new Vector2(0f, 0f));
        Button salir = CrearUI.Boton(pantalla, "SALIR AL MENU", CrearUI.Centro, new Vector2(0f, -120f));
        volver.onClick.AddListener(VolverAJugar);
        salir.onClick.AddListener(SalirAlMenu);
    }

    void VolverAJugar()
    {
        // Si habia una partida guardada o cargada, vuelvo a esa. Si no, empiezo de nuevo.
        if (SistemaGuardado.ranuraActual > 0)
        {
            SistemaGuardado.CargarPartida(SistemaGuardado.ranuraActual);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void SalirAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SistemaGuardado.EscenaMenu);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        activo = false;
    }
}
