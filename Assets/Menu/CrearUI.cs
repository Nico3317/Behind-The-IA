using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Funciones para crear la pantalla (textos, rectangulos y botones) desde el codigo.
// La pantalla mide 1920 x 1080 y las posiciones se miden desde un "ancla" (por ejemplo el centro).
public static class CrearUI
{
    // Anclas: desde donde se mide la posicion
    public static Vector2 Centro = new Vector2(0.5f, 0.5f);
    public static Vector2 Arriba = new Vector2(0.5f, 1f);
    public static Vector2 Abajo = new Vector2(0.5f, 0f);
    public static Vector2 Izquierda = new Vector2(0f, 0.5f);
    public static Vector2 AbajoDerecha = new Vector2(1f, 0f);

    // La "hoja" donde se dibuja todo. Cuanto mas alto el orden, mas adelante se ve.
    public static Transform Canvas(string nombre, int orden, Transform padre)
    {
        GameObject hoja = new GameObject(nombre);
        hoja.transform.SetParent(padre);
        Canvas canvas = hoja.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = orden;
        CanvasScaler escala = hoja.AddComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920f, 1080f);
        escala.matchWidthOrHeight = 1f;
        hoja.AddComponent<GraphicRaycaster>();

        // Para que los botones se puedan apretar
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventos = new GameObject("EventSystem");
            eventos.AddComponent<EventSystem>();
            eventos.AddComponent<StandaloneInputModule>();
        }
        return hoja.transform;
    }

    // Un objeto vacio del tamaño de la pantalla, para agrupar cosas y prenderlas o apagarlas juntas
    public static GameObject Grupo(string nombre, Transform padre)
    {
        GameObject grupo = new GameObject(nombre);
        grupo.transform.SetParent(padre);
        RectTransform rect = grupo.AddComponent<RectTransform>();
        Llenar(rect);
        return grupo;
    }

    // Un rectangulo de color
    public static Image Imagen(Transform padre, Vector2 ancla, Vector2 posicion, Vector2 tamanio, Color color)
    {
        Image imagen = new GameObject("Imagen").AddComponent<Image>();
        imagen.transform.SetParent(padre);
        imagen.color = color;
        Ubicar(imagen.rectTransform, ancla, posicion, tamanio);
        return imagen;
    }

    // Un rectangulo de color que tapa toda la pantalla
    public static void Fondo(Transform padre, Color color)
    {
        Image fondo = Imagen(padre, Centro, Vector2.zero, Vector2.zero, color);
        Llenar(fondo.rectTransform);
    }

    // Un texto blanco con borde negro
    public static Text Texto(Transform padre, string contenido, int tamanio, Vector2 ancla, Vector2 posicion)
    {
        Text texto = new GameObject("Texto").AddComponent<Text>();
        texto.transform.SetParent(padre);
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = contenido;
        texto.fontSize = tamanio;
        texto.fontStyle = FontStyle.Bold;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.raycastTarget = false;
        texto.gameObject.AddComponent<Outline>();
        Ubicar(texto.rectTransform, ancla, posicion, new Vector2(1500f, tamanio * 2f));
        return texto;
    }

    // Un boton. Para decirle que hace:  boton.onClick.AddListener(NombreDeLaFuncion);
    public static Button Boton(Transform padre, string contenido, Vector2 ancla, Vector2 posicion)
    {
        Image fondo = Imagen(padre, ancla, posicion, new Vector2(520f, 80f), Color.white);
        Button boton = fondo.gameObject.AddComponent<Button>();
        ColorBlock colores = boton.colors;
        colores.normalColor = new Color(0.02f, 0.15f, 0.25f, 0.9f);      // normal
        colores.highlightedColor = new Color(0f, 0.45f, 0.6f);          // con el mouse encima
        colores.disabledColor = new Color(0.1f, 0.1f, 0.1f, 0.6f);      // apagado
        boton.colors = colores;
        Texto(fondo.transform, contenido, 30, Centro, Vector2.zero);
        return boton;
    }

    // Cambia lo que dice un boton
    public static void CambiarTexto(Button boton, string contenido)
    {
        boton.GetComponentInChildren<Text>().text = contenido;
    }

    // Pone un elemento en su lugar
    static void Ubicar(RectTransform rect, Vector2 ancla, Vector2 posicion, Vector2 tamanio)
    {
        rect.anchorMin = ancla;
        rect.anchorMax = ancla;
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamanio;
    }

    // Hace que un elemento ocupe toda la pantalla
    static void Llenar(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
