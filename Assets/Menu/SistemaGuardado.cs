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

// Guardar y cargar partidas. Hay 3 lugares: partida 1, 2 y 3.
// Cada partida es un archivo de texto: partida_1.json, partida_2.json y partida_3.json
public static class SistemaGuardado
{
    public static DatosPartida partidaParaCargar = null;   // la que hay que poner al abrir el mapa
    public static int ranuraActual = 0;                    // la ultima partida usada (0 = ninguna)

    static string Archivo(int ranura)
    {
        return Application.persistentDataPath + "/partida_" + ranura + ".json";
    }

    // Lee una partida (si no hay nada guardado, devuelve null)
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
        PlayerPrefs.SetInt("ultima_partida", ranura);   // para el boton "Continuar"
    }

    public static void CargarPartida(int ranura)
    {
        partidaParaCargar = Leer(ranura);
        ranuraActual = ranura;
        PlayerPrefs.SetInt("ultima_partida", ranura);
        SceneManager.LoadScene("MapaNuevo");
    }

    // La llama el menu de pausa al empezar: pone al jugador y las llaves como estaban
    public static void PonerPartidaCargada()
    {
        if (partidaParaCargar == null)
        {
            return;
        }

        // El jugador vuelve a donde estaba (para mover un CharacterController hay que apagarlo un momento)
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        jugador.GetComponent<CharacterController>().enabled = false;
        jugador.transform.position = partidaParaCargar.posicion;
        jugador.GetComponent<CharacterController>().enabled = true;
        jugador.GetComponent<VidaJugador>().Proteger();

        // Las llaves que ya tenia: van al inventario y se sacan del mapa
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
