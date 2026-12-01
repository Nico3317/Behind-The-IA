using UnityEngine;

// Arma el dibujo de cada enemigo con figuras simples y lo anima.
// tipo: 0 = robot, 1 = dron, 2 = virus
public class ModeloEnemigo : MonoBehaviour
{
    public int tipo;
    public Color colorInicial = Color.gray;

    private Transform dibujo;          // agrupa todas las piezas
    private float tiempo = 0f;

    // Awake pasa antes que el Start de los enemigos, asi el dibujo ya existe cuando lo pintan
    void Awake()
    {
        dibujo = new GameObject("Dibujo").transform;
        dibujo.SetParent(transform, false);

        if (tipo == 0)
        {
            // Robot: cuerpo, cabeza, ojos amarillos y brazos
            Pieza(PrimitiveType.Cube, "Cuerpo", new Vector3(0f, 0f, 0f), new Vector3(0.8f, 1f, 0.5f), colorInicial);
            Pieza(PrimitiveType.Cube, "Cuerpo", new Vector3(0f, 0.8f, 0f), new Vector3(0.55f, 0.45f, 0.5f), colorInicial);
            Pieza(PrimitiveType.Sphere, "Ojo", new Vector3(-0.14f, 0.85f, 0.25f), new Vector3(0.14f, 0.14f, 0.14f), Color.yellow);
            Pieza(PrimitiveType.Sphere, "Ojo", new Vector3(0.14f, 0.85f, 0.25f), new Vector3(0.14f, 0.14f, 0.14f), Color.yellow);
            Pieza(PrimitiveType.Cube, "Brazo", new Vector3(-0.5f, 0.3f, 0.3f), new Vector3(0.18f, 0.18f, 0.8f), Color.black);
            Pieza(PrimitiveType.Cube, "Brazo", new Vector3(0.5f, 0.3f, 0.3f), new Vector3(0.18f, 0.18f, 0.8f), Color.black);
            Pieza(PrimitiveType.Cube, "Pierna", new Vector3(-0.22f, -0.7f, 0f), new Vector3(0.22f, 0.6f, 0.25f), Color.black);
            Pieza(PrimitiveType.Cube, "Pierna", new Vector3(0.22f, -0.7f, 0f), new Vector3(0.22f, 0.6f, 0.25f), Color.black);
        }
        else if (tipo == 1)
        {
            // Dron: una bola con un ojo y dos helices
            Pieza(PrimitiveType.Sphere, "Cuerpo", new Vector3(0f, 0.2f, 0f), new Vector3(0.9f, 0.7f, 0.9f), colorInicial);
            Pieza(PrimitiveType.Sphere, "Ojo", new Vector3(0f, 0.2f, 0.36f), new Vector3(0.36f, 0.36f, 0.36f), Color.white);
            Pieza(PrimitiveType.Sphere, "Pupila", new Vector3(0f, 0.2f, 0.5f), new Vector3(0.18f, 0.18f, 0.18f), Color.red);
            Pieza(PrimitiveType.Cube, "Helice", new Vector3(0f, 0.65f, 0f), new Vector3(1.6f, 0.04f, 0.12f), Color.black);
            Pieza(PrimitiveType.Cube, "Helice", new Vector3(0f, 0.65f, 0f), new Vector3(0.12f, 0.04f, 1.6f), Color.black);
        }
        else
        {
            // Virus: una bola con puas
            Pieza(PrimitiveType.Sphere, "Cuerpo", Vector3.zero, new Vector3(1.1f, 1.1f, 1.1f), colorInicial);
            Color rosa = new Color(0.9f, 0.1f, 0.4f);
            Pieza(PrimitiveType.Sphere, "Pua", new Vector3(0f, 0.7f, 0f), new Vector3(0.3f, 0.3f, 0.3f), rosa);
            Pieza(PrimitiveType.Sphere, "Pua", new Vector3(0f, -0.7f, 0f), new Vector3(0.3f, 0.3f, 0.3f), rosa);
            Pieza(PrimitiveType.Sphere, "Pua", new Vector3(0.7f, 0f, 0f), new Vector3(0.3f, 0.3f, 0.3f), rosa);
            Pieza(PrimitiveType.Sphere, "Pua", new Vector3(-0.7f, 0f, 0f), new Vector3(0.3f, 0.3f, 0.3f), rosa);
            Pieza(PrimitiveType.Sphere, "Pua", new Vector3(0f, 0f, 0.7f), new Vector3(0.3f, 0.3f, 0.3f), rosa);
            Pieza(PrimitiveType.Sphere, "Pua", new Vector3(0f, 0f, -0.7f), new Vector3(0.3f, 0.3f, 0.3f), rosa);
        }
    }

    void Update()
    {
        tiempo = tiempo + Time.deltaTime;

        if (tipo == 1)
        {
            // Dron: flota subiendo y bajando
            dibujo.localPosition = new Vector3(0f, Mathf.Sin(tiempo * 3f) * 0.12f, 0f);
        }
        if (tipo == 2)
        {
            // Virus: da vueltas
            dibujo.Rotate(200f * Time.deltaTime, 60f * Time.deltaTime, 0f);
        }
    }

    // Cambia el color de las piezas que se llaman "Cuerpo"
    public void Pintar(Color color)
    {
        foreach (Renderer pieza in GetComponentsInChildren<Renderer>())
        {
            if (pieza.name == "Cuerpo")
            {
                pieza.material.color = color;
            }
        }
    }

    // Crea una pieza del dibujo (sin choque: el choque lo maneja el enemigo)
    void Pieza(PrimitiveType forma, string nombre, Vector3 lugar, Vector3 tamanio, Color color)
    {
        GameObject pieza = GameObject.CreatePrimitive(forma);
        pieza.name = nombre;
        Destroy(pieza.GetComponent<Collider>());
        pieza.transform.SetParent(dibujo, false);
        pieza.transform.localPosition = lugar;
        pieza.transform.localScale = tamanio;
        pieza.GetComponent<Renderer>().material.color = color;
    }
}
