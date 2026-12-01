using UnityEngine;
using UnityEngine.UI;

// Panel de opciones: cada boton cambia una opcion.
public class PanelOpciones : MonoBehaviour
{
    public GameObject panelAnterior;   // el panel que vuelve a aparecer al tocar "Volver"

    private Button botonVolumen;
    private Button botonSensibilidad;

    // Crea el panel (apagado) adentro de "padre"
    public static PanelOpciones Crear(Transform padre, GameObject panelAnterior)
    {
        GameObject objeto = CrearUI.Grupo("Panel Opciones", padre);
        objeto.SetActive(false);
        PanelOpciones panel = objeto.AddComponent<PanelOpciones>();
        panel.panelAnterior = panelAnterior;

        CrearUI.Texto(objeto.transform, "OPCIONES", 44, CrearUI.Izquierda, new Vector2(420f, 215f));
        panel.botonVolumen = CrearUI.Boton(objeto.transform, "", CrearUI.Izquierda, new Vector2(420f, 130f));
        panel.botonSensibilidad = CrearUI.Boton(objeto.transform, "", CrearUI.Izquierda, new Vector2(420f, 30f));
        Button pantalla = CrearUI.Boton(objeto.transform, "PANTALLA COMPLETA", CrearUI.Izquierda, new Vector2(420f, -70f));
        Button volver = CrearUI.Boton(objeto.transform, "VOLVER", CrearUI.Izquierda, new Vector2(420f, -200f));

        panel.botonVolumen.onClick.AddListener(panel.TocarVolumen);
        panel.botonSensibilidad.onClick.AddListener(panel.TocarSensibilidad);
        pantalla.onClick.AddListener(Opciones.CambiarPantallaCompleta);
        volver.onClick.AddListener(panel.Volver);
        return panel;
    }

    // Unity la llama cada vez que el panel aparece: actualizo los textos
    void OnEnable()
    {
        CrearUI.CambiarTexto(botonVolumen, "VOLUMEN: " + Mathf.RoundToInt(Opciones.Volumen() * 100) + "%");
        CrearUI.CambiarTexto(botonSensibilidad, "SENSIBILIDAD: x" + Opciones.Sensibilidad());
    }

    void TocarVolumen()
    {
        Opciones.CambiarVolumen();
        OnEnable();
    }

    void TocarSensibilidad()
    {
        Opciones.CambiarSensibilidad();
        OnEnable();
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
