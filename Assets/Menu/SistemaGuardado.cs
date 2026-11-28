using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lo que se guarda de una partida. Se escribe en un archivo de texto (formato JSON).
[System.Serializable]
public class DatosPartida
{
    public string escena = "MapaNuevo";
    public float posX;
    public float posY;
    public float posZ;
    public float rotacionY;
    public List<string> llaves = new List<string>();   // nombres de las llaves que tenia
    public float tiempoJugado;
    public string fecha;
    public long fechaTicks;   // la fecha como numero, para saber cual partida es la mas nueva
}

// Guardar y cargar partidas. Hay 3 lugares para guardar: partida 1, 2 y 3.
// Los archivos quedan en la carpeta de datos del juego: partida_1.json, partida_2.json y partida_3.json
public static class SistemaGuardado
{
    public const string EscenaJuego = "MapaNuevo";
    public const string EscenaMenu = "MenuPrincipal";

    // La partida que hay que poner cuando termine de cargar la escena (null = partida nueva)
    public static DatosPartida partidaParaCargar = null;

    // La ultima partida que se guardo o cargo (0 = ninguna)
    public static int ranuraActual = 0;

    // Segundos jugados en esta partida (lo va sumando el menu de pausa)
    public static float tiempoJugado = 0f;

    static string RutaDelArchivo(int ranura)
    {
        return Path.Combine(Application.persistentDataPath, "partida_" + ranura + ".json");
    }

    public static bool Existe(int ranura)
    {
        return File.Exists(RutaDelArchivo(ranura));
    }

    public static bool HayAlgunaPartida()
    {
        return Existe(1) || Existe(2) || Existe(3);
    }

    // Lee una partida del disco (devuelve null si no hay nada guardado ahi)
    public static DatosPartida Leer(int ranura)
    {
        if (Existe(ranura) == false)
        {
            return null;
        }
        string texto = File.ReadAllText(RutaDelArchivo(ranura));
        return JsonUtility.FromJson<DatosPartida>(texto);
    }

    // Devuelve el numero de la partida guardada mas nueva (0 si no hay ninguna)
    public static int RanuraMasNueva()
    {
        int mejor = 0;
        long fechaMejor = 0;
        for (int ranura = 1; ranura <= 3; ranura++)
        {
            DatosPartida datos = Leer(ranura);
            if (datos != null && datos.fechaTicks > fechaMejor)
            {
                fechaMejor = datos.fechaTicks;
                mejor = ranura;
            }
        }
        return mejor;
    }

    // ---------- Empezar, guardar y cargar ----------

    public static void NuevaPartida()
    {
        partidaParaCargar = null;
        ranuraActual = 0;
        tiempoJugado = 0f;
        Time.timeScale = 1f;
        SceneManager.LoadScene(EscenaJuego);
    }

    public static void GuardarPartida(int ranura)
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador == null)
        {
            return;
        }

        DatosPartida datos = new DatosPartida();
        datos.escena = SceneManager.GetActiveScene().name;
        datos.posX = jugador.transform.position.x;
        datos.posY = jugador.transform.position.y;
        datos.posZ = jugador.transform.position.z;
        datos.rotacionY = jugador.transform.eulerAngles.y;
        datos.tiempoJugado = tiempoJugado;
        datos.fecha = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        datos.fechaTicks = System.DateTime.Now.Ticks;

        if (SistemaInventario.Instance != null)
        {
            foreach (DataItemInventario llave in SistemaInventario.Instance.llaves)
            {
                datos.llaves.Add(llave.name);
            }
        }

        File.WriteAllText(RutaDelArchivo(ranura), JsonUtility.ToJson(datos, true));
        ranuraActual = ranura;

        // Guardar tambien sirve de punto de control: si te atrapan, volves aca
        ReaparecerJugador reaparecer = jugador.GetComponent<ReaparecerJugador>();
        if (reaparecer != null)
        {
            reaparecer.FijarPuntoDeReaparicion(jugador.transform.position);
        }
    }

    public static void CargarPartida(int ranura)
    {
        DatosPartida datos = Leer(ranura);
        if (datos == null)
        {
            return;
        }
        partidaParaCargar = datos;
        ranuraActual = ranura;
        tiempoJugado = datos.tiempoJugado;
        Time.timeScale = 1f;
        SceneManager.LoadScene(datos.escena);
    }

    // La llama el menu de pausa cuando empieza la escena: pone al jugador y las llaves como estaban
    public static void PonerPartidaCargada()
    {
        if (partidaParaCargar == null)
        {
            return;
        }
        DatosPartida datos = partidaParaCargar;
        partidaParaCargar = null;

        // El jugador vuelve a donde estaba
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            Vector3 posicion = new Vector3(datos.posX, datos.posY, datos.posZ);
            CharacterController control = jugador.GetComponent<CharacterController>();
            control.enabled = false;
            jugador.transform.position = posicion;
            jugador.transform.rotation = Quaternion.Euler(0f, datos.rotacionY, 0f);
            control.enabled = true;

            ReaparecerJugador reaparecer = jugador.GetComponent<ReaparecerJugador>();
            if (reaparecer != null)
            {
                reaparecer.FijarPuntoDeReaparicion(posicion);
                reaparecer.DarInvulnerabilidad();
            }
        }

        // Las llaves que ya tenia: van al inventario y se sacan del mapa
        RecogerRecompensa[] llavesDelMapa = Object.FindObjectsByType<RecogerRecompensa>(FindObjectsSortMode.None);
        foreach (RecogerRecompensa llave in llavesDelMapa)
        {
            if (llave.ItemData != null && datos.llaves.Contains(llave.ItemData.name))
            {
                if (SistemaInventario.Instance != null)
                {
                    SistemaInventario.Instance.Agregar(llave.ItemData);
                }
                Object.Destroy(llave.gameObject);
            }
        }
    }

    // Pasa segundos a texto, por ejemplo 125 -> "2:05"
    public static string TiempoComoTexto(float segundos)
    {
        int total = Mathf.FloorToInt(segundos);
        int minutos = total / 60;
        int resto = total % 60;
        return minutos + ":" + resto.ToString("00");
    }
}
