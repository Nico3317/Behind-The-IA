using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu de pausa (tecla Esc): Continuar, Guardar, Cargar, Opciones, Menu principal y Salir.
// Se crea solo en la escena del juego (lo hace ArranqueMenus).
public class MenuPausa : MonoBehaviour
{
    private bool pausado = false;

    private GameObject todoElMenu;       // se prende al pausar y se apaga al seguir
    private GameObject panelPausa;
    private PanelPartidas panelGuardar;
    private PanelPartidas panelCargar;
    private PanelOpciones panelOpciones;

    void Start()
    {
        Opciones.Aplicar();
        ArmarPantalla();
        todoElMenu.SetActive(false);

        // Si venimos de "Cargar partida", pongo al jugador y las llaves como estaban
        SistemaGuardado.PonerPartidaCargada();
    }

    void Update()
    {
        // Mientras se juega, voy sumando el tiempo jugado
        if (pausado == false)
        {
            SistemaGuardado.tiempoJugado = SistemaGuardado.tiempoJugado + Time.deltaTime;
        }

        // Con el menu de muerte o la pantalla final abiertos, Esc no hace nada
        if (MenuMuerte.activo || PantallaFinal.juegoTerminado)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausado)
            {
                Seguir();
            }
            else
            {
                Pausar();
            }
        }
    }

    void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;   // el juego se congela
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PrenderControles(false);

        todoElMenu.SetActive(true);
        panelPausa.SetActive(true);
        panelGuardar.gameObject.SetActive(false);
        panelCargar.gameObject.SetActive(false);
        panelOpciones.gameObject.SetActive(false);
    }

    void Seguir()
    {
        pausado = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PrenderControles(true);
        todoElMenu.SetActive(false);
    }

    // Prende o apaga la camara y el movimiento del jugador
    void PrenderControles(bool prender)
    {
        Camara camara = FindFirstObjectByType<Camara>();
        if (camara != null)
        {
            camara.enabled = prender;
        }
        Jugador2 jugador = FindFirstObjectByType<Jugador2>();
        if (jugador != null)
        {
            jugador.enabled = prender;
        }
    }

    void ArmarPantalla()
    {
        Transform pantalla = CrearUI.Canvas("Canvas Menu Pausa", 200, transform);

        todoElMenu = CrearUI.Grupo("Menu de pausa", pantalla);
        CrearUI.Fondo(todoElMenu.transform, new Color(0f, 0.01f, 0.05f, 0.8f));
        CrearUI.Texto(todoElMenu.transform, "PAUSA", 90, CrearUI.ArribaIzquierda, new Vector2(420f, -130f), Color.white);

        panelPausa = CrearUI.Grupo("Panel Pausa", todoElMenu.transform);
        Button seguir = CrearUI.Boton(panelPausa.transform, "CONTINUAR", CrearUI.Izquierda, new Vector2(420f, 200f));
        Button guardar = CrearUI.Boton(panelPausa.transform, "GUARDAR PARTIDA", CrearUI.Izquierda, new Vector2(420f, 100f));
        Button cargar = CrearUI.Boton(panelPausa.transform, "CARGAR PARTIDA", CrearUI.Izquierda, new Vector2(420f, 0f));
        Button opciones = CrearUI.Boton(panelPausa.transform, "OPCIONES", CrearUI.Izquierda, new Vector2(420f, -100f));
        Button menu = CrearUI.Boton(panelPausa.transform, "MENU PRINCIPAL", CrearUI.Izquierda, new Vector2(420f, -200f));
        Button salir = CrearUI.Boton(panelPausa.transform, "SALIR DEL JUEGO", CrearUI.Izquierda, new Vector2(420f, -300f));

        seguir.onClick.AddListener(Seguir);
        guardar.onClick.AddListener(AbrirGuardar);
        cargar.onClick.AddListener(AbrirCargar);
        opciones.onClick.AddListener(AbrirOpciones);
        menu.onClick.AddListener(IrAlMenu);
        salir.onClick.AddListener(Salir);

        panelGuardar = PanelPartidas.Crear(todoElMenu.transform, true, panelPausa);
        panelCargar = PanelPartidas.Crear(todoElMenu.transform, false, panelPausa);
        panelOpciones = PanelOpciones.Crear(todoElMenu.transform, panelPausa);
    }

    void AbrirGuardar()
    {
        panelPausa.SetActive(false);
        panelGuardar.gameObject.SetActive(true);
    }

    void AbrirCargar()
    {
        panelPausa.SetActive(false);
        panelCargar.gameObject.SetActive(true);
    }

    void AbrirOpciones()
    {
        panelPausa.SetActive(false);
        panelOpciones.gameObject.SetActive(true);
    }

    void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SistemaGuardado.EscenaMenu);
    }

    void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        // En el editor de Unity, Quit no hace nada: corto el Play
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void OnDestroy()
    {
        // Si se cambia de escena estando en pausa, que el juego no quede congelado
        Time.timeScale = 1f;
    }
}
