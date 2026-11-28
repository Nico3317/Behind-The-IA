using UnityEngine;
using UnityEngine.UI;

// Vida del jugador con su barra abajo a la izquierda. Los disparos de los drones le sacan vida.
public class VidaJugador : MonoBehaviour
{
    public int vidaMaxima = 100;

    private int vida;
    private Image relleno;
    private Text texto;
    private GameObject pantalla;

    void Start()
    {
        vida = vidaMaxima;
        ArmarBarra();
        ActualizarBarra();
    }

    public void RecibirDanio(int cantidad)
    {
        ReaparecerJugador reaparecer = GetComponent<ReaparecerJugador>();
        if (MenuMuerte.activo || reaparecer.EstaInvulnerable())
        {
            return;
        }

        vida = vida - cantidad;
        if (vida <= 0)
        {
            vida = 0;
            reaparecer.Reaparecer();
            // Si no aparecio el menu de muerte, reaparece con la vida llena
            if (MenuMuerte.activo == false)
            {
                vida = vidaMaxima;
            }
        }
        ActualizarBarra();
    }

    void ActualizarBarra()
    {
        float porcentaje = (float)vida / vidaMaxima;   // de 0 a 1

        // La barra se achica segun la vida y va de verde (llena) a rojo (vacia)
        relleno.rectTransform.anchorMax = new Vector2(porcentaje, 1f);
        Color rojo = new Color(0.85f, 0.15f, 0.15f);
        Color verde = new Color(0.2f, 0.8f, 0.3f);
        relleno.color = Color.Lerp(rojo, verde, porcentaje);
        texto.text = "Vida " + vida;
    }

    void ArmarBarra()
    {
        pantalla = new GameObject("Barra de vida");
        Transform lienzo = CrearUI.Canvas("Canvas Vida", 50, pantalla.transform);

        Image fondo = CrearUI.Imagen("Fondo", lienzo, Vector2.zero, new Vector2(240f, 65f), new Vector2(400f, 50f), new Color(0f, 0f, 0f, 0.7f));

        relleno = CrearUI.Imagen("Relleno", fondo.transform, Vector2.zero, Vector2.zero, Vector2.zero, Color.green);
        relleno.rectTransform.anchorMin = Vector2.zero;
        relleno.rectTransform.anchorMax = Vector2.one;
        relleno.rectTransform.pivot = Vector2.zero;

        texto = CrearUI.Texto(fondo.transform, "", 30, CrearUI.Centro, Vector2.zero, Color.white);
    }

    void OnDestroy()
    {
        if (pantalla != null)
        {
            Destroy(pantalla);
        }
    }
}
