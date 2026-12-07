using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lo que se guarda de una partida
[System.Serializable]
public class DatosPartida
{
    public Vector3 posicion;
    public List<string> llaves = new List<string>();
    public string fecha;
}

public static class SistemaGuardado
{
    public static DatosPartida partidaParaCargar = null;
    public static int ranuraActual = 0;

    static string Archivo(int ranura)
    {
        return Application.persistentDataPath + "/partida_" + ranura + ".json";
    }

    public static DatosPartida Leer(int ranura)
    {
        if (File.Exists(Archivo(ranura)) == false)
        {
            return null;
        }
        return JsonUtility.FromJson<DatosPartida>(File.ReadAllText(Archivo(ranura)));
    }

    public static void NuevaPartida()
    {
        partidaParaCargar = null;
        ranuraActual = 0;
        SceneManager.LoadScene("MapaNuevo");
    }

    public static void GuardarPartida(int ranura)
    {
        DatosPartida datos = new DatosPartida();
        datos.posicion = GameObject.FindGameObjectWithTag("Player").transform.position;
        datos.fecha = System.DateTime.Now.ToString("dd/MM HH:mm");
        foreach (DataItemInventario llave in SistemaInventario.Instance.llaves)
        {
            datos.llaves.Add(llave.name);
        }
        File.WriteAllText(Archivo(ranura), JsonUtility.ToJson(datos));

        ranuraActual = ranura;
        PlayerPrefs.SetInt("ultima_partida", ranura);
    }

    public static void CargarPartida(int ranura)
    {
        partidaParaCargar = Leer(ranura);
        ranuraActual = ranura;
        PlayerPrefs.SetInt("ultima_partida", ranura);
        SceneManager.LoadScene("MapaNuevo");
    }

    public static void PonerPartidaCargada()
    {
        if (partidaParaCargar == null)
        {
            return;
        }

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        jugador.GetComponent<CharacterController>().enabled = false;
        jugador.transform.position = partidaParaCargar.posicion;
        jugador.GetComponent<CharacterController>().enabled = true;
        jugador.GetComponent<VidaJugador>().Proteger();

        foreach (RecogerRecompensa llave in Object.FindObjectsByType<RecogerRecompensa>(FindObjectsSortMode.None))
        {
            if (partidaParaCargar.llaves.Contains(llave.ItemData.name))
            {
                SistemaInventario.Instance.Agregar(llave.ItemData);
                Object.Destroy(llave.gameObject);
            }
        }
        partidaParaCargar = null;
    }
}
