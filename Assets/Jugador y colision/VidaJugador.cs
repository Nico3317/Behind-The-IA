using UnityEngine;
using UnityEngine.UI;

// Vida del jugador y su barra. Si la vida llega a 0, o si un enemigo lo toca, pierde.
public class VidaJugador : MonoBehaviour
{
    public int vida = 100;

    private float tiempoSinDanio = 0f;   // mientras sea mayor a 0, no le pueden hacer nada
    private Image barra;
    private Text texto;

    void Start()
    {
        Transform pantalla = CrearUI.Canvas("Barra de vida", 50, transform);
        CrearUI.Imagen(pantalla, new Vector2(0f, 0f), new Vector2(240f, 65f), new Vector2(400f, 50f), Color.black);
        barra = CrearUI.Imagen(pantalla, new Vector2(0f, 0f), new Vector2(240f, 65f), new Vector2(400f, 50f), Color.green);
        texto = CrearUI.Texto(pantalla, "", 30, new Vector2(0f, 0f), new Vector2(240f, 65f));
    }

    void Update()
    {
        tiempoSinDanio = tiempoSinDanio - Time.deltaTime;

        // La barra se achica segun la vida
        barra.rectTransform.sizeDelta = new Vector2(4f * vida, 50f);
        barra.rectTransform.anchoredPosition = new Vector2(40f + 2f * vida, 65f);
        texto.text = "Vida " + vida;
    }

    // true si en este momento no le pueden hacer daño
    public bool EstaProtegido()
    {
        return tiempoSinDanio > 0f || MenuMuerte.activo || PantallaFinal.juegoTerminado;
    }

    // Lo protege 2 segundos (por ejemplo, al cargar una partida)
    public void Proteger()
    {
        tiempoSinDanio = 2f;
    }

    // La llaman los disparos de los drones
    public void RecibirDanio(int cantidad)
    {
        if (EstaProtegido())
        {
            return;
        }
        vida = vida - cantidad;
        if (vida <= 0)
        {
            vida = 0;
            Morir();
        }
    }

    // La llaman los enemigos cuando lo tocan
    public void Morir()
    {
        if (EstaProtegido())
        {
            return;
        }
        MenuMuerte.Mostrar();
    }
}
