using UnityEngine;

// Opciones del juego (volumen, sensibilidad, calidad y pantalla completa).
// Se guardan con PlayerPrefs, asi se mantienen aunque cierres el juego.
public static class Opciones
{
    // Volumen de 0 a 1
    public static float Volumen()
    {
        return PlayerPrefs.GetFloat("opciones_volumen", 0.8f);
    }

    // Sensibilidad de la camara: 0.5, 1, 1.5 o 2 (1 es la normal)
    public static float Sensibilidad()
    {
        return PlayerPrefs.GetFloat("opciones_sensibilidad", 1f);
    }

    public static int Calidad()
    {
        int calidad = PlayerPrefs.GetInt("opciones_calidad", QualitySettings.GetQualityLevel());
        if (calidad >= QualitySettings.names.Length)
        {
            calidad = 0;
        }
        return calidad;
    }

    public static bool PantallaCompleta()
    {
        return PlayerPrefs.GetInt("opciones_pantalla_completa", 1) == 1;
    }

    // ---------- Cambiar cada opcion (cada clic pasa al valor siguiente) ----------

    public static void SubirVolumen()
    {
        float volumen = Volumen() + 0.2f;
        if (volumen > 1.01f)
        {
            volumen = 0f;   // despues del maximo vuelve a 0
        }
        PlayerPrefs.SetFloat("opciones_volumen", volumen);
        Aplicar();
    }

    public static void SubirSensibilidad()
    {
        float sensibilidad = Sensibilidad() + 0.5f;
        if (sensibilidad > 2.01f)
        {
            sensibilidad = 0.5f;
        }
        PlayerPrefs.SetFloat("opciones_sensibilidad", sensibilidad);
    }

    public static void SiguienteCalidad()
    {
        int calidad = Calidad() + 1;
        if (calidad >= QualitySettings.names.Length)
        {
            calidad = 0;
        }
        PlayerPrefs.SetInt("opciones_calidad", calidad);
        Aplicar();
    }

    public static void CambiarPantallaCompleta()
    {
        if (PantallaCompleta())
        {
            PlayerPrefs.SetInt("opciones_pantalla_completa", 0);
        }
        else
        {
            PlayerPrefs.SetInt("opciones_pantalla_completa", 1);
        }
        Aplicar();
    }

    // Pone en el juego las opciones guardadas. La sensibilidad la lee la camara sola (camara.cs)
    public static void Aplicar()
    {
        AudioListener.volume = Volumen();
        if (QualitySettings.GetQualityLevel() != Calidad())
        {
            QualitySettings.SetQualityLevel(Calidad());
        }
        Screen.fullScreen = PantallaCompleta();
    }
}
