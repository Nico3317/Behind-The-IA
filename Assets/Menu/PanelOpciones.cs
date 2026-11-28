using UnityEngine;
using UnityEngine.UI;

// Panel de opciones: cada boton cambia una opcion al siguiente valor.
// Lo usan el menu principal y el menu de pausa.
public class PanelOpciones : MonoBehaviour
{
    public GameObject panelAnterior;   // el panel que se muestra al tocar "Volver"

    private Button botonVolumen;
    private Button botonSensibilidad;
    private Button botonCalidad;
    private Button botonPantalla;

    // Crea el panel adentro de "padre" y lo deja apagado
    public static PanelOpciones Crear(Transform padre, GameObject panelAnterior)
    {
        GameObject objeto = CrearUI.Grupo("Panel Opciones", padre);
        PanelOpciones panel = objeto.AddComponent<PanelOpciones>();
        panel.panelAnterior = panelAnterior;
        panel.Armar();
        objeto.SetActive(false);
        return panel;
    }

    void Armar()
    {
        CrearUI.Texto(transform, "OPCIONES", 44, CrearUI.Izquierda, new Vector2(420f, 215f), CrearUI.Celeste);

        botonVolumen = CrearUI.Boton(transform, "", CrearUI.Izquierda, new Vector2(420f, 130f));
        botonSensibilidad = CrearUI.Boton(transform, "", CrearUI.Izquierda, new Vector2(420f, 30f));
        botonCalidad = CrearUI.Boton(transform, "", CrearUI.Izquierda, new Vector2(420f, -70f));
        botonPantalla = CrearUI.Boton(transform, "", CrearUI.Izquierda, new Vector2(420f, -170f));
        Button volver = CrearUI.Boton(transform, "VOLVER", CrearUI.Izquierda, new Vector2(420f, -300f));

        botonVolumen.onClick.AddListener(TocarVolumen);
        botonSensibilidad.onClick.AddListener(TocarSensibilidad);
        botonCalidad.onClick.AddListener(TocarCalidad);
        botonPantalla.onClick.AddListener(TocarPantalla);
        volver.onClick.AddListener(Volver);
    }

    // Unity llama a OnEnable cada vez que se muestra el panel
    void OnEnable()
    {
        ActualizarTextos();
    }

    void ActualizarTextos()
    {
        if (botonVolumen == null)
        {
            return;
        }

        int volumen = Mathf.RoundToInt(Opciones.Volumen() * 100f);
        CrearUI.CambiarTextoDelBoton(botonVolumen, "VOLUMEN: " + volumen + "%");

        CrearUI.CambiarTextoDelBoton(botonSensibilidad, "SENSIBILIDAD: x" + Opciones.Sensibilidad());

        string nombreCalidad = QualitySettings.names[Opciones.Calidad()];
        CrearUI.CambiarTextoDelBoton(botonCalidad, "CALIDAD: " + nombreCalidad);

        if (Opciones.PantallaCompleta())
        {
            CrearUI.CambiarTextoDelBoton(botonPantalla, "PANTALLA COMPLETA: SÍ");
        }
        else
        {
            CrearUI.CambiarTextoDelBoton(botonPantalla, "PANTALLA COMPLETA: NO");
        }
    }

    void TocarVolumen()
    {
        Opciones.SubirVolumen();
        ActualizarTextos();
    }

    void TocarSensibilidad()
    {
        Opciones.SubirSensibilidad();
        ActualizarTextos();
    }

    void TocarCalidad()
    {
        Opciones.SiguienteCalidad();
        ActualizarTextos();
    }

    void TocarPantalla()
    {
        Opciones.CambiarPantallaCompleta();
        ActualizarTextos();
    }

    void Volver()
    {
        gameObject.SetActive(false);
        panelAnterior.SetActive(true);
    }
}
