using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Cinemática emocional de los Recuerdos de Padre e Hija (Artur y Mila).
// Muestra la dualidad de Artur: su expresión cansada y vulnerable al recordar a Mila junto a la fotografía
// gastada de Mila abrazando su conejito de peluche ("Por ella... lo haría todo"), con movimiento Ken Burns y máquina de escribir.
public class MilaMemoryCutsceneUI : MonoBehaviour
{
    public static MilaMemoryCutsceneUI Instancia { get; private set; }
    public static bool EstaEnRecuerdo { get; private set; }

    private static Texture2D hojaDisenoCache;

    private GameObject panelRaiz;
    private CanvasGroup grupoCanvas;
    private RectTransform rectEscenaImagen;
    private Image imagenEscena;
    private Image imagenRetratoArtur;
    private TMP_Text textoEncabezado;
    private TMP_Text textoLema;
    private TMP_Text textoSubtituloCine;
    private TMP_Text textoContinuar;

    private string[] planosTexto;
    private int indicePlanoActual;
    private bool escribiendo;
    private string textoCompletoActual;
    private Coroutine corrutinaEscritura;

    public static MilaMemoryCutsceneUI AsegurarInstancia()
    {
        if (Instancia != null)
            return Instancia;

        MilaMemoryCutsceneUI existente = FindAnyObjectByType<MilaMemoryCutsceneUI>();
        if (existente != null)
        {
            Instancia = existente;
            return Instancia;
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return null;

        GameObject go = new GameObject("Cinematica_RecuerdosMila", typeof(RectTransform));
        go.transform.SetParent(canvas.transform, false);
        Instancia = go.AddComponent<MilaMemoryCutsceneUI>();
        Instancia.ConstruirUI();
        return Instancia;
    }

    public static Texture2D ObtenerHojaDisenoArtur()
    {
        if (hojaDisenoCache != null)
            return hojaDisenoCache;

        string[] rutas =
        {
            Path.Combine(Application.streamingAssetsPath, "Sprites/Artur_HojaDiseno.jpg"),
            Path.Combine(Application.dataPath, "Resources/Sprites/Artur_HojaDiseno.jpg")
        };
        foreach (string rutaArchivo in rutas)
        {
            if (File.Exists(rutaArchivo))
            {
                byte[] bytes = File.ReadAllBytes(rutaArchivo);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (tex.LoadImage(bytes))
                {
                    tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    hojaDisenoCache = tex;
                    return hojaDisenoCache;
                }
            }
        }

        hojaDisenoCache = Resources.Load<Texture2D>("Sprites/Artur_HojaDiseno");
        return hojaDisenoCache;
    }

    public static Sprite RecortarDeHojaDiseno(float uMin, float vMin, float anchoNorm, float altoNorm)
    {
        Texture2D tex = ObtenerHojaDisenoArtur();
        if (tex == null)
            return null;

        int x = Mathf.Clamp(Mathf.RoundToInt(uMin * tex.width), 0, tex.width - 2);
        int y = Mathf.Clamp(Mathf.RoundToInt(vMin * tex.height), 0, tex.height - 2);
        int w = Mathf.Clamp(Mathf.RoundToInt(anchoNorm * tex.width), 1, tex.width - x);
        int h = Mathf.Clamp(Mathf.RoundToInt(altoNorm * tex.height), 1, tex.height - y);

        return Sprite.Create(tex, new Rect(x, y, w, h), new Vector2(0.5f, 0.5f), 100f);
    }

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        if (panelRaiz == null)
            ConstruirUI();
    }

    private void ConstruirUI()
    {
        panelRaiz = gameObject;
        RectTransform rect = GetComponent<RectTransform>();
        if (rect == null)
            rect = gameObject.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        grupoCanvas = gameObject.GetComponent<CanvasGroup>();
        if (grupoCanvas == null)
            grupoCanvas = gameObject.AddComponent<CanvasGroup>();

        // 1. Fondo y viñeta cinematográfica melancólica
        Image imgVineta = gameObject.GetComponent<Image>();
        if (imgVineta == null)
            imgVineta = gameObject.AddComponent<Image>();
        imgVineta.sprite = CrearSpriteVinetaSepia();
        imgVineta.color = Color.white;

        // 2. Marco del plano principal (Fotografía de Mila con su conejito de peluche / Recuerdo Padre e Hija)
        GameObject marcoEscena = new GameObject("Marco_PlanoCinematica", typeof(RectTransform));
        marcoEscena.transform.SetParent(transform, false);
        RectTransform rMarco = marcoEscena.GetComponent<RectTransform>();
        rMarco.anchorMin = new Vector2(0.57f, 0.56f);
        rMarco.anchorMax = new Vector2(0.57f, 0.56f);
        rMarco.sizeDelta = new Vector2(560f, 380f);
        Image imgBorde = marcoEscena.AddComponent<Image>();
        imgBorde.color = new Color(0.82f, 0.75f, 0.62f, 0.45f);

        GameObject foto = new GameObject("Plano_Imagen", typeof(RectTransform));
        foto.transform.SetParent(marcoEscena.transform, false);
        rectEscenaImagen = foto.GetComponent<RectTransform>();
        rectEscenaImagen.anchorMin = new Vector2(0.5f, 0.5f);
        rectEscenaImagen.anchorMax = new Vector2(0.5f, 0.5f);
        rectEscenaImagen.sizeDelta = new Vector2(544f, 364f);
        imagenEscena = foto.AddComponent<Image>();
        imagenEscena.preserveAspect = true;

        // 3. Retrato lateral de Artur mostrando su lado humano, cansado y vulnerable al recordar a Mila
        GameObject marcoArtur = new GameObject("Marco_RetratoArturVulnerable", typeof(RectTransform));
        marcoArtur.transform.SetParent(transform, false);
        RectTransform rArtur = marcoArtur.GetComponent<RectTransform>();
        rArtur.anchorMin = new Vector2(0.24f, 0.56f);
        rArtur.anchorMax = new Vector2(0.24f, 0.56f);
        rArtur.sizeDelta = new Vector2(280f, 350f);
        Image imgMarcoArtur = marcoArtur.AddComponent<Image>();
        imgMarcoArtur.color = new Color(0.18f, 0.16f, 0.16f, 0.85f);

        GameObject retArtur = new GameObject("Retrato_Artur", typeof(RectTransform));
        retArtur.transform.SetParent(marcoArtur.transform, false);
        RectTransform rRet = retArtur.GetComponent<RectTransform>();
        rRet.anchorMin = new Vector2(0.5f, 0.5f);
        rRet.anchorMax = new Vector2(0.5f, 0.5f);
        rRet.sizeDelta = new Vector2(268f, 338f);
        imagenRetratoArtur = retArtur.AddComponent<Image>();
        imagenRetratoArtur.preserveAspect = true;

        // Lema personal de Artur bajo su retrato
        GameObject lemaObj = new GameObject("Lema_Artur", typeof(RectTransform));
        lemaObj.transform.SetParent(marcoArtur.transform, false);
        RectTransform rLema = lemaObj.GetComponent<RectTransform>();
        rLema.anchorMin = new Vector2(0.5f, 0f);
        rLema.anchorMax = new Vector2(0.5f, 0f);
        rLema.anchoredPosition = new Vector2(0f, -26f);
        rLema.sizeDelta = new Vector2(320f, 36f);
        textoLema = lemaObj.AddComponent<TextMeshProUGUI>();
        textoLema.text = "<i>\"Por ella... lo haría todo.\"</i>";
        textoLema.fontSize = 18f;
        textoLema.color = new Color(0.90f, 0.78f, 0.58f, 0.92f);
        textoLema.alignment = TextAlignmentOptions.Center;

        // 4. Bandas negras de cine (Letterbox superior e inferior)
        CrearBandaCine("BandaCine_Superior", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), 110f);
        CrearBandaCine("BandaCine_Inferior", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), 165f);

        // 5. Encabezado en la banda superior
        GameObject encObj = new GameObject("Encabezado_Recuerdo", typeof(RectTransform));
        encObj.transform.SetParent(transform, false);
        RectTransform rEnc = encObj.GetComponent<RectTransform>();
        rEnc.anchorMin = new Vector2(0.5f, 0.94f);
        rEnc.anchorMax = new Vector2(0.5f, 0.94f);
        rEnc.sizeDelta = new Vector2(1100f, 45f);
        textoEncabezado = encObj.AddComponent<TextMeshProUGUI>();
        textoEncabezado.fontSize = 22f;
        textoEncabezado.fontStyle = FontStyles.Bold;
        textoEncabezado.color = new Color(0.92f, 0.78f, 0.45f, 0.95f);
        textoEncabezado.alignment = TextAlignmentOptions.Center;

        // 6. Subtítulo emocional estilo The Last of Us en la banda inferior
        GameObject memObj = new GameObject("Subtitulo_Pelicula", typeof(RectTransform));
        memObj.transform.SetParent(transform, false);
        RectTransform rMem = memObj.GetComponent<RectTransform>();
        rMem.anchorMin = new Vector2(0.5f, 0.11f);
        rMem.anchorMax = new Vector2(0.5f, 0.11f);
        rMem.sizeDelta = new Vector2(1180f, 92f);
        textoSubtituloCine = memObj.AddComponent<TextMeshProUGUI>();
        textoSubtituloCine.fontSize = 22f;
        textoSubtituloCine.color = new Color(0.96f, 0.95f, 0.90f, 1f);
        textoSubtituloCine.alignment = TextAlignmentOptions.Center;
        textoSubtituloCine.textWrappingMode = TextWrappingModes.Normal;

        // 7. Indicador de avance de plano
        GameObject contObj = new GameObject("Texto_Continuar", typeof(RectTransform));
        contObj.transform.SetParent(transform, false);
        RectTransform rCont = contObj.GetComponent<RectTransform>();
        rCont.anchorMin = new Vector2(0.5f, 0.03f);
        rCont.anchorMax = new Vector2(0.5f, 0.03f);
        rCont.sizeDelta = new Vector2(650f, 32f);
        textoContinuar = contObj.AddComponent<TextMeshProUGUI>();
        textoContinuar.fontSize = 16.5f;
        textoContinuar.color = new Color(0.85f, 0.75f, 0.55f, 0.85f);
        textoContinuar.alignment = TextAlignmentOptions.Center;

        panelRaiz.SetActive(false);
        EstaEnRecuerdo = false;
    }

    private void CrearBandaCine(string nombre, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, float alto)
    {
        GameObject banda = new GameObject(nombre, typeof(RectTransform));
        banda.transform.SetParent(transform, false);
        RectTransform r = banda.GetComponent<RectTransform>();
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.pivot = pivot;
        r.anchoredPosition = Vector2.zero;
        r.sizeDelta = new Vector2(0f, alto);
        Image img = banda.AddComponent<Image>();
        img.color = new Color(0.015f, 0.015f, 0.025f, 0.98f);
    }

    public void MostrarRecuerdo(string tituloPista, string descripcionBase)
    {
        transform.SetAsLastSibling();
        panelRaiz.SetActive(true);
        EstaEnRecuerdo = true;

        if (textoEncabezado != null)
            textoEncabezado.text = "RECUERDO DE PADRE E HIJA — " + tituloPista.ToUpperInvariant();

        planosTexto = ObtenerGuionCinematica(tituloPista, descripcionBase);
        indicePlanoActual = 0;
        MostrarPlanoActual();
    }

    private void MostrarPlanoActual()
    {
        // 1. Retrato vulnerable de Artur según el plano del recuerdo (cabizbajo o mirando al cielo con dolor)
        Sprite retratoVulnerable = (indicePlanoActual % 2 == 0)
            ? RecortarDeHojaDiseno(0.42f, 0.26f, 0.19f, 0.31f)  // Artur cabizbajo, expresión cansada y vulnerable
            : RecortarDeHojaDiseno(0.60f, 0.26f, 0.21f, 0.30f); // Artur cerrando los ojos con dolor por Mila

        if (imagenRetratoArtur != null && retratoVulnerable != null)
            imagenRetratoArtur.sprite = retratoVulnerable;

        // 2. Plano central: priorizar la foto gastada de Mila abrazando su conejito de peluche de la hoja de diseño
        Sprite planoImagen = Resources.Load<Sprite>($"Cutscenes/Recuerdo_{indicePlanoActual + 1}");
        if (planoImagen == null)
        {
            if (indicePlanoActual == 0)
                planoImagen = RecortarDeHojaDiseno(0.75f, 0.57f, 0.24f, 0.36f); // Foto de Mila con su conejito de peluche y el corazón
            else if (indicePlanoActual == 1)
                planoImagen = RecortarDeHojaDiseno(0.41f, 0.56f, 0.58f, 0.42f); // Composición de Artur y la fotografía de Mila
            else
                planoImagen = RecortarDeHojaDiseno(0.75f, 0.57f, 0.24f, 0.36f);
        }
        if (planoImagen == null)
            planoImagen = CrearSpriteEscenaCinematica(indicePlanoActual);

        if (imagenEscena != null)
            imagenEscena.sprite = planoImagen;

        if (rectEscenaImagen != null)
            rectEscenaImagen.localScale = Vector3.one;

        textoCompletoActual = planosTexto[indicePlanoActual];
        if (textoContinuar != null)
        {
            textoContinuar.text = (indicePlanoActual < planosTexto.Length - 1)
                ? $"[ESPACIO / E] Siguiente plano ({indicePlanoActual + 1}/{planosTexto.Length})"
                : "[ESPACIO / E] Guardar la foto de Mila y continuar";
        }

        if (corrutinaEscritura != null)
            StopCoroutine(corrutinaEscritura);
        corrutinaEscritura = StartCoroutine(EfectoMaquinaEscribir(textoCompletoActual));
    }

    private string[] ObtenerGuionCinematica(string titulo, string desc)
    {
        if (titulo.Contains("Informe"))
        {
            return new string[]
            {
                "<color=#FFD54F>Artur (sacando la foto gastada de su abrigo):</color> \"Todavía llevo su foto junto al pecho... Mila sonriendo mientras abrazaba aquel conejito de peluche que le regalé.\"",
                "<color=#90CAF9>Artur:</color> \"Dejé aquella vida atrás por ella. No nací siendo un monstruo; solo quería ser el padre que merecía.\"",
                "<color=#90CAF9>Artur:</color> \"Pero ella descubrió que mi pasado nos seguía hasta el muelle. Por ella... lo haría todo.\""
            };
        }
        if (titulo.Contains("carta de Mila"))
        {
            return new string[]
            {
                "<color=#FFD54F>Mila (Voz en la carta):</color> \"Papá: sé que guardas mi foto con el conejito en tu abrigo cada vez que sales a la lluvia.\"",
                "<color=#FFD54F>Mila (Voz en la carta):</color> \"Ellos vinieron buscando tus viejos archivos. Los escondí aquí para protegerte, igual que tú siempre me protegiste a mí.\"",
                "<color=#90CAF9>Artur (con la voz quebrada):</color> \"Perdí mi razón de vivir esa noche... pero no voy a dejar que su sacrificio sea en vano.\""
            };
        }
        return new string[]
        {
            $"\"{desc}\"",
            "<color=#90CAF9>Artur (mirando la foto de Mila):</color> \"Por ella... lo haría todo.\""
        };
    }

    private IEnumerator EfectoMaquinaEscribir(string texto)
    {
        escribiendo = true;
        textoSubtituloCine.text = "";

        for (int i = 0; i < texto.Length; i++)
        {
            if (texto[i] == '<')
            {
                int cierre = texto.IndexOf('>', i);
                if (cierre != -1)
                    i = cierre;
            }

            textoSubtituloCine.text = texto.Substring(0, i + 1);
            if (i % 3 == 0)
                ProceduralAudioManager.AsegurarInstancia().ReproducirTecla();
            yield return new WaitForSecondsRealtime(0.02f);
        }

        escribiendo = false;
    }

    private void Update()
    {
        if (!EstaEnRecuerdo)
            return;

        if (rectEscenaImagen != null)
        {
            rectEscenaImagen.localScale = Vector3.Lerp(
                rectEscenaImagen.localScale,
                new Vector3(1.08f, 1.08f, 1f),
                Time.unscaledDeltaTime * 0.35f
            );
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return))
        {
            if (escribiendo)
            {
                if (corrutinaEscritura != null)
                    StopCoroutine(corrutinaEscritura);
                textoSubtituloCine.text = textoCompletoActual;
                escribiendo = false;
            }
            else if (planosTexto != null && indicePlanoActual < planosTexto.Length - 1)
            {
                indicePlanoActual++;
                MostrarPlanoActual();
            }
            else
            {
                CerrarRecuerdo();
            }
        }
    }

    private void CerrarRecuerdo()
    {
        EstaEnRecuerdo = false;
        panelRaiz.SetActive(false);
    }

    private Sprite CrearSpriteVinetaSepia()
    {
        const int res = 96;
        Texture2D tex = new Texture2D(res, res);
        Vector2 c = new Vector2(res * 0.5f, res * 0.5f);
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c) / (res * 0.5f);
                Color centro = new Color(0.11f, 0.10f, 0.12f, 0.92f);
                Color borde = new Color(0.02f, 0.02f, 0.03f, 0.98f);
                tex.SetPixel(x, y, Color.Lerp(centro, borde, Mathf.Clamp01(d)));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);
    }

    private Sprite CrearSpriteEscenaCinematica(int indicePlano)
    {
        const int w = 128;
        const int h = 68;
        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, new Color(0.16f, 0.13f, 0.11f, 1f));
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 64f);
    }
}
