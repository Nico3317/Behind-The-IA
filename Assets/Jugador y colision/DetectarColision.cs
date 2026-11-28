using UnityEngine;

// Va en el jugador. Cuando pisa una plataforma que desaparece, le avisa.
public class DetectarColision : MonoBehaviour
{
    void OnControllerColliderHit(ControllerColliderHit golpe)
    {
        DesaparecerObjeto plataforma = golpe.gameObject.GetComponent<DesaparecerObjeto>();
        if (plataforma != null)
        {
            plataforma.Desaparecer();
        }
    }
}
