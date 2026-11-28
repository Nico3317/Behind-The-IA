using UnityEngine;
using UnityEngine.SceneManagement;

// Arma solo lo necesario cada vez que se abre una escena, sin tener que tocar las escenas:
// - En MenuPrincipal: crea el menu principal.
// - En la escena del juego: crea el menu de pausa y le agrega al jugador la vida y la reaparicion.
public static class ArranqueMenus
{
    // Unity llama a esta funcion sola cuando arranca el juego (por el [RuntimeInitializeOnLoadMethod])
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AlArrancarElJuego()
    {
        PrepararEscena(SceneManager.GetActiveScene());

        // Y de ahora en adelante, cada vez que se cargue otra escena
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        PrepararEscena(escena);
    }

    static void PrepararEscena(Scene escena)
    {
        // Escena del menu
        if (escena.name == SistemaGuardado.EscenaMenu)
        {
            if (Object.FindFirstObjectByType<MenuPrincipalUI>() == null)
            {
                GameObject menu = new GameObject("Menu Principal");
                menu.AddComponent<MenuPrincipalUI>();
            }
            return;
        }

        // Escena del juego (es la que tiene al jugador)
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador == null)
        {
            return;
        }

        if (jugador.GetComponent<ReaparecerJugador>() == null)
        {
            jugador.AddComponent<ReaparecerJugador>();
        }
        if (jugador.GetComponent<VidaJugador>() == null)
        {
            jugador.AddComponent<VidaJugador>();
        }

        if (Object.FindFirstObjectByType<MenuPausa>() == null)
        {
            GameObject pausa = new GameObject("Menu Pausa");
            pausa.AddComponent<MenuPausa>();
        }
    }
}
