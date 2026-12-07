using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu que aparece cuando el jugador pierde: "Volver a jugar" o "Salir al menu".
public class MenuMuerte : MonoBehaviour
{
    public static bool activo = false;

    public static void Mostrar()
    {
        activo = true;
        new GameObject("Menu Muerte").AddComponent<MenuMuerte>();
    }

    void Start()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Transform pantalla = CrearUI.Canvas("Pantalla de muerte", 100, transform);
        CrearUI.Fondo(pantalla, new Color(0.1f, 0f, 0f, 0.85f));
        CrearUI.Texto(pantalla, "¡Te atraparon!", 110, CrearUI.Centro, new Vector2(0f, 200f));
        CrearUI.Boton(pantalla, "VOLVER A JUGAR", CrearUI.Centro, new Vector2(0f, 0f)).onClick.AddListener(VolverAJugar);
        CrearUI.Boton(pantalla, "SALIR AL MENU", CrearUI.Centro, new Vector2(0f, -120f)).onClick.AddListener(SalirAlMenu);
    }

    void VolverAJugar()
    {
        if (SistemaGuardado.ranuraActual > 0)
        {
            SistemaGuardado.CargarPartida(SistemaGuardado.ranuraActual);
        }
        else
        {
            SistemaGuardado.NuevaPartida();
        }
    }

    void SalirAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        activo = false;
    }
}
