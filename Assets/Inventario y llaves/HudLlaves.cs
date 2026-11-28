using UnityEngine;
using UnityEngine.UI;

// Lo que se ve arriba en el juego: las 3 llaves, a cuantos metros esta cada una,
// el objetivo y el aviso "Presiona E" cuando estas al lado de una llave.
public class HudLlaves : MonoBehaviour
{
    public DataItemInventario[] llaves;   // las 3 llaves
    public Color[] colores;               // un color por llave
    public Transform puertaFinal;         // la puerta del edificio final

    private Transform jugador;
    private RecogerRecompensa[] llavesDelMapa;

    // Partes de la pantalla
    private Image[] marcos;
    private Image[] iconos;
    private Text[] distancias;
    private Text objetivo;
    private GameObject aviso;

    void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
        }

        // Para cada llave busco su objeto en el mapa
        RecogerRecompensa[] todas = FindObjectsByType<RecogerRecompensa>(FindObjectsSortMode.None);
        llavesDelMapa = new RecogerRecompensa[llaves.Length];
        for (int i = 0; i < llaves.Length; i++)
        {
            for (int j = 0; j < todas.Length; j++)
            {
                if (todas[j].ItemData == llaves[i])
                {
                    llavesDelMapa[i] = todas[j];
                }
            }
        }

        ArmarPantalla();
    }

    void Update()
    {
        if (SistemaInventario.Instance == null || jugador == null)
        {
            return;
        }

        bool hayUnaLlaveCerca = false;

        for (int i = 0; i < llaves.Length; i++)
        {
            if (SistemaInventario.Instance.Tiene(llaves[i]))
            {
                // Ya la tiene: se ve con color
                iconos[i].color = Color.white;
                marcos[i].color = colores[i];
                distancias[i].text = "¡La tenés!";
            }
            else
            {
                // Todavia no la tiene: se ve gris y dice a cuantos metros esta
                iconos[i].color = new Color(0.35f, 0.35f, 0.35f, 0.8f);
                marcos[i].color = new Color(0f, 0f, 0f, 0.7f);
                if (llavesDelMapa[i] != null)
                {
                    float metros = Vector3.Distance(jugador.position, llavesDelMapa[i].transform.position);
                    distancias[i].text = Mathf.RoundToInt(metros) + " m";
                    if (llavesDelMapa[i].jugadorCerca)
                    {
                        hayUnaLlaveCerca = true;
                    }
                }
            }
            distancias[i].color = colores[i];
        }

        // Texto del objetivo
        int cantidad = SistemaInventario.Instance.Cantidad();
        if (cantidad < 3)
        {
            objetivo.text = "Llaves " + cantidad + " / 3  -  Seguí las columnas de color para encontrarlas";
        }
        else
        {
            objetivo.text = "¡Tenés las 3 llaves!  Andá a la puerta del edificio final";
            if (puertaFinal != null)
            {
                float metros = Vector3.Distance(jugador.position, puertaFinal.position);
                objetivo.text = objetivo.text + " (" + Mathf.RoundToInt(metros) + " m)";
            }
        }

        // El aviso de la tecla E solo se ve con el juego andando (no en pausa)
        if (hayUnaLlaveCerca && Time.timeScale > 0f)
        {
            aviso.SetActive(true);
        }
        else
        {
            aviso.SetActive(false);
        }
    }

    void ArmarPantalla()
    {
        Transform pantalla = CrearUI.Canvas("Pantalla Hud", 40, transform);

        marcos = new Image[llaves.Length];
        iconos = new Image[llaves.Length];
        distancias = new Text[llaves.Length];

        for (int i = 0; i < llaves.Length; i++)
        {
            float x = (i - 1) * 150f;   // la llave del medio queda en x = 0
            marcos[i] = CrearUI.Imagen("Marco", pantalla, CrearUI.Arriba, new Vector2(x, -75f), new Vector2(110f, 110f), Color.black);
            iconos[i] = CrearUI.Imagen("Icono", marcos[i].transform, CrearUI.Centro, Vector2.zero, new Vector2(96f, 96f), Color.white);
            iconos[i].sprite = llaves[i].icon;
            distancias[i] = CrearUI.Texto(pantalla, "", 28, CrearUI.Arriba, new Vector2(x, -152f), Color.white);
        }

        Image fondoObjetivo = CrearUI.Imagen("Fondo Objetivo", pantalla, CrearUI.Arriba, new Vector2(0f, -200f), new Vector2(1000f, 46f), new Color(0f, 0f, 0f, 0.55f));
        objetivo = CrearUI.Texto(fondoObjetivo.transform, "", 28, CrearUI.Centro, Vector2.zero, Color.white);

        Image fondoAviso = CrearUI.Imagen("Aviso", pantalla, CrearUI.Abajo, new Vector2(0f, 230f), new Vector2(760f, 80f), new Color(0f, 0f, 0f, 0.75f));
        CrearUI.Texto(fondoAviso.transform, "Presioná  [ E ]  para agarrar la llave", 40, CrearUI.Centro, Vector2.zero, new Color(1f, 0.9f, 0.3f));
        aviso = fondoAviso.gameObject;
        aviso.SetActive(false);

        CrearUI.Texto(pantalla, "E: agarrar llave    Esc: pausa", 26, CrearUI.AbajoDerecha, new Vector2(-260f, 60f), Color.white);
    }
}
