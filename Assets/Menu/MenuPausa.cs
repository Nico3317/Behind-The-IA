using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu de pausa (tecla Esc): Continuar, Guardar, Cargar, Opciones, Menu principal y Salir.
public class MenuPausa : MonoBehaviour
{
    private GameObject menu;
    private GameObject panelPausa;
    private PanelPartidas panelGuardar;
    private PanelPartidas panelCargar;
    private PanelOpciones panelOpciones;

    void Start()
    {
        AudioListener.volume = Opciones.Volumen();

        Transform pantalla = CrearUI.Canvas("Pantalla de pausa", 200, transform);
        menu = CrearUI.Grupo("Menu", pantalla);
        CrearUI.Fondo(menu.transform, new Color(0f, 0.01f, 0.05f, 0.8f));
        CrearUI.Texto(menu.transform, "PAUSA", 90, CrearUI.Izquierda, new Vector2(420f, 400f));

        panelPausa = CrearUI.Grupo("Panel Pausa", menu.transform);
        Button seguir = CrearUI.Boton(panelPausa.transform, "CONTINUAR", CrearUI.Izquierda, new Vector2(420f, 200f));
        Button guardar = CrearUI.Boton(panelPausa.transform, "GUARDAR PARTIDA", CrearUI.Izquierda, new Vector2(420f, 100f));
        Button cargar = CrearUI.Boton(panelPausa.transform, "CARGAR PARTIDA", CrearUI.Izquierda, new Vector2(420f, 0f));
        Button opciones = CrearUI.Boton(panelPausa.transform, "OPCIONES", CrearUI.Izquierda, new Vector2(420f, -100f));
        Button irAlMenu = CrearUI.Boton(panelPausa.transform, "MENU PRINCIPAL", CrearUI.Izquierda, new Vector2(420f, -200f));
        Button salir = CrearUI.Boton(panelPausa.transform, "SALIR DEL JUEGO", CrearUI.Izquierda, new Vector2(420f, -300f));

        panelGuardar = PanelPartidas.Crear(menu.transform, true, panelPausa);
        panelCargar = PanelPartidas.Crear(menu.transform, false, panelPausa);
        panelOpciones = PanelOpciones.Crear(menu.transform, panelPausa);

        seguir.onClick.AddListener(Seguir);
        guardar.onClick.AddListener(panelGuardar.Abrir);
        cargar.onClick.AddListener(panelCargar.Abrir);
        opciones.onClick.AddListener(panelOpciones.Abrir);
        irAlMenu.onClick.AddListener(IrAlMenu);
        salir.onClick.AddListener(Application.Quit);

        menu.SetActive(false);

        SistemaGuardado.PonerPartidaCargada();
    }

    void Update()
    {
        if (MenuMuerte.activo || PantallaFinal.juegoTerminado)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menu.activeSelf)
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
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        FindFirstObjectByType<Camara>().enabled = false;
        menu.SetActive(true);
        panelPausa.SetActive(true);
        panelGuardar.gameObject.SetActive(false);
        panelCargar.gameObject.SetActive(false);
        panelOpciones.gameObject.SetActive(false);
    }

    void Seguir()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        FindFirstObjectByType<Camara>().enabled = true;
        menu.SetActive(false);
    }

    void IrAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
