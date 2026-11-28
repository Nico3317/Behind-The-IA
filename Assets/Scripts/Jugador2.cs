using UnityEngine;

// Movimiento del jugador: caminar, triple salto y salto en paredes (objetos con el tag "pared").
public class Jugador2 : MonoBehaviour
{
    public float speed = 7f;              // velocidad al caminar

    // Altura de cada salto: el 1ro, el 2do y el 3ro (si saltas apenas tocas el piso)
    public float jump1 = 0.8f;
    public float jump2 = 1.0f;
    public float jump3 = 1.1f;
    public float jumpChainTime = 0.15f;   // tiempo para encadenar el siguiente salto

    // Salto en paredes
    public float wallJumpForce = 6f;      // empuje hacia afuera de la pared
    public float wallJumpUp = 5f;         // empuje hacia arriba
    public float wallSlideSpeed = -1.4f;  // velocidad al resbalar por la pared

    public Animator anim;

    private float gravity = -7.8f;
    private CharacterController control;
    private Transform cam;
    private Vector3 direction;            // hacia donde se mueve (y su velocidad vertical en direction.y)
    private bool grounded;                // true si esta tocando el piso
    private int jumpCount = 0;            // cuantos saltos seguidos lleva
    private float jumpResetTimer = 0f;
    private bool onWall = false;          // true si esta pegado a una pared
    private Vector3 wallNormal;           // hacia donde "mira" la pared
    private float wallTimer = 0f;
    private float lockRotationTimer = 0f; // despues de saltar de una pared, no gira por un ratito

    void Awake()
    {
        control = GetComponent<CharacterController>();
        cam = Camera.main.transform;
    }

    void Update()
    {
        grounded = control.isGrounded;
        anim.SetBool("isgroun", grounded);

        // Flechas o WASD
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // En el piso, lo mantengo pegado al suelo
        if (grounded && direction.y < 0f)
        {
            direction.y = -2f;
        }

        // Si estuvo un ratito en el piso sin saltar, se reinicia la cuenta de saltos
        if (grounded)
        {
            if (jumpResetTimer > 0f)
            {
                jumpResetTimer = jumpResetTimer - Time.deltaTime;
            }
            else
            {
                jumpCount = 0;
            }
        }

        // Saltar (barra espaciadora)
        if (Input.GetButtonDown("Jump"))
        {
            if (onWall && grounded == false)
            {
                WallJump();
            }
            else if (grounded)
            {
                NormalJump();
            }
        }

        // Pegado a la pared resbala despacio. Si no, cae con la gravedad
        if (onWall && grounded == false && direction.y < 0f)
        {
            direction.y = wallSlideSpeed;
            direction.x = direction.x * 0.4f;
            direction.z = direction.z * 0.4f;
        }
        else
        {
            direction.y = direction.y + gravity * Time.deltaTime;
        }

        // Adelante y derecha segun hacia donde mira la camara (sin contar la altura)
        Vector3 adelante = cam.forward;
        adelante.y = 0f;
        adelante.Normalize();
        Vector3 derecha = cam.right;
        derecha.y = 0f;
        derecha.Normalize();
        Vector3 move = adelante * v + derecha * h;

        if (move.magnitude > 0.1f)
        {
            direction.x = move.x;
            direction.z = move.z;
            // Gira el personaje hacia donde camina
            if (lockRotationTimer <= 0f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), Time.deltaTime * 14f);
            }
        }
        else if (grounded)
        {
            // Sin apretar nada y en el piso: se frena
            direction.x = 0f;
            direction.z = 0f;
        }

        if (lockRotationTimer > 0f)
        {
            lockRotationTimer = lockRotationTimer - Time.deltaTime;
        }

        // Si hace un ratito que no toca la pared, ya no esta en la pared
        if (wallTimer > 0f)
        {
            wallTimer = wallTimer - Time.deltaTime;
        }
        else if (onWall)
        {
            onWall = false;
            jumpCount = 0;
        }

        // Animacion de correr
        bool seMueve = direction.x != 0f || direction.z != 0f;
        anim.SetBool("run", seMueve);

        control.Move(direction * speed * Time.deltaTime);
    }

    void NormalJump()
    {
        anim.SetTrigger("jump");
        jumpResetTimer = jumpChainTime;
        jumpCount = jumpCount + 1;

        // Cada salto seguido es un poco mas alto
        if (jumpCount == 1)
        {
            direction.y = Mathf.Sqrt(jump1 * -2f * gravity);
        }
        else if (jumpCount == 2)
        {
            direction.y = Mathf.Sqrt(jump2 * -2f * gravity);
        }
        else
        {
            direction.y = Mathf.Sqrt(jump3 * -2f * gravity);
            jumpCount = 0;
        }
    }

    void WallJump()
    {
        // Sale despedido para el lado contrario a la pared y hacia arriba
        direction.x = wallNormal.x * wallJumpForce;
        direction.z = wallNormal.z * wallJumpForce;
        direction.y = wallJumpUp;

        transform.rotation = Quaternion.LookRotation(wallNormal);
        lockRotationTimer = 0.12f;

        onWall = false;
        jumpCount = 0;
        jumpResetTimer = jumpChainTime;
    }

    // Unity la llama cuando el jugador choca con algo
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (grounded == false && hit.gameObject.CompareTag("pared"))
        {
            onWall = true;
            wallNormal = hit.normal;
            wallTimer = 0.28f;
        }
    }
}
