using UnityEngine;
using UnityEngine.UI;

// Panel con las 3 partidas. Sirve para guardar (modoGuardar = true) o para cargar (modoGuardar = false).
// Lo usan el menu principal y el menu de pausa.
public class PanelPartidas : MonoBehaviour
{
    public bool modoGuardar;
    public GameObject panelAnterior;   // el panel que se muestra al tocar "Volver"

    private Text titulo;
    private Button boton1;
    private Button boton2;
    private Button boton3;

    // Crea el panel adentro de "padre" y lo deja apagado
    public static PanelPartidas Crear(Transform padre, bool modoGuardar, GameObject panelAnterior)
    {
        GameObject objeto = CrearUI.Grupo("Panel Partidas", padre);
        PanelPartidas panel = objeto.AddComponent<PanelPartidas>();
        panel.modoGuardar = modoGuardar;
        panel.panelAnterior = panelAnterior;
        panel.Armar();
        objeto.SetActive(false);
        return panel;
    }

    void Armar()
    {
        titulo = CrearUI.Texto(transform, "", 44, CrearUI.Izquierda, new Vector2(500f, 215f), CrearUI.Celeste);

        boton1 = CrearUI.Boton(transform, "", CrearUI.Izquierda, new Vector2(500f, 130f));
        boton2 = CrearUI.Boton(transform, "", CrearUI.Izquierda, new Vector2(500f, 30f));
        boton3 = CrearUI.Boton(transform, "", CrearUI.Izquierda, new Vector2(500f, -70f));
        Button volver = CrearUI.Boton(transform, "VOLVER", CrearUI.Izquierda, new Vector2(500f, -200f));

        // Los botones de partida son mas anchos para que entre la fecha
        boton1.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 80f);
        boton2.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 80f);
        boton3.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 80f);

        boton1.onClick.AddListener(ElegirPartida1);
        boton2.onClick.AddListener(ElegirPartida2);
        boton3.onClick.AddListener(ElegirPartida3);
        volver.onClick.AddListener(Volver);
    }

    // Unity llama a OnEnable cada vez que se muestra el panel
    void OnEnable()
    {
        ActualizarTextos();
    }

    void ActualizarTextos()
    {
        if (titulo == null)
        {
            return;
        }
        if (modoGuardar)
        {
            titulo.text = "GUARDAR PARTIDA";
        }
        else
        {
            titulo.text = "CARGAR PARTIDA";
        }
        ActualizarBoton(boton1, 1);
        ActualizarBoton(boton2, 2);
        ActualizarBoton(boton3, 3);
    }

    void ActualizarBoton(Button boton, int ranura)
    {
        DatosPartida datos = SistemaGuardado.Leer(ranura);
        if (datos == null)
        {
            CrearUI.CambiarTextoDelBoton(boton, "PARTIDA " + ranura + "  -  vacía");
            // Para cargar, una partida vacia no se puede tocar
            boton.interactable = modoGuardar;
        }
        else
        {
            string tiempo = SistemaGuardado.TiempoComoTexto(datos.tiempoJugado);
            CrearUI.CambiarTextoDelBoton(boton, "PARTIDA " + ranura + "  -  " + datos.fecha + "  -  llaves " + datos.llaves.Count + "/3  -  " + tiempo);
            boton.interactable = true;
        }
    }

    void ElegirPartida1()
    {
        Elegir(1);
    }

    void ElegirPartida2()
    {
        Elegir(2);
    }

    void ElegirPartida3()
    {
        Elegir(3);
    }

    void Elegir(int ranura)
    {
        if (modoGuardar)
        {
            SistemaGuardado.GuardarPartida(ranura);
            ActualizarTextos();   // para que se vea la fecha nueva
            titulo.text = "¡GUARDADA EN LA PARTIDA " + ranura + "!";
        }
        else
        {
            SistemaGuardado.CargarPartida(ranura);
        }
    }

    void Volver()
    {
        gameObject.SetActive(false);
        panelAnterior.SetActive(true);
    }
}
