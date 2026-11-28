using UnityEngine;

// Camara en tercera persona: gira alrededor del jugador con el mouse (o el stick derecho)
// y se acerca si hay una pared en el medio.
public class Camara : MonoBehaviour
{
    public Transform target;                    // el jugador
    public float distance = 10f;                // distancia al jugador
    public float collisionSmoothSpeed = 10f;
    public float wallOffset = 0.3f;             // margen para no pegarse a la pared
    public Vector2 mouseSensitivity = new Vector2(2.5f, 2.5f);
    public Vector2 joystickSensitivity = new Vector2(80f, 80f);
    public float positionSmoothTime = 0.15f;    // que tan suave sigue al jugador
    public Vector2 pitchMinMax = new Vector2(-20, 80);   // cuanto puede mirar para abajo y para arriba
    public LayerMask obstacleLayers;            // que capas cuentan como pared

    private float yaw;     // giro horizontal
    private float pitch;   // giro vertical
    private Vector3 velocidadActual = Vector3.zero;

    void Start()
    {
        // Escondo el mouse para poder girar la camara
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // LateUpdate va despues de que el jugador se movio
    void LateUpdate()
    {
        // La sensibilidad que eligio el jugador en Opciones
        float multiplicador = Opciones.Sensibilidad();

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity.x * multiplicador;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity.y * multiplicador;
        float joystickX = Input.GetAxis("RightStickHorizontal") * joystickSensitivity.x * multiplicador * Time.deltaTime;
        float joystickY = Input.GetAxis("RightStickVertical") * joystickSensitivity.y * multiplicador * Time.deltaTime;

        yaw = yaw + mouseX + joystickX;
        pitch = pitch - mouseY - joystickY;
        pitch = Mathf.Clamp(pitch, pitchMinMax.x, pitchMinMax.y);

        // Donde deberia estar la camara: atras del jugador, segun el giro
        Quaternion giro = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 posicionDeseada = target.position + giro * new Vector3(0f, 0f, -distance);

        // Si hay una pared en el medio, la acerco
        float distanciaReal = distance;
        RaycastHit golpe;
        if (Physics.Linecast(target.position, posicionDeseada, out golpe, obstacleLayers))
        {
            distanciaReal = Vector3.Distance(target.position, golpe.point) - wallOffset;
        }

        Vector3 posicionFinal = target.position + giro * new Vector3(0f, 0f, -distanciaReal);
        transform.position = Vector3.SmoothDamp(transform.position, posicionFinal, ref velocidadActual, positionSmoothTime);
        transform.LookAt(target.position);
    }
}
