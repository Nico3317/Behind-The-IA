using UnityEngine;

// Camara que sigue al jugador desde atras. Se gira con el mouse.
public class Camara : MonoBehaviour
{
    public Transform target;
    public float distance = 10f;
    public float wallOffset = 0.3f;
    public Vector2 mouseSensitivity = new Vector2(2.5f, 2.5f);
    public float positionSmoothTime = 0.15f;
    public Vector2 pitchMinMax = new Vector2(-20, 80);
    public LayerMask obstacleLayers;

    private float giroHorizontal;
    private float giroVertical;
    private Vector3 velocidad;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        giroHorizontal = giroHorizontal + Input.GetAxis("Mouse X") * mouseSensitivity.x * Opciones.Sensibilidad();
        giroVertical = giroVertical - Input.GetAxis("Mouse Y") * mouseSensitivity.y * Opciones.Sensibilidad();
        giroVertical = Mathf.Clamp(giroVertical, pitchMinMax.x, pitchMinMax.y);

        Quaternion giro = Quaternion.Euler(giroVertical, giroHorizontal, 0f);
        Vector3 atras = giro * Vector3.back;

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
