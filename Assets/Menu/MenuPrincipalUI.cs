using UnityEngine;
using UnityEngine.UI;

// Menu principal: Continuar, Nueva partida, Cargar partida, Opciones y Salir.
// Se crea solo al abrir la escena MenuPrincipal (lo hace ArranqueMenus).
public class MenuPrincipalUI : MonoBehaviour
{
    private GameObject panelPrincipal;
    private PanelPartidas panelCargar;
    private PanelOpciones panelOpciones;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Opciones.Aplicar();

        ApagarMenuViejo();
        ArmarPantalla();
    }

    void Update()
    {
        // Esc vuelve al panel principal
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            panelCargar.gameObject.SetActive(false);
            panelOpciones.gameObject.SetActive(false);
            panelPrincipal.SetActive(true);
        }
    }

    // La escena tiene guardado un menu viejo: lo apago para que no se vea atras
    void ApagarMenuViejo()
    {
        GameObject[] objetos = gameObject.scene.GetRootGameObjects();
        foreach (GameObject objeto in objetos)
        {
            if (objeto != gameObject && objeto.GetComponent<Canvas>() != null)
            {
                objeto.SetActive(false);
            }
        }
    }

    void ArmarPantalla()
    {
        Transform pantalla = CrearUI.Canvas("Canvas Menu Principal", 50, transform);

        // Imagen de fondo (esta en Assets/Menu/Resources/FondoMenu.png)
        GameObject objetoFondo = CrearUI.Grupo("Imagen de fondo", pantalla);
        RawImage fondo = objetoFondo.AddComponent<RawImage>();
        fondo.texture = Resources.Load<Texture2D>("FondoMenu");

        // Una franja oscura a la izquierda para que se lean los botones
        CrearUI.Imagen("Franja oscura", pantalla, CrearUI.Izquierda, new Vector2(420f, 0f), new Vector2(840f, 1080f), new Color(0f, 0f, 0.05f, 0.75f));

        CrearUI.Texto(pantalla, "BEHIND THE AI", 100, CrearUI.ArribaIzquierda, new Vector2(500f, -140f), Color.white);
        CrearUI.Texto(pantalla, "RECUPERÁ LOS RECUERDOS DE LA HUMANIDAD", 26, CrearUI.ArribaIzquierda, new Vector2(500f, -230f), CrearUI.Celeste);

        // Panel con los botones principales
        panelPrincipal = CrearUI.Grupo("Panel Principal", pantalla);
        Button continuar = CrearUI.Boton(panelPrincipal.transform, "CONTINUAR", CrearUI.Izquierda, new Vector2(420f, 130f));
        Button nueva = CrearUI.Boton(panelPrincipal.transform, "NUEVA PARTIDA", CrearUI.Izquierda, new Vector2(420f, 30f));
        Button cargar = CrearUI.Boton(panelPrincipal.transform, "CARGAR PARTIDA", CrearUI.Izquierda, new Vector2(420f, -70f));
        Button opciones = CrearUI.Boton(panelPrincipal.transform, "OPCIONES", CrearUI.Izquierda, new Vector2(420f, -170f));
        Button salir = CrearUI.Boton(panelPrincipal.transform, "SALIR", CrearUI.Izquierda, new Vector2(420f, -270f));

        continuar.onClick.AddListener(Continuar);
        nueva.onClick.AddListener(NuevaPartida);
        cargar.onClick.AddListener(AbrirCargar);
        opciones.onClick.AddListener(AbrirOpciones);
        salir.onClick.AddListener(Salir);

        // "Continuar" solo aparece si hay alguna partida guardada
        continuar.gameObject.SetActive(SistemaGuardado.HayAlgunaPartida());

        // Los otros paneles (empiezan apagados)
        panelCargar = PanelPartidas.Crear(pantalla, false, panelPrincipal);
        panelOpciones = PanelOpciones.Crear(pantalla, panelPrincipal);
    }

    void Continuar()
    {
        int ranura = SistemaGuardado.RanuraMasNueva();
        if (ranura > 0)
        {
            SistemaGuardado.CargarPartida(ranura);
        }
    }

    void NuevaPartida()
    {
        SistemaGuardado.NuevaPartida();
    }

    void AbrirCargar()
    {
        panelPrincipal.SetActive(false);
        panelCargar.gameObject.SetActive(true);
    }

    void AbrirOpciones()
    {
        panelPrincipal.SetActive(false);
        panelOpciones.gameObject.SetActive(true);
    }

    void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        // En el editor de Unity, Quit no hace nada: corto el Play
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
