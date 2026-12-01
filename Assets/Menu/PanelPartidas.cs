using UnityEngine;
using UnityEngine.UI;

// Panel con las 3 partidas. Sirve para guardar (si guardar = true) o para cargar.
public class PanelPartidas : MonoBehaviour
{
    public bool guardar;
    public GameObject panelAnterior;   // el panel que vuelve a aparecer al tocar "Volver"

    private Text titulo;
    private Button boton1;
    private Button boton2;
    private Button boton3;

    // Crea el panel (apagado) adentro de "padre"
    public static PanelPartidas Crear(Transform padre, bool guardar, GameObject panelAnterior)
    {
        GameObject objeto = CrearUI.Grupo("Panel Partidas", padre);
        objeto.SetActive(false);
        PanelPartidas panel = objeto.AddComponent<PanelPartidas>();
        panel.guardar = guardar;
        panel.panelAnterior = panelAnterior;

        panel.titulo = CrearUI.Texto(objeto.transform, "", 44, CrearUI.Izquierda, new Vector2(420f, 215f));
        panel.boton1 = CrearUI.Boton(objeto.transform, "", CrearUI.Izquierda, new Vector2(420f, 130f));
        panel.boton2 = CrearUI.Boton(objeto.transform, "", CrearUI.Izquierda, new Vector2(420f, 30f));
        panel.boton3 = CrearUI.Boton(objeto.transform, "", CrearUI.Izquierda, new Vector2(420f, -70f));
        Button volver = CrearUI.Boton(objeto.transform, "VOLVER", CrearUI.Izquierda, new Vector2(420f, -200f));

        panel.boton1.onClick.AddListener(panel.Elegir1);
        panel.boton2.onClick.AddListener(panel.Elegir2);
        panel.boton3.onClick.AddListener(panel.Elegir3);
        volver.onClick.AddListener(panel.Volver);
        return panel;
    }

    // Unity la llama cada vez que el panel aparece: actualizo los textos
    void OnEnable()
    {
        if (guardar)
        {
            titulo.text = "GUARDAR PARTIDA";
        }
        else
        {
            titulo.text = "CARGAR PARTIDA";
        }
        MostrarPartida(boton1, 1);
        MostrarPartida(boton2, 2);
        MostrarPartida(boton3, 3);
    }

    void MostrarPartida(Button boton, int ranura)
    {
        DatosPartida datos = SistemaGuardado.Leer(ranura);
        if (datos == null)
        {
            CrearUI.CambiarTexto(boton, "PARTIDA " + ranura + " - vacía");
            boton.interactable = guardar;   // una partida vacia no se puede cargar
        }
        else
        {
            CrearUI.CambiarTexto(boton, "PARTIDA " + ranura + " - " + datos.fecha + " - llaves " + datos.llaves.Count);
            boton.interactable = true;
        }
    }

    void Elegir1() { Elegir(1); }
    void Elegir2() { Elegir(2); }
    void Elegir3() { Elegir(3); }

    void Elegir(int ranura)
    {
        if (guardar)
        {
            SistemaGuardado.GuardarPartida(ranura);
            OnEnable();
            titulo.text = "¡GUARDADA!";
        }
        else
        {
            SistemaGuardado.CargarPartida(ranura);
        }
    }

    // Muestra este panel y esconde el anterior
    public void Abrir()
    {
        panelAnterior.SetActive(false);
        gameObject.SetActive(true);
    }

    // Esconde este panel y vuelve al anterior
    void Volver()
    {
        gameObject.SetActive(false);
        panelAnterior.SetActive(true);
    }
}
