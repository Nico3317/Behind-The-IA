using UnityEngine;

// Opciones del juego. Se guardan con PlayerPrefs, asi no se pierden al cerrar el juego.
public static class Opciones
{
    // Volumen: de 0 a 1
    public static float Volumen()
    {
        return PlayerPrefs.GetFloat("volumen", 0.8f);
    }

    // Sensibilidad de la camara: 0.5, 1, 1.5 o 2
    public static float Sensibilidad()
    {
        return PlayerPrefs.GetFloat("sensibilidad", 1f);
    }

    // Cada vez que se toca, sube un poco. Despues del maximo vuelve al minimo.
    public static void CambiarVolumen()
    {
        float volumen = Volumen() + 0.2f;
        if (volumen > 1.01f)
        {
            volumen = 0f;
        }
        PlayerPrefs.SetFloat("volumen", volumen);
        AudioListener.volume = volumen;
    }

    public static void CambiarSensibilidad()
    {
        float sensibilidad = Sensibilidad() + 0.5f;
        if (sensibilidad > 2.01f)
        {
            sensibilidad = 0.5f;
        }
        PlayerPrefs.SetFloat("sensibilidad", sensibilidad);
    }

    public static void CambiarPantallaCompleta()
    {
        Screen.fullScreen = !Screen.fullScreen;
    }
}
