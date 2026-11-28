using UnityEngine;

// Portal: cuando el jugador lo toca, lo lleva al punto Target.
// Si es el portal que sube al 2do piso y el jugador tiene las 3 llaves, gano el juego.
public class Tp : MonoBehaviour
{
    public Transform Target;
    public GameObject ThePlayer;

    void Start()
    {
        // Si nadie le asigno el jugador, lo busco por su tag
        if (ThePlayer == null)
        {
            ThePlayer = GameObject.FindGameObjectWithTag("Player");
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player") == false || ThePlayer == null)
        {
            return;
        }

        // Para mover un CharacterController hay que apagarlo, moverlo y prenderlo
        CharacterController control = ThePlayer.GetComponent<CharacterController>();
        control.enabled = false;
        ThePlayer.transform.position = Target.position;
        control.enabled = true;

        // ¿Este portal sube? (el destino esta mas alto que el portal)
        bool subeDePiso = Target.position.y > transform.position.y;
        if (subeDePiso && SistemaInventario.Instance != null && SistemaInventario.Instance.Cantidad() >= 3)
        {
            PantallaFinal.Mostrar();
        }
    }
}
