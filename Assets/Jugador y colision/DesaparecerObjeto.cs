using UnityEngine;

// Plataforma que desaparece un ratito despues de que el jugador la pisa, y despues vuelve.
public class DesaparecerObjeto : MonoBehaviour
{
    public float delayAntesDeDesaparecer = 0.5f;  // segundos hasta que desaparece
    public float tiempoDesaparecido = 2f;         // segundos que queda desaparecida

    private Renderer dibujo;
    private Collider choque;
    private bool pisada = false;
    private float contador = 0f;

    void Awake()
    {
        dibujo = GetComponent<Renderer>();
        choque = GetComponent<Collider>();
    }

    // La llama DetectarColision cuando el jugador la pisa
    public void Desaparecer()
    {
        if (pisada == false)
        {
            pisada = true;
            contador = 0f;
        }
    }

    void Update()
    {
        if (pisada == false)
        {
            return;
        }

        contador = contador + Time.deltaTime;

        if (contador > delayAntesDeDesaparecer)
        {
            // Desaparece
            dibujo.enabled = false;
            choque.enabled = false;
        }

        if (contador > delayAntesDeDesaparecer + tiempoDesaparecido)
        {
            // Vuelve a aparecer
            dibujo.enabled = true;
            choque.enabled = true;
            pisada = false;
        }
    }
}
