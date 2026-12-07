using UnityEngine;

// Plataforma que desaparece un rato despues de que el jugador la pisa, y despues vuelve.
public class DesaparecerObjeto : MonoBehaviour
{
    public float delayAntesDeDesaparecer = 0.5f;
    public float tiempoDesaparecido = 2f;

    private float contador = -1f;

    public void Desaparecer()
    {
        if (contador < 0f)
        {
            contador = 0f;
        }
    }

    void Update()
    {
        if (contador < 0f)
        {
            return;
        }
        contador = contador + Time.deltaTime;

        bool desaparecida = contador > delayAntesDeDesaparecer;
        GetComponent<Renderer>().enabled = !desaparecida;
        GetComponent<Collider>().enabled = !desaparecida;

        if (contador > delayAntesDeDesaparecer + tiempoDesaparecido)
        {
            GetComponent<Renderer>().enabled = true;
            GetComponent<Collider>().enabled = true;
            contador = -1f;
        }
    }
}
