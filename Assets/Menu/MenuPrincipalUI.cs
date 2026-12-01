using UnityEngine;
using UnityEngine.UI;

// Menu principal: Continuar, Nueva partida, Cargar partida, Opciones y Salir.
public class MenuPrincipalUI : MonoBehaviour
{
    private GameObject panelPrincipal;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        AudioListener.volume = Opciones.Volumen();

        Transform pantalla = CrearUI.Canvas("Pantalla del menu", 50, transform);

        // Imagen de fondo (esta en Assets/Menu/Resources/FondoMenu.png)
        CrearUI.Grupo("Fondo", pantalla).AddComponent<RawImage>().texture = Resources.Load<Texture2D>("FondoMenu");
        CrearUI.Imagen(pantalla, CrearUI.Izquierda, new Vector2(420f, 0f), new Vector2(840f, 1080f), new Color(0f, 0f, 0.05f, 0.75f));
        CrearUI.Texto(pantalla, "BEHIND THE AI", 100, CrearUI.Izquierda, new Vector2(420f, 400f));

        // Botones
        panelPrincipal = CrearUI.Grupo("Panel Principal", pantalla);
        Button continuar = CrearUI.Boton(panelPrincipal.transform, "CONTINUAR", CrearUI.Izquierda, new Vector2(420f, 130f));
        Button nueva = CrearUI.Boton(panelPrincipal.transform, "NUEVA PARTIDA", CrearUI.Izquierda, new Vector2(420f, 30f));
        Button cargar = CrearUI.Boton(panelPrincipal.transform, "CARGAR PARTIDA", CrearUI.Izquierda, new Vector2(420f, -70f));
        Button opciones = CrearUI.Boton(panelPrincipal.transform, "OPCIONES", CrearUI.Izquierda, new Vector2(420f, -170f));
        Button salir = CrearUI.Boton(panelPrincipal.transform, "SALIR", CrearUI.Izquierda, new Vector2(420f, -270f));

        // Los paneles de cargar y opciones (empiezan escondidos)
        PanelPartidas panelCargar = PanelPartidas.Crear(pantalla, false, panelPrincipal);
        PanelOpciones panelOpciones = PanelOpciones.Crear(pantalla, panelPrincipal);

        // Que hace cada boton
        continuar.onClick.AddListener(Continuar);
        nueva.onClick.AddListener(SistemaGuardado.NuevaPartida);
        cargar.onClick.AddListener(panelCargar.Abrir);
        opciones.onClick.AddListener(panelOpciones.Abrir);
        salir.onClick.AddListener(Application.Quit);

        // "Continuar" solo aparece si alguna vez se guardo una partida
        continuar.gameObject.SetActive(PlayerPrefs.HasKey("ultima_partida"));
    }

    void Continuar()
    {
        SistemaGuardado.CargarPartida(PlayerPrefs.GetInt("ultima_partida"));
    }
}
