using UnityEngine;
using UnityEngine.SceneManagement;

// Botones del menu viejo (el que esta guardado en la escena MenuPrincipal).
// Hoy no se ve porque el menu nuevo (MenuPrincipalUI) lo reemplaza, pero lo dejamos por si acaso.
public class MenuInicial : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("MapaNuevo");
    }

    public void Salir()
    {
        Application.Quit();
    }
}
