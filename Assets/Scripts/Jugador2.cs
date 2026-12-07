using UnityEngine;

// Mueve al jugador: caminar y saltar (hasta 3 saltos seguidos, cada uno mas alto).
public class Jugador2 : MonoBehaviour
{
    public float speed = 7f;
    public float jump1 = 0.8f;
    public float jump2 = 1.0f;
    public float jump3 = 1.1f;
    public float jumpChainTime = 0.15f;
    public Animator anim;

    private float gravedad = -7.8f;
    private CharacterController control;
    private Transform camara;
    private Vector3 movimiento;
    private int saltos = 0;
    private float tiempoEnElPiso = 0f;

    void Start()
    {
        control = GetComponent<CharacterController>();
        camara = Camera.main.transform;
    }

    void Update()
    {
        bool enElPiso = control.isGrounded;
        anim.SetBool("isgroun", enElPiso);

        if (enElPiso && movimiento.y < 0f)
        {
            movimiento.y = -2f;
        }

        if (enElPiso)
        {
            tiempoEnElPiso = tiempoEnElPiso + Time.deltaTime;
            if (tiempoEnElPiso > jumpChainTime)
            {
                saltos = 0;
            }
        }

        if (Input.GetButtonDown("Jump") && enElPiso)
        {
            Saltar();
        }

        movimiento.y = movimiento.y + gravedad * Time.deltaTime;

        Vector3 adelante = camara.forward;
        adelante.y = 0f;
        Vector3 derecha = camara.right;
        derecha.y = 0f;
        Vector3 direccion = adelante.normalized * Input.GetAxis("Vertical") + derecha.normalized * Input.GetAxis("Horizontal");

        movimiento.x = direccion.x;
        movimiento.z = direccion.z;

        if (direccion.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direccion), Time.deltaTime * 14f);
        }

        anim.SetBool("run", direccion.magnitude > 0.1f);
        control.Move(movimiento * speed * Time.deltaTime);
    }

    void Saltar()
    {
        anim.SetTrigger("jump");
        tiempoEnElPiso = 0f;
        saltos = saltos + 1;

        float altura = jump1;
        if (saltos == 2)
        {
            altura = jump2;
        }
        if (saltos == 3)
        {
            altura = jump3;
            saltos = 0;
        }
        movimiento.y = Mathf.Sqrt(altura * -2f * gravedad);
    }
}
