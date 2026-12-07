using UnityEngine;

// Opciones del juego. Se guardan con PlayerPrefs, asi no se pierden al cerrar el juego.
public static class Opciones
{
    public static float Volumen()
    {
        return PlayerPrefs.GetFloat("volumen", 0.8f);
    }

    public static float Sensibilidad()
    {
        return PlayerPrefs.GetFloat("sensibilidad", 1f);
    }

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
