using UnityEngine;
using UnityEngine.UI;

// Lo que se ve arriba mientras jugas: las 3 llaves, a cuantos metros esta cada una,
// y el aviso "Presiona E" cuando estas al lado de una llave.
public class HudLlaves : MonoBehaviour
{
    public DataItemInventario[] llaves;   // las 3 llaves
    public Color[] colores;               // un color para cada llave

    private Transform jugador;
    private RecogerRecompensa[] llavesDelMapa = new RecogerRecompensa[3];
    private Image[] iconos = new Image[3];
    private Text[] metros = new Text[3];
    private Text objetivo;
    private GameObject aviso;

    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        // Busco cada llave en el mapa
        foreach (RecogerRecompensa llave in FindObjectsByType<RecogerRecompensa>(FindObjectsSortMode.None))
        {
            for (int i = 0; i < 3; i++)
            {
                if (llave.ItemData == llaves[i])
                {
                    llavesDelMapa[i] = llave;
                }
            }
        }

        // Armo la pantalla: 3 iconos con su texto abajo
        Transform pantalla = CrearUI.Canvas("Pantalla de llaves", 40, transform);
        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 150f;   // la del medio queda en el centro
            iconos[i] = CrearUI.Imagen(pantalla, CrearUI.Arriba, new Vector2(x, -75f), new Vector2(100f, 100f), Color.white);
            iconos[i].sprite = llaves[i].icon;
            metros[i] = CrearUI.Texto(pantalla, "", 28, CrearUI.Arriba, new Vector2(x, -150f));
            metros[i].color = colores[i];
        }
        objetivo = CrearUI.Texto(pantalla, "", 28, CrearUI.Arriba, new Vector2(0f, -200f));
        aviso = CrearUI.Texto(pantalla, "Presioná  [ E ]  para agarrar la llave", 40, CrearUI.Abajo, new Vector2(0f, 230f)).gameObject;
    }

    void Update()
    {
        bool hayUnaLlaveCerca = false;

        for (int i = 0; i < 3; i++)
        {
            if (SistemaInventario.Instance.Tiene(llaves[i]))
            {
                // Ya la tiene: el icono se ve con color
                iconos[i].color = Color.white;
                metros[i].text = "¡La tenés!";
            }
            else
            {
                // Todavia no: el icono se ve gris y dice a cuantos metros esta
                iconos[i].color = Color.gray;
                float distancia = Vector3.Distance(jugador.position, llavesDelMapa[i].transform.position);
                metros[i].text = Mathf.RoundToInt(distancia) + " m";
                if (llavesDelMapa[i].jugadorCerca)
                {
                    hayUnaLlaveCerca = true;
                }
            }
        }

        if (SistemaInventario.Instance.llaves.Count < 3)
        {
            objetivo.text = "Llaves " + SistemaInventario.Instance.llaves.Count + " / 3  -  Seguí las columnas de color";
        }
        else
        {
            objetivo.text = "¡Tenés las 3 llaves!  Andá a la puerta del edificio grande";
        }

        aviso.SetActive(hayUnaLlaveCerca);
    }
}
