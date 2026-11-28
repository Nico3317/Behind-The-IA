using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Funciones cortitas para crear la interfaz (textos, imagenes y botones) desde el codigo.
// Las usan todos los menus. Ejemplo:  CrearUI.Texto(pantalla, "Hola", 40, CrearUI.Centro, Vector2.zero, Color.white);
public static class CrearUI
{
    // Puntos de la pantalla desde donde se mide la posicion
    public static Vector2 Centro = new Vector2(0.5f, 0.5f);
    public static Vector2 Arriba = new Vector2(0.5f, 1f);
    public static Vector2 Abajo = new Vector2(0.5f, 0f);
    public static Vector2 Izquierda = new Vector2(0f, 0.5f);
    public static Vector2 ArribaIzquierda = new Vector2(0f, 1f);
    public static Vector2 AbajoDerecha = new Vector2(1f, 0f);

    // Colores de los menus
    public static Color Celeste = new Color(0f, 0.9f, 1f);
    public static Color ColorBoton = new Color(0.02f, 0.15f, 0.25f, 0.9f);

    // Crea la "hoja" donde se dibuja todo. Cuanto mas alto el orden, mas adelante se ve.
    public static Transform Canvas(string nombre, int orden, Transform padre)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);

        Canvas canvas = objeto.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = orden;

        // Se agranda o achica segun el alto de la pantalla, tomando 1920x1080 como medida base
        CanvasScaler escala = objeto.AddComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920f, 1080f);
        escala.matchWidthOrHeight = 1f;

        // Para poder hacer clic en los botones
        objeto.AddComponent<GraphicRaycaster>();
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventos = new GameObject("EventSystem");
            eventos.AddComponent<EventSystem>();
            eventos.AddComponent<StandaloneInputModule>();
        }

        return objeto.transform;
    }

    // Un objeto vacio que ocupa toda la pantalla (sirve para agrupar cosas y prenderlas o apagarlas juntas)
    public static GameObject Grupo(string nombre, Transform padre)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return objeto;
    }

    // Un rectangulo de color
    public static Image Imagen(string nombre, Transform padre, Vector2 ancla, Vector2 posicion, Vector2 tamanio, Color color)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        Image imagen = objeto.AddComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;
        Ubicar(imagen.rectTransform, ancla, posicion, tamanio);
        return imagen;
    }

    // Un rectangulo de color que tapa toda la pantalla
    public static Image Fondo(Transform padre, Color color)
    {
        Image imagen = Imagen("Fondo", padre, Centro, Vector2.zero, Vector2.zero, color);
        imagen.rectTransform.anchorMin = Vector2.zero;
        imagen.rectTransform.anchorMax = Vector2.one;
        imagen.rectTransform.offsetMin = Vector2.zero;
        imagen.rectTransform.offsetMax = Vector2.zero;
        imagen.raycastTarget = true;   // asi no se puede tocar lo que queda atras
        return imagen;
    }

    // Un texto
    public static Text Texto(Transform padre, string contenido, int tamanio, Vector2 ancla, Vector2 posicion, Color color)
    {
        GameObject objeto = new GameObject("Texto");
        objeto.transform.SetParent(padre, false);
        Text texto = objeto.AddComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = contenido;
        texto.fontSize = tamanio;
        texto.fontStyle = FontStyle.Bold;
        texto.color = color;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.raycastTarget = false;
        objeto.AddComponent<Outline>().effectColor = Color.black;   // borde negro para que se lea
        Ubicar(texto.rectTransform, ancla, posicion, new Vector2(1400f, tamanio * 2f));
        return texto;
    }

    // Un boton con texto. Despues hay que decirle que hace:  boton.onClick.AddListener(MiFuncion);
    public static Button Boton(Transform padre, string contenido, Vector2 ancla, Vector2 posicion)
    {
        Image fondo = Imagen("Boton " + contenido, padre, ancla, posicion, new Vector2(520f, 80f), Color.white);
        fondo.raycastTarget = true;

        Button boton = fondo.gameObject.AddComponent<Button>();
        ColorBlock colores = boton.colors;
        colores.normalColor = ColorBoton;
        colores.highlightedColor = new Color(0f, 0.45f, 0.6f, 1f);   // con el mouse encima
        colores.pressedColor = new Color(0f, 0.7f, 0.85f, 1f);       // apretado
        colores.selectedColor = ColorBoton;
        colores.disabledColor = new Color(0.1f, 0.1f, 0.1f, 0.6f);
        boton.colors = colores;

        Text texto = Texto(fondo.transform, contenido, 32, Centro, Vector2.zero, Color.white);
        texto.rectTransform.sizeDelta = new Vector2(520f, 80f);
        return boton;
    }

    // Cambia el texto que tiene escrito un boton
    public static void CambiarTextoDelBoton(Button boton, string contenido)
    {
        boton.GetComponentInChildren<Text>().text = contenido;
    }

    // Pone un elemento en su lugar
    public static void Ubicar(RectTransform rect, Vector2 ancla, Vector2 posicion, Vector2 tamanio)
    {
        rect.anchorMin = ancla;
        rect.anchorMax = ancla;
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamanio;
    }
}
