using UnityEngine;

// Portal: cuando el jugador lo toca, lo lleva al punto Target.
// Si el portal sube al 2do piso y el jugador tiene las 3 llaves, gana.
public class Tp : MonoBehaviour
{
    public Transform Target;

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player") == false)
        {
            return;
        }

        CharacterController control = otro.GetComponent<CharacterController>();
        control.enabled = false;
        otro.transform.position = Target.position;
        control.enabled = true;

        bool subeDePiso = Target.position.y > transform.position.y;
        if (subeDePiso && SistemaInventario.Instance.llaves.Count >= 3)
        {
            PantallaFinal.Mostrar();
        }
    }
}
