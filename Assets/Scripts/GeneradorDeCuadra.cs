using UnityEngine;

// Genera la ciudad de la escena test_player: una grilla de cuadras,
// y en cada cuadra pone al azar un edificio vacio o un edificio con parkour.
public class GeneradorDeCuadra : MonoBehaviour
{
    public GameObject edificioVacio;
    public GameObject edificioConParkour;
    public int cantidadCuadrasX = 3;
    public int cantidadCuadrasZ = 3;
    public float espacioEntreCuadras = 60f;   // ancho de la calle

    void Start()
    {
        // Mido cuanto ocupa un edificio para saber cada cuanto poner uno
        Bounds tamanio = MedirTamanio(edificioVacio);
        float pasoX = tamanio.size.x + espacioEntreCuadras;
        float pasoZ = tamanio.size.z + espacioEntreCuadras;

        for (int x = 0; x < cantidadCuadrasX; x++)
        {
            for (int z = 0; z < cantidadCuadrasZ; z++)
            {
                Vector3 posicion = new Vector3(x * pasoX, 0f, z * pasoZ);
                PonerEdificio(posicion);
            }
        }
    }

    void PonerEdificio(Vector3 posicion)
    {
        // Mitad de chances para cada edificio
        if (Random.value > 0.5f)
        {
            // El edificio vacio va a 80 metros de altura (asi estaba en el diseño original)
            posicion.y = 80f;
            Instantiate(edificioVacio, posicion, Quaternion.identity);
        }
        else
        {
            GameObject edificio = Instantiate(edificioConParkour, posicion, Quaternion.identity);

            // Lo bajo para que toque el piso
            Bounds tamanio = MedirTamanio(edificio);
            edificio.transform.position = edificio.transform.position - new Vector3(0f, tamanio.min.y, 0f);

            // Y lo corro un poco para que quede centrado en la cuadra
            edificio.transform.position = edificio.transform.position - new Vector3(35f, 0f, 22f);
        }
    }

    // Devuelve la caja que ocupa un objeto con todas sus partes
    Bounds MedirTamanio(GameObject objeto)
    {
        Renderer[] partes = objeto.GetComponentsInChildren<Renderer>();
        Bounds caja = partes[0].bounds;
        foreach (Renderer parte in partes)
        {
            caja.Encapsulate(parte.bounds);
        }
        return caja;
    }
}
