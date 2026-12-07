using UnityEngine;
using UnityEngine.UI;

// Vida del jugador y su barra. Si la vida llega a 0, o si un enemigo lo toca, pierde.
public class VidaJugador : MonoBehaviour
{
    public int vida = 100;

    private float tiempoSinDanio = 0f;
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

        barra.rectTransform.sizeDelta = new Vector2(4f * vida, 50f);
        barra.rectTransform.anchoredPosition = new Vector2(40f + 2f * vida, 65f);
        texto.text = "Vida " + vida;
    }

    public bool EstaProtegido()
    {
        return tiempoSinDanio > 0f || MenuMuerte.activo || PantallaFinal.juegoTerminado;
    }

    public void Proteger()
    {
        tiempoSinDanio = 2f;
    }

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

    public void Morir()
    {
        if (EstaProtegido())
        {
            return;
        }
        MenuMuerte.Mostrar();
    }
}
