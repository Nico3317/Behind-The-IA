using UnityEngine;

// Camara que sigue al jugador desde atras. Se gira con el mouse.
public class Camara : MonoBehaviour
{
    public Transform target;                    // el jugador
    public float distance = 10f;                // distancia al jugador
    public float wallOffset = 0.3f;             // para no pegarse a las paredes
    public Vector2 mouseSensitivity = new Vector2(2.5f, 2.5f);
    public float positionSmoothTime = 0.15f;    // que tan suave lo sigue
    public Vector2 pitchMinMax = new Vector2(-20, 80);  // cuanto puede mirar abajo y arriba
    public LayerMask obstacleLayers;            // que cosas cuentan como pared

    private float giroHorizontal;
    private float giroVertical;
    private Vector3 velocidad;

    void Start()
    {
        // Escondo el mouse
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        // Giro con el mouse (por la sensibilidad elegida en Opciones)
        giroHorizontal = giroHorizontal + Input.GetAxis("Mouse X") * mouseSensitivity.x * Opciones.Sensibilidad();
        giroVertical = giroVertical - Input.GetAxis("Mouse Y") * mouseSensitivity.y * Opciones.Sensibilidad();
        giroVertical = Mathf.Clamp(giroVertical, pitchMinMax.x, pitchMinMax.y);

        Quaternion giro = Quaternion.Euler(giroVertical, giroHorizontal, 0f);
        Vector3 atras = giro * Vector3.back;

        // Si hay una pared entre la camara y el jugador, la acerco
        float distancia = distance;
        RaycastHit golpe;
        if (Physics.Raycast(target.position, atras, out golpe, distance, obstacleLayers))
        {
            distancia = golpe.distance - wallOffset;
        }

        Vector3 lugar = target.position + atras * distancia;
        transform.position = Vector3.SmoothDamp(transform.position, lugar, ref velocidad, positionSmoothTime);
        transform.LookAt(target.position);
    }
}
