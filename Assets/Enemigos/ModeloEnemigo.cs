using UnityEngine;

// Arma el dibujo de cada enemigo con figuras simples (cubos, esferas y cilindros) y lo anima.
// tipo: 0 = robot (el que persigue), 1 = dron (el que patrulla), 2 = virus (el del parkour)
public class ModeloEnemigo : MonoBehaviour
{
    public int tipo;
    public Color colorInicial = Color.gray;

    private Transform modelo;          // objeto que agrupa todas las piezas
    private Transform piernaIzquierda;
    private Transform piernaDerecha;
    private Transform[] helices = new Transform[4];
    private Vector3 posicionAnterior;
    private float fase = 0f;           // sirve para las animaciones

    // Awake se ejecuta antes que el Start de los enemigos, asi el modelo ya existe cuando lo pintan
    void Awake()
    {
        modelo = new GameObject("Modelo").transform;
        modelo.SetParent(transform, false);

        if (tipo == 0)
        {
            ArmarRobot();
        }
        else if (tipo == 1)
        {
            ArmarDron();
        }
        else
        {
            ArmarVirus();
        }
        posicionAnterior = transform.position;
    }

    // Cambia el color de las piezas que se llaman "Cuerpo"
    public void PintarCuerpo(Color color)
    {
        Renderer[] piezas = GetComponentsInChildren<Renderer>();
        foreach (Renderer pieza in piezas)
        {
            if (pieza.name == "Cuerpo")
            {
                pieza.material.color = color;
            }
        }
    }

    void Update()
    {
        // Cuanto se movio desde el frame anterior
        Vector3 avance = transform.position - posicionAnterior;
        avance.y = 0f;
        posicionAnterior = transform.position;

        if (tipo == 0)
        {
            // Robot: mueve las piernas mientras camina
            fase = fase + avance.magnitude * 3f;
            float angulo = 0f;
            if (avance.magnitude > 0.001f)
            {
                angulo = Mathf.Sin(fase) * 40f;
            }
            piernaIzquierda.localRotation = Quaternion.Euler(angulo, 0f, 0f);
            piernaDerecha.localRotation = Quaternion.Euler(-angulo, 0f, 0f);
        }
        else if (tipo == 1)
        {
            // Dron: sube y baja un poquito y gira las helices
            fase = fase + Time.deltaTime * 3f;
            modelo.localPosition = Vector3.up * Mathf.Sin(fase) * 0.12f;
            for (int i = 0; i < 4; i++)
            {
                helices[i].Rotate(0f, 1200f * Time.deltaTime, 0f);
            }
        }
        else
        {
            // Virus: da vueltas
            modelo.Rotate(200f * Time.deltaTime, 60f * Time.deltaTime, 0f);
        }
    }

    // ---------- Armar cada enemigo ----------

    // Robot con cuernos y los brazos hacia adelante
    void ArmarRobot()
    {
        Color metal = new Color(0.2f, 0.2f, 0.22f);

        Pieza(PrimitiveType.Cube, "Cuerpo", modelo, new Vector3(0f, 0.1f, 0f), new Vector3(0.8f, 0.8f, 0.5f), colorInicial);
        Pieza(PrimitiveType.Cube, "Cuerpo", modelo, new Vector3(0f, 0.78f, 0f), new Vector3(0.55f, 0.45f, 0.5f), colorInicial);
        Pieza(PrimitiveType.Cube, "Boca", modelo, new Vector3(0f, 0.66f, 0.25f), new Vector3(0.35f, 0.08f, 0.04f), Color.black);

        // Lado izquierdo (-1) y lado derecho (1)
        for (int lado = -1; lado <= 1; lado = lado + 2)
        {
            Pieza(PrimitiveType.Sphere, "Ojo", modelo, new Vector3(0.14f * lado, 0.85f, 0.25f), new Vector3(0.14f, 0.14f, 0.14f), Color.yellow);

            Transform cuerno = Pieza(PrimitiveType.Cylinder, "Cuerno", modelo, new Vector3(0.22f * lado, 1.1f, 0f), new Vector3(0.1f, 0.2f, 0.1f), metal);
            cuerno.localRotation = Quaternion.Euler(0f, 0f, -25f * lado);

            Pieza(PrimitiveType.Cube, "Brazo", modelo, new Vector3(0.5f * lado, 0.3f, 0.3f), new Vector3(0.18f, 0.18f, 0.8f), metal);
            Pieza(PrimitiveType.Sphere, "Mano", modelo, new Vector3(0.5f * lado, 0.3f, 0.75f), new Vector3(0.26f, 0.26f, 0.26f), Color.black);

            // La pierna cuelga de la cadera, asi se puede balancear
            Transform cadera = new GameObject("Cadera").transform;
            cadera.SetParent(modelo, false);
            cadera.localPosition = new Vector3(0.22f * lado, -0.3f, 0f);
            Pieza(PrimitiveType.Cube, "Pierna", cadera, new Vector3(0f, -0.35f, 0f), new Vector3(0.22f, 0.7f, 0.25f), metal);

            if (lado == -1)
            {
                piernaIzquierda = cadera;
            }
            else
            {
                piernaDerecha = cadera;
            }
        }
    }

    // Dron con un ojo y cuatro helices
    void ArmarDron()
    {
        Color metal = new Color(0.25f, 0.25f, 0.3f);

        Pieza(PrimitiveType.Sphere, "Cuerpo", modelo, new Vector3(0f, 0.2f, 0f), new Vector3(0.9f, 0.7f, 0.9f), colorInicial);
        Pieza(PrimitiveType.Sphere, "Ojo", modelo, new Vector3(0f, 0.2f, 0.36f), new Vector3(0.36f, 0.36f, 0.36f), Color.white);
        Pieza(PrimitiveType.Sphere, "Pupila", modelo, new Vector3(0f, 0.2f, 0.5f), new Vector3(0.18f, 0.18f, 0.18f), Color.red);
        Pieza(PrimitiveType.Cylinder, "Antena", modelo, new Vector3(0f, 0.7f, 0f), new Vector3(0.05f, 0.2f, 0.05f), metal);
        Pieza(PrimitiveType.Sphere, "Luz", modelo, new Vector3(0f, 0.92f, 0f), new Vector3(0.14f, 0.14f, 0.14f), Color.red);

        for (int i = 0; i < 4; i++)
        {
            // Cada brazo apunta para un lado distinto (45, 135, 225 y 315 grados)
            Vector3 direccion = Quaternion.Euler(0f, 45f + 90f * i, 0f) * Vector3.forward;

            Transform brazo = Pieza(PrimitiveType.Cube, "Brazo", modelo, direccion * 0.5f + Vector3.up * 0.4f, new Vector3(0.08f, 0.08f, 0.6f), metal);
            brazo.localRotation = Quaternion.LookRotation(direccion);

            helices[i] = Pieza(PrimitiveType.Cube, "Helice", modelo, direccion * 0.8f + Vector3.up * 0.5f, new Vector3(0.6f, 0.03f, 0.08f), Color.black);
        }
    }

    // Virus: una esfera con puas para todos lados
    void ArmarVirus()
    {
        Color colorPuas = new Color(0.9f, 0.1f, 0.4f);
        Pieza(PrimitiveType.Sphere, "Cuerpo", modelo, Vector3.zero, new Vector3(1.1f, 1.1f, 1.1f), colorInicial);

        Vector3[] direcciones =
        {
            Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back,
            new Vector3(1, 1, 1), new Vector3(1, 1, -1), new Vector3(1, -1, 1), new Vector3(1, -1, -1),
            new Vector3(-1, 1, 1), new Vector3(-1, 1, -1), new Vector3(-1, -1, 1), new Vector3(-1, -1, -1)
        };

        foreach (Vector3 direccion in direcciones)
        {
            Vector3 d = direccion.normalized;
            Transform pua = Pieza(PrimitiveType.Cylinder, "Pua", modelo, d * 0.65f, new Vector3(0.12f, 0.2f, 0.12f), colorPuas);
            pua.localRotation = Quaternion.FromToRotation(Vector3.up, d);
            Pieza(PrimitiveType.Sphere, "Punta", modelo, d * 0.85f, new Vector3(0.24f, 0.24f, 0.24f), colorPuas);
        }
    }

    // Crea una pieza (sin collider: el choque lo maneja el collider del enemigo)
    Transform Pieza(PrimitiveType forma, string nombre, Transform padre, Vector3 posicion, Vector3 tamanio, Color color)
    {
        GameObject pieza = GameObject.CreatePrimitive(forma);
        pieza.name = nombre;
        Destroy(pieza.GetComponent<Collider>());
        pieza.transform.SetParent(padre, false);
        pieza.transform.localPosition = posicion;
        pieza.transform.localScale = tamanio;
        pieza.GetComponent<Renderer>().material.color = color;
        return pieza.transform;
    }
}
