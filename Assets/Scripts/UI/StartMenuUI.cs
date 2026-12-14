using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

// Pantalla de inicio Neo-Noir y Prólogo Cinematográfico:
// 1. Tipografía estilo imprenta / máquina de escribir de thriller oscuro (Courier New Bold limpia y muy legible).
// 2. Sonido realista de teclado/máquina de escribir en cada letra (sin ruidos "puff" ni truenos de fondo).
// 3. Aviso inferior claro y parpadeante ("► Pulsa [ENTER] o haz [CLIC] para continuar ◄") esperando al jugador.
// 4. Video Artur1.mp4 (1280x720, 10s) encajado al 100% dentro de la pantalla sin recortar nada y reproducido de principio a fin.
public class StartMenuUI : MonoBehaviour
{
    public static bool EstaEnMenuInicio { get; private set; }

    private CanvasGroup grupoCanvas;
    private GameObject fondoMenuArte;
    private GameObject marcoCentral;
    private GameObject panelControles;

    // Elementos del Prólogo Cinematográfico
    private GameObject contenedorPrologo;
    private GameObject barraSup;
    private GameObject barraInf;
    private TMP_Text textoNarrativoPrologo;
    private GameObject cajaAvisoContinuar;
    private TMP_Text textoAyudaSaltar;
    private RawImage pantallaVideo;
    private AspectRatioFitter ajusteAspectoVideo;
    private VideoPlayer reproductorVideo;
    private AudioSource audioVideo;
    private RenderTexture texturaVideo;
    private TMP_FontAsset fuenteMenuMediana;
    private TMP_FontAsset fuenteThriller;

    private bool enSecuenciaPrologo;
    private bool solicitarAvancePaso;
    private bool solicitarSaltarVideo;
    private bool videoTerminadoEvento;
    private bool errorVideoEvento;

    public static StartMenuUI CrearEnCanvas(Transform canvasTransform)
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject menuObj = new GameObject("Pantalla_Inicio_Noir", typeof(RectTransform));
        menuObj.transform.SetParent(canvasTransform, false);

        StartMenuUI menu = menuObj.AddComponent<StartMenuUI>();
        menu.ConstruirMenu();
        return menu;
    }

    private void Awake()
    {
        ConstruirMenu();
    }

    // Fuente de grosor MEDIANO y muy legible exclusiva para la primera pantalla de Inicio
    private TMP_FontAsset ObtenerFuenteMenuInicioMediana()
    {
        if (fuenteMenuMediana != null)
            return fuenteMenuMediana;

        Font ttfMediana = Resources.Load<Font>("Fonts/ThrillerMenuMedium");
        if (ttfMediana != null)
        {
            fuenteMenuMediana = TMP_FontAsset.CreateFontAsset(ttfMediana);
            if (fuenteMenuMediana != null && fuenteMenuMediana.material != null)
            {
                // Grosor mediano equilibrado (ni muy grueso ni muy delgado) para máxima lectura en el menú inicial
                fuenteMenuMediana.material.SetFloat(ShaderUtilities.ID_FaceDilate, -0.02f);
                return fuenteMenuMediana;
            }
        }

        string[] candidatas = { "Courier New Bold", "Bahnschrift", "Consolas" };
        Font osFont = Font.CreateDynamicFontFromOSFont(candidatas, 36);
        if (osFont != null)
        {
            fuenteMenuMediana = TMP_FontAsset.CreateFontAsset(osFont);
            if (fuenteMenuMediana != null)
                return fuenteMenuMediana;
        }

        return TMP_Settings.defaultFontAsset;
    }

    // Fuente más delgada exclusiva para las letras narrativas del prólogo
    private TMP_FontAsset ObtenerFuenteImprentaThriller()
    {
        if (fuenteThriller != null)
            return fuenteThriller;

        // 1. Cargar la fuente de imprenta policial/thriller delgada incluida en Assets/Resources/Fonts/ThrillerTypewriter.ttf (Courier New Regular)
        Font ttfProyecto = Resources.Load<Font>("Fonts/ThrillerTypewriter");
        if (ttfProyecto != null)
        {
            fuenteThriller = TMP_FontAsset.CreateFontAsset(ttfProyecto);
            if (fuenteThriller != null)
            {
                AplicarTrazoDelgado(fuenteThriller);
                return fuenteThriller;
            }
        }

        // 2. Respaldo directo desde fuentes del sistema (Courier New Regular = trazo fino de máquina de escribir)
        string[] candidatas = { "Courier New", "Consolas", "Georgia" };
        Font osFont = Font.CreateDynamicFontFromOSFont(candidatas, 36);
        if (osFont != null)
        {
            fuenteThriller = TMP_FontAsset.CreateFontAsset(osFont);
            if (fuenteThriller != null)
            {
                AplicarTrazoDelgado(fuenteThriller);
                return fuenteThriller;
            }
        }

        return TMP_Settings.defaultFontAsset;
    }

    private static void AplicarTrazoDelgado(TMP_FontAsset fontAsset)
    {
        if (fontAsset != null && fontAsset.material != null)
        {
            // Adelgazar sutilmente el borde SDF para que la letra de máquina de escribir se vea fina, limpia y afilada
            fontAsset.material.SetFloat(ShaderUtilities.ID_FaceDilate, -0.08f);
        }
    }

    private void ConstruirMenu()
    {
        EstaEnMenuInicio = true;
        enSecuenciaPrologo = false;
        solicitarAvancePaso = false;
        solicitarSaltarVideo = false;

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        TMP_FontAsset fontMenu = ObtenerFuenteMenuInicioMediana();
        TMP_FontAsset fontPrologoDelgada = ObtenerFuenteImprentaThriller();

        RectTransform rect = GetComponent<RectTransform>();
        if (rect == null)
            rect = gameObject.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image fondo = gameObject.GetComponent<Image>();
        if (fondo == null)
            fondo = gameObject.AddComponent<Image>();
        fondo.color = new Color(0.01f, 0.01f, 0.015f, 1f);

        grupoCanvas = gameObject.GetComponent<CanvasGroup>();
        if (grupoCanvas == null)
            grupoCanvas = gameObject.AddComponent<CanvasGroup>();
        grupoCanvas.alpha = 1f;

        // VideoPlayer y AudioSource en el objeto raíz siempre activo
        audioVideo = gameObject.GetComponent<AudioSource>();
        if (audioVideo == null)
            audioVideo = gameObject.AddComponent<AudioSource>();
        audioVideo.playOnAwake = false;
        audioVideo.spatialBlend = 0f;
        audioVideo.volume = 1f;

        reproductorVideo = gameObject.GetComponent<VideoPlayer>();
        if (reproductorVideo == null)
            reproductorVideo = gameObject.AddComponent<VideoPlayer>();
        reproductorVideo.playOnAwake = false;
        reproductorVideo.isLooping = false;
        reproductorVideo.waitForFirstFrame = true;
        reproductorVideo.skipOnDrop = false; // No saltar frames para que el video de 10s se vea íntegro y fluido
        reproductorVideo.renderMode = VideoRenderMode.RenderTexture;
        reproductorVideo.aspectRatio = VideoAspectRatio.FitInside; // Encajar el 100% del video sin recortar bordes
        reproductorVideo.audioOutputMode = VideoAudioOutputMode.AudioSource;
        reproductorVideo.EnableAudioTrack(0, true);
        reproductorVideo.SetTargetAudioSource(0, audioVideo);
        reproductorVideo.loopPointReached -= AlTerminarVideo;
        reproductorVideo.loopPointReached += AlTerminarVideo;
        reproductorVideo.errorReceived -= AlFallarVideo;
        reproductorVideo.errorReceived += AlFallarVideo;

        // Imagen de fondo atmosférica atenuada en el menú de inicio
        Texture2D texFondo = CargarImagenFondoMenu();
        if (texFondo != null)
        {
            fondoMenuArte = new GameObject("Fondo_Arte_Menu", typeof(RectTransform));
            fondoMenuArte.transform.SetParent(transform, false);
            RectTransform rArt = fondoMenuArte.GetComponent<RectTransform>();
            rArt.anchorMin = Vector2.zero;
            rArt.anchorMax = Vector2.one;
            rArt.offsetMin = Vector2.zero;
            rArt.offsetMax = Vector2.zero;

            RawImage rawArt = fondoMenuArte.AddComponent<RawImage>();
            rawArt.texture = texFondo;
            rawArt.color = new Color(0.40f, 0.42f, 0.48f, 0.35f);
            rawArt.raycastTarget = false;
        }

        // Tarjeta central del menú
        marcoCentral = new GameObject("Marco_Central", typeof(RectTransform));
        marcoCentral.transform.SetParent(transform, false);
        RectTransform rMarco = marcoCentral.GetComponent<RectTransform>();
        rMarco.anchorMin = new Vector2(0.5f, 0.5f);
        rMarco.anchorMax = new Vector2(0.5f, 0.5f);
        rMarco.sizeDelta = new Vector2(900f, 540f);
        Image imgMarco = marcoCentral.AddComponent<Image>();
        imgMarco.color = new Color(0.03f, 0.035f, 0.055f, 0.94f);

        GameObject linea = new GameObject("Linea_Noir", typeof(RectTransform));
        linea.transform.SetParent(marcoCentral.transform, false);
        RectTransform rLin = linea.GetComponent<RectTransform>();
        rLin.anchorMin = new Vector2(0f, 1f);
        rLin.anchorMax = new Vector2(1f, 1f);
        rLin.pivot = new Vector2(0.5f, 1f);
        rLin.sizeDelta = new Vector2(0f, 6f);
        Image imgLin = linea.AddComponent<Image>();
        imgLin.color = new Color(0.82f, 0.12f, 0.14f, 1f);

        // Título principal con tipografía thriller de imprenta
        TMP_Text txtTit = CrearTexto(marcoCentral.transform, "Titulo", "ARTUR: LAST BLOOD", new Vector2(0f, 165f), new Vector2(840f, 70f), 48f, new Color(0.95f, 0.78f, 0.28f, 1f), FontStyles.Bold, fontMenu);
        txtTit.characterSpacing = 4f;

        TMP_Text txtSub = CrearTexto(marcoCentral.transform, "Subtitulo", "EXPEDIENTE CRIMINAL · VENGANZA", new Vector2(0f, 112f), new Vector2(780f, 36f), 19f, new Color(0.85f, 0.30f, 0.30f, 0.95f), FontStyles.Bold, fontMenu);
        txtSub.characterSpacing = 3f;

        CrearTexto(
            marcoCentral.transform,
            "Sinopsis",
            "22:00 PM. La deuda de sangre ha llegado a la puerta de Artur Jones.\nPulsa iniciar para conocer la historia y comenzar la cacería.",
            new Vector2(0f, 35f),
            new Vector2(780f, 78f),
            18f,
            new Color(0.88f, 0.88f, 0.88f, 0.95f),
            FontStyles.Normal,
            fontMenu
        );

        CrearBoton(marcoCentral.transform, "Btn_Iniciar", "INICIAR HISTORIA  [ENTER]", new Vector2(0f, -65f), new Color(0.72f, 0.12f, 0.14f, 1f), IniciarJuego, fontMenu);
        CrearBoton(marcoCentral.transform, "Btn_Controles", "VER CONTROLES E INSTRUCCIONES", new Vector2(0f, -135f), new Color(0.14f, 0.20f, 0.30f, 1f), AlternarControles, fontMenu);

        // Botón discreto de Salir arriba a la derecha de la tarjeta para cerrar cómodamente el .EXE en PC
        GameObject btnSalirObj = new GameObject("Btn_SalirExe", typeof(RectTransform));
        btnSalirObj.transform.SetParent(marcoCentral.transform, false);
        RectTransform rSalir = btnSalirObj.GetComponent<RectTransform>();
        rSalir.anchorMin = new Vector2(1f, 1f);
        rSalir.anchorMax = new Vector2(1f, 1f);
        rSalir.pivot = new Vector2(1f, 1f);
        rSalir.anchoredPosition = new Vector2(-18f, -18f);
        rSalir.sizeDelta = new Vector2(130f, 34f);
        Image imgSalir = btnSalirObj.AddComponent<Image>();
        imgSalir.color = new Color(0.16f, 0.10f, 0.12f, 0.92f);
        Button btnSalir = btnSalirObj.AddComponent<Button>();
        btnSalir.targetGraphic = imgSalir;
        btnSalir.onClick.AddListener(SalirDelJuego);
        CrearTexto(btnSalirObj.transform, "Txt_Salir", "SALIR [ESC]", Vector2.zero, new Vector2(124f, 30f), 13.5f, new Color(0.92f, 0.78f, 0.78f, 0.95f), FontStyles.Bold, fontMenu);

        panelControles = new GameObject("Panel_Controles", typeof(RectTransform));
        panelControles.transform.SetParent(marcoCentral.transform, false);
        RectTransform rCtrl = panelControles.GetComponent<RectTransform>();
        rCtrl.anchoredPosition = new Vector2(0f, -215f);
        rCtrl.sizeDelta = new Vector2(840f, 80f);
        TMP_Text txtCtrl = panelControles.AddComponent<TextMeshProUGUI>();
        if (fontMenu != null)
            txtCtrl.font = fontMenu;
        txtCtrl.text = "<b>WASD</b>: Moverse | <b>SHIFT</b>: Esquivar | <b>E</b>: Pistas y Puertas\n<b>F / R</b>: Pistola 9mm / Recargar | <b>Q</b>: Botiquín | <b>J / B</b>: Diario y Hilos Rojos";
        txtCtrl.fontSize = 16f;
        txtCtrl.color = new Color(0.98f, 0.88f, 0.48f, 1f);
        txtCtrl.alignment = TextAlignmentOptions.Center;

        ConstruirCapasPrologo(fontPrologoDelgada);
    }

    private void AlTerminarVideo(VideoPlayer vp)
    {
        videoTerminadoEvento = true;
    }

    private void AlFallarVideo(VideoPlayer vp, string mensaje)
    {
        Debug.LogWarning("[PROLOGO VIDEO] Aviso del reproductor: " + mensaje);
        errorVideoEvento = true;
    }

    private void SalirDelJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private Texture2D CargarImagenFondoMenu()
    {
        string[] rutas =
        {
            Path.Combine(Application.streamingAssetsPath, "Cutscenes/Cinematica1_POV_PelucheYNota.jpg"),
            Path.Combine(Application.dataPath, "Resources/Cutscenes/Cinematica1_POV_PelucheYNota.jpg")
        };
        foreach (string ruta in rutas)
        {
            if (File.Exists(ruta))
            {
                byte[] bytes = File.ReadAllBytes(ruta);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (tex.LoadImage(bytes))
                    return tex;
            }
        }
        return Resources.Load<Texture2D>("Cutscenes/Cinematica1_POV_PelucheYNota");
    }

    private void ConstruirCapasPrologo(TMP_FontAsset fontPrologo)
    {
        contenedorPrologo = new GameObject("Contenedor_Prologo_Cinematica", typeof(RectTransform));
        contenedorPrologo.transform.SetParent(transform, false);
        RectTransform rPrologo = contenedorPrologo.GetComponent<RectTransform>();
        rPrologo.anchorMin = Vector2.zero;
        rPrologo.anchorMax = Vector2.one;
        rPrologo.offsetMin = Vector2.zero;
        rPrologo.offsetMax = Vector2.zero;

        Image fondoNegro = contenedorPrologo.AddComponent<Image>();
        fondoNegro.color = Color.black;

        // Marco del video con margen de seguridad (6% a los lados y 9% arriba/abajo)
        // para que el video 1280x720 quepa SIEMPRE 100% entero dentro de cualquier pantalla sin cortarse jamás
        GameObject marcoVideo = new GameObject("Marco_Video_Seguro", typeof(RectTransform));
        marcoVideo.transform.SetParent(contenedorPrologo.transform, false);
        RectTransform rMarcoVid = marcoVideo.GetComponent<RectTransform>();
        rMarcoVid.anchorMin = new Vector2(0.05f, 0.09f);
        rMarcoVid.anchorMax = new Vector2(0.95f, 0.93f);
        rMarcoVid.offsetMin = Vector2.zero;
        rMarcoVid.offsetMax = Vector2.zero;

        GameObject videoObj = new GameObject("Pantalla_Video_Artur1", typeof(RectTransform));
        videoObj.transform.SetParent(marcoVideo.transform, false);
        RectTransform rVid = videoObj.GetComponent<RectTransform>();
        rVid.anchorMin = Vector2.zero;
        rVid.anchorMax = Vector2.one;
        rVid.offsetMin = Vector2.zero;
        rVid.offsetMax = Vector2.zero;

        pantallaVideo = videoObj.AddComponent<RawImage>();
        pantallaVideo.color = new Color(1f, 1f, 1f, 0f);
        pantallaVideo.raycastTarget = false;

        ajusteAspectoVideo = videoObj.AddComponent<AspectRatioFitter>();
        ajusteAspectoVideo.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        ajusteAspectoVideo.aspectRatio = 1280f / 720f;

        // Barras letterbox (se ocultan automáticamente mientras corre el video para no tapar nada)
        barraSup = CrearBarraLetterbox(contenedorPrologo.transform, "Barra_Sup", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), 48f);
        barraInf = CrearBarraLetterbox(contenedorPrologo.transform, "Barra_Inf", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), 48f);

        // Texto narrativo central con letra de imprenta thriller de trazo fino (FontStyles.Normal)
        textoNarrativoPrologo = CrearTexto(
            contenedorPrologo.transform,
            "Texto_Narrativo_Prologo",
            "",
            new Vector2(0f, 30f),
            new Vector2(1300f, 520f),
            29f,
            new Color(0.93f, 0.91f, 0.87f, 1f),
            FontStyles.Normal,
            fontPrologo
        );
        textoNarrativoPrologo.characterSpacing = 2.6f;
        textoNarrativoPrologo.lineSpacing = 18f;

        // Caja inferior SIEMPRE VISIBLE anclada a la parte baja de la pantalla (nunca se sale de bordes)
        cajaAvisoContinuar = new GameObject("Caja_Aviso_Continuar", typeof(RectTransform));
        cajaAvisoContinuar.transform.SetParent(contenedorPrologo.transform, false);
        RectTransform rCaja = cajaAvisoContinuar.GetComponent<RectTransform>();
        rCaja.anchorMin = new Vector2(0.5f, 0f);
        rCaja.anchorMax = new Vector2(0.5f, 0f);
        rCaja.pivot = new Vector2(0.5f, 0f);
        rCaja.anchoredPosition = new Vector2(0f, 64f);
        rCaja.sizeDelta = new Vector2(880f, 48f);

        Image imgCaja = cajaAvisoContinuar.AddComponent<Image>();
        imgCaja.color = new Color(0.08f, 0.02f, 0.03f, 0.88f);
        imgCaja.raycastTarget = false;

        textoAyudaSaltar = CrearTexto(
            cajaAvisoContinuar.transform,
            "Texto_Ayuda_Avanzar",
            "► Pulsa [ENTER] o haz [CLIC] para continuar ◄",
            Vector2.zero,
            new Vector2(850f, 44f),
            19f,
            new Color(1f, 0.84f, 0.32f, 1f),
            FontStyles.Normal,
            fontPrologo
        );
        textoAyudaSaltar.characterSpacing = 1.8f;

        contenedorPrologo.SetActive(false);
    }

    private GameObject CrearBarraLetterbox(Transform padre, string nombre, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, float alto)
    {
        GameObject barra = new GameObject(nombre, typeof(RectTransform));
        barra.transform.SetParent(padre, false);
        RectTransform r = barra.GetComponent<RectTransform>();
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.pivot = pivot;
        r.anchoredPosition = Vector2.zero;
        r.sizeDelta = new Vector2(0f, alto);
        Image img = barra.AddComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = false;
        return barra;
    }

    private TMP_Text CrearTexto(Transform padre, string nombre, string contenido, Vector2 pos, Vector2 tam, float fontSize, Color color, FontStyles estilo, TMP_FontAsset fuente)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = tam;
        TMP_Text t = go.AddComponent<TextMeshProUGUI>();
        if (fuente != null)
            t.font = fuente;
        t.text = contenido;
        t.fontSize = fontSize;
        t.color = color;
        t.fontStyle = estilo;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.raycastTarget = false;
        return t;
    }

    private void CrearBoton(Transform padre, string nombre, string texto, Vector2 pos, Color colorFondo, UnityEngine.Events.UnityAction accion, TMP_FontAsset fuente)
    {
        GameObject btnObj = new GameObject(nombre, typeof(RectTransform));
        btnObj.transform.SetParent(padre, false);
        RectTransform r = btnObj.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(460f, 52f);

        Image img = btnObj.AddComponent<Image>();
        img.color = colorFondo;

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(accion);

        CrearTexto(btnObj.transform, "Texto", texto, Vector2.zero, new Vector2(440f, 46f), 19f, Color.white, FontStyles.Bold, fuente);
    }

    private void AlternarControles()
    {
        ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
        if (panelControles != null)
            panelControles.SetActive(!panelControles.activeSelf);
    }

    private void Update()
    {
        if (!EstaEnMenuInicio)
            return;

        if (!enSecuenciaPrologo)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                IniciarJuego();
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                SalirDelJuego();
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                solicitarAvancePaso = true;
            }
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                solicitarSaltarVideo = true;
            }
        }
    }

    public void IniciarJuego()
    {
        if (enSecuenciaPrologo)
            return;

        enSecuenciaPrologo = true;
        // Silencio total de fondo (cero truenos ni lluvia con ruido mientras se leen las letras)
        ProceduralAudioManager.AsegurarInstancia().SilenciarAmbienteTemporal(true);
        StartCoroutine(CorrutinaSecuenciaPrologoCompleta());
    }

    private bool ConfigurarFuenteVideo()
    {
        if (reproductorVideo == null)
            return false;

        // Resolución nativa exacta de Artur1.mp4 (1280 x 720) para que no recorte ni estire un solo píxel
        if (texturaVideo == null)
        {
            texturaVideo = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32);
            texturaVideo.Create();
        }
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = texturaVideo;
        GL.Clear(true, true, Color.black);
        RenderTexture.active = prev;

        reproductorVideo.targetTexture = texturaVideo;
        reproductorVideo.aspectRatio = VideoAspectRatio.FitInside;
        if (pantallaVideo != null)
            pantallaVideo.texture = texturaVideo;

        string rutaStreaming = Path.Combine(Application.streamingAssetsPath, "Artur1.mp4");
        if (File.Exists(rutaStreaming))
        {
            reproductorVideo.source = VideoSource.Url;
            reproductorVideo.url = Path.GetFullPath(rutaStreaming).Replace("\\", "/");
            return true;
        }

        string rutaResources = Path.Combine(Application.dataPath, "Resources/Cutscenes/Artur1.mp4");
        if (File.Exists(rutaResources))
        {
            reproductorVideo.source = VideoSource.Url;
            reproductorVideo.url = Path.GetFullPath(rutaResources).Replace("\\", "/");
            return true;
        }

        VideoClip clipImportado = Resources.Load<VideoClip>("Cutscenes/Artur1");
        if (clipImportado != null)
        {
            reproductorVideo.source = VideoSource.VideoClip;
            reproductorVideo.clip = clipImportado;
            return true;
        }

        return false;
    }

    private IEnumerator CorrutinaSecuenciaPrologoCompleta()
    {
        if (marcoCentral != null)
            marcoCentral.SetActive(false);
        if (fondoMenuArte != null)
            fondoMenuArte.SetActive(false);
        if (contenedorPrologo != null)
            contenedorPrologo.SetActive(true);

        yield return new WaitForSecondsRealtime(0.35f);
        solicitarAvancePaso = false;

        // Pre-cargar Artur1.mp4 mientras se lee la introducción
        videoTerminadoEvento = false;
        errorVideoEvento = false;
        bool tieneVideo = ConfigurarFuenteVideo();
        if (tieneVideo)
        {
            reproductorVideo.Prepare();
        }

        // =====================================================================
        // 1. INTRODUCCIÓN SOBRE ARTUR JONES Y SU HIJA MILA (ESPERA A ENTER / CLIC)
        // =====================================================================
        yield return StartCoroutine(MostrarTarjetaTextoPrologo(
            "ARCHIVO CONFIDENCIAL — 22:00 PM\n\n" +
            "Durante años, <color=#FFD54F>ARTUR JONES</color> fue el ejecutor más letal y temido de <color=#E53935>La Organización</color>.\n\n" +
            "Cuando nació su hija <color=#81D4FA>Mila</color>, Artur rompió sus cadenas, enterró los secretos de la mafia y juró no volver a derramar sangre.\n\n" +
            "Ella era su única razón para seguir vivo.",
            0.052f
        ));

        // =====================================================================
        // 2. PUENTE DRAMÁTICO ANTES DEL VIDEO: "Pero un día..."
        // =====================================================================
        yield return StartCoroutine(MostrarTarjetaTextoPrologo(
            "<size=44><color=#E53935>PERO UN DÍA...</color></size>\n\n" +
            "El pasado derribó su puerta para cobrar la deuda con lo que él más amaba.",
            0.062f
        ));

        // =====================================================================
        // 3. REPRODUCCIÓN COMPLETA DE ARTUR1.MP4 (10 SEGUNDOS ÍNTEGROS, 1280x720)
        // =====================================================================
        if (textoNarrativoPrologo != null)
            textoNarrativoPrologo.text = "";

        if (barraSup != null) barraSup.SetActive(false);
        if (barraInf != null) barraInf.SetActive(false);

        if (cajaAvisoContinuar != null)
        {
            RectTransform rCaja = cajaAvisoContinuar.GetComponent<RectTransform>();
            if (rCaja != null)
                rCaja.anchoredPosition = new Vector2(0f, 14f);
        }
        if (textoAyudaSaltar != null)
        {
            textoAyudaSaltar.fontSize = 15f;
            textoAyudaSaltar.color = new Color(0.65f, 0.68f, 0.72f, 0.65f);
            textoAyudaSaltar.text = "[TAB] Saltar cinemática";
        }

        if (tieneVideo && reproductorVideo != null)
        {
            // Cortar la música del prólogo mientras corre el video para escuchar únicamente el audio de Artur1.mp4
            ProceduralAudioManager.AsegurarInstancia().PausarMusicaPorVideo(true);

            float esperaPrep = 0f;
            while (!reproductorVideo.isPrepared && !errorVideoEvento && esperaPrep < 6.0f)
            {
                esperaPrep += Time.unscaledDeltaTime;
                yield return null;
            }

            if (reproductorVideo.isPrepared && !errorVideoEvento)
            {
                uint vw = reproductorVideo.width > 0 ? reproductorVideo.width : 1280;
                uint vh = reproductorVideo.height > 0 ? reproductorVideo.height : 720;

                if (texturaVideo.width != (int)vw || texturaVideo.height != (int)vh)
                {
                    reproductorVideo.targetTexture = null;
                    texturaVideo.Release();
                    Destroy(texturaVideo);
                    texturaVideo = new RenderTexture((int)vw, (int)vh, 0, RenderTextureFormat.ARGB32);
                    texturaVideo.Create();
                    reproductorVideo.targetTexture = texturaVideo;
                    pantallaVideo.texture = texturaVideo;
                }

                if (ajusteAspectoVideo != null && vh > 0)
                    ajusteAspectoVideo.aspectRatio = (float)vw / (float)vh;

                pantallaVideo.gameObject.SetActive(true);
                pantallaVideo.color = Color.white;
                videoTerminadoEvento = false;
                solicitarSaltarVideo = false;

                reproductorVideo.Play();

                // Esperar a que arranque el frame 0 real
                float esperaArranque = 0f;
                while ((!reproductorVideo.isPlaying || reproductorVideo.frame < 0) && !errorVideoEvento && esperaArranque < 3.0f)
                {
                    esperaArranque += Time.unscaledDeltaTime;
                    yield return null;
                }

                // Reproducir los ~10 segundos COMPLETOS hasta loopPointReached (el clic o Enter NO corta el video por accidente)
                double duracionReal = reproductorVideo.length > 1.0 ? reproductorVideo.length : 10.5;
                float tiempoReproducido = 0f;

                while (!videoTerminadoEvento && !errorVideoEvento && tiempoReproducido < (float)duracionReal + 2.0f && !solicitarSaltarVideo)
                {
                    tiempoReproducido += Time.unscaledDeltaTime;
                    yield return null;
                }

                // Mantener 0.45s el fotograma final para que no corte de golpe
                if (!solicitarSaltarVideo)
                    yield return new WaitForSecondsRealtime(0.45f);

                reproductorVideo.Stop();
            }

            float tFadeVid = 0f;
            while (tFadeVid < 0.45f)
            {
                tFadeVid += Time.unscaledDeltaTime;
                pantallaVideo.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01(tFadeVid / 0.45f));
                yield return null;
            }
            pantallaVideo.color = new Color(1f, 1f, 1f, 0f);
            ProceduralAudioManager.AsegurarInstancia().PausarMusicaPorVideo(false);
        }

        // Restaurar barras y posición del botón continuar para la última pantalla de texto
        if (barraSup != null) barraSup.SetActive(true);
        if (barraInf != null) barraInf.SetActive(true);
        if (cajaAvisoContinuar != null)
        {
            RectTransform rCaja = cajaAvisoContinuar.GetComponent<RectTransform>();
            if (rCaja != null)
                rCaja.anchoredPosition = new Vector2(0f, 64f);
        }
        if (textoAyudaSaltar != null)
        {
            textoAyudaSaltar.fontSize = 20f;
        }

        // =====================================================================
        // 4. CIERRE ANTES DE EMPEZAR EN LA CALLE ("Y Artur no piensa dejarlo así.")
        // =====================================================================
        yield return StartCoroutine(MostrarTarjetaTextoPrologo(
            "<size=38>Y ARTUR NO PIENSA DEJARLO ASÍ.</size>\n\n" +
            "<color=#E53935>No habrá perdón. No habrá piedad.\nNo va a parar hasta encontrarlos y matar a TODOS los que le hicieron esto a Mila.</color>",
            0.052f,
            true
        ));

        // =====================================================================
        // 5. FUNDIDO DIRECTO A LA CALLE DONDE EMPIEZA EL JUEGO
        // =====================================================================
        EstaEnMenuInicio = false;
        ProceduralAudioManager.AsegurarInstancia().AjustarAmbienteExterior(true);

        float t = 0f;
        while (t < 0.70f)
        {
            t += Time.unscaledDeltaTime;
            if (grupoCanvas != null)
                grupoCanvas.alpha = 1f - Mathf.Clamp01(t / 0.70f);
            yield return null;
        }

        if (texturaVideo != null)
        {
            reproductorVideo.targetTexture = null;
            texturaVideo.Release();
            Destroy(texturaVideo);
            texturaVideo = null;
        }

        gameObject.SetActive(false);
    }

    private IEnumerator MostrarTarjetaTextoPrologo(string textoCompleto, float velocidadLetra, bool esUltimaTarjeta = false)
    {
        if (textoNarrativoPrologo == null)
            yield break;

        solicitarAvancePaso = false;
        textoNarrativoPrologo.alpha = 1f;
        textoNarrativoPrologo.text = textoCompleto;
        textoNarrativoPrologo.maxVisibleCharacters = 0;
        textoNarrativoPrologo.ForceMeshUpdate();

        if (textoAyudaSaltar != null)
        {
            textoAyudaSaltar.color = new Color(0.82f, 0.82f, 0.85f, 0.85f);
            textoAyudaSaltar.text = "Pulsa [ENTER] o haz [CLIC] para mostrar todo el texto";
        }

        int totalCaracteres = textoNarrativoPrologo.textInfo.characterCount;
        if (totalCaracteres <= 0)
            totalCaracteres = textoCompleto.Length;

        ProceduralAudioManager audio = ProceduralAudioManager.AsegurarInstancia();

        for (int i = 1; i <= totalCaracteres; i++)
        {
            if (solicitarAvancePaso)
            {
                textoNarrativoPrologo.maxVisibleCharacters = 99999;
                solicitarAvancePaso = false;
                yield return new WaitForSecondsRealtime(0.25f);
                solicitarAvancePaso = false;
                break;
            }

            textoNarrativoPrologo.maxVisibleCharacters = i;

            char cActual = (i - 1 < textoNarrativoPrologo.textInfo.characterCount)
                ? textoNarrativoPrologo.textInfo.characterInfo[i - 1].character
                : ' ';

            // Sonido nítido de teclado/imprenta en cada letra visible (no en espacios en blanco)
            if (!char.IsWhiteSpace(cActual) && audio != null)
                audio.ReproducirTecla();

            float esperaChar = velocidadLetra;
            if (cActual == '.' || cActual == '\n')
                esperaChar += 0.24f;
            else if (cActual == ',')
                esperaChar += 0.12f;

            yield return new WaitForSecondsRealtime(esperaChar);
        }

        textoNarrativoPrologo.maxVisibleCharacters = 99999;
        solicitarAvancePaso = false;

        string mensajeContinuar = esUltimaTarjeta
            ? "► Pulsa [ENTER] o haz [CLIC] para salir a la calle ◄"
            : "► Pulsa [ENTER] o haz [CLIC] para continuar ◄";

        if (textoAyudaSaltar != null)
            textoAyudaSaltar.text = mensajeContinuar;

        // Esperar hasta que el jugador pulse ENTER, ESPACIO o haga CLIC (parpadeando el aviso abajo para que sea 100% claro)
        float pulso = 0f;
        while (!solicitarAvancePaso)
        {
            pulso += Time.unscaledDeltaTime * 3.5f;
            if (textoAyudaSaltar != null)
            {
                float brillo = 0.65f + 0.35f * Mathf.Sin(pulso);
                textoAyudaSaltar.color = new Color(1f, 0.84f, 0.30f, brillo);
            }
            yield return null;
        }
        solicitarAvancePaso = false;

        // Sonido sutil de pasar página al confirmar
        if (audio != null)
            audio.ReproducirDiario();

        float tFade = 0f;
        while (tFade < 0.32f)
        {
            tFade += Time.unscaledDeltaTime;
            textoNarrativoPrologo.alpha = 1f - Mathf.Clamp01(tFade / 0.32f);
            yield return null;
        }
        textoNarrativoPrologo.text = "";
        textoNarrativoPrologo.alpha = 1f;
    }
}
