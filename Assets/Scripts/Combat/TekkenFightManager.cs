using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sistema de combate 1vs1 en vista lateral estilo Tekken.
// Los luchadores son esqueletos articulados (hombro, codo, cadera, rodilla y tobillo) con cinemática inversa en las
// piernas, poses con anticipación / impacto / recuperación, reacción física a los golpes, hit-stop, cámara lenta en el
// K.O., zoom dramático y un Artur Jones de aspecto intimidante (gabardina de cuero, fedora, cicatriz y nudilleras).
public class TekkenFightManager : MonoBehaviour
{
    public static TekkenFightManager Instancia { get; private set; }
    public static bool EstaEnPelea { get; private set; }

    private enum EstadoLuchador
    {
        Idle,
        Caminando,
        Bloqueando,
        Esquivando,
        AtacandoPuno,
        AtacandoPatada,
        AtacandoEspecial,
        Aturdido,
        KO
    }

    // Pose del esqueleto (mirando a la derecha).
    // torso / cabeza: positivo = inclinarse hacia delante. Brazos: 0 = colgando, 90 = hacia delante, 180 = hacia arriba.
    // pieDel / pieTras: objetivo del tobillo para la cinemática inversa (y = 12 es apoyado en el suelo).
    private struct Pose
    {
        public float caderaX, caderaY, torso, cabeza;
        public float hombroDel, codoDel, hombroTras, codoTras;
        public Vector2 pieDel, pieTras;

        public static Pose Crear(float cx, float cy, float torso, float cabeza, float hD, float cD, float hT, float cT, float pDx, float pDy, float pTx, float pTy)
        {
            Pose p;
            p.caderaX = cx;
            p.caderaY = cy;
            p.torso = torso;
            p.cabeza = cabeza;
            p.hombroDel = hD;
            p.codoDel = cD;
            p.hombroTras = hT;
            p.codoTras = cT;
            p.pieDel = new Vector2(pDx, pDy);
            p.pieTras = new Vector2(pTx, pTy);
            return p;
        }

        public static Pose Mezclar(Pose a, Pose b, float t)
        {
            Pose r;
            r.caderaX = Mathf.Lerp(a.caderaX, b.caderaX, t);
            r.caderaY = Mathf.Lerp(a.caderaY, b.caderaY, t);
            r.torso = Mathf.Lerp(a.torso, b.torso, t);
            r.cabeza = Mathf.Lerp(a.cabeza, b.cabeza, t);
            r.hombroDel = Mathf.Lerp(a.hombroDel, b.hombroDel, t);
            r.codoDel = Mathf.Lerp(a.codoDel, b.codoDel, t);
            r.hombroTras = Mathf.Lerp(a.hombroTras, b.hombroTras, t);
            r.codoTras = Mathf.Lerp(a.codoTras, b.codoTras, t);
            r.pieDel = Vector2.Lerp(a.pieDel, b.pieDel, t);
            r.pieTras = Vector2.Lerp(a.pieTras, b.pieTras, t);
            return r;
        }
    }

    private class BancoSpritesHoja
    {
        public Sprite[] idle;
        public Sprite[] avanzar;
        public Sprite[] retroceder;
        public Sprite[] puno;
        public Sprite[] patada;
        public Sprite[] bloqueo;
        public Sprite[] dano;
        public Sprite[] ko;
        public float escalaPx = 2.4f;
    }

    private static BancoSpritesHoja bancoArturCache;
    private static BancoSpritesHoja bancoEnemigo1Cache;
    private static BancoSpritesHoja bancoEnemigo2Cache;
    private static readonly System.Collections.Generic.Dictionary<string, BancoSpritesHoja> bancos6x2Cache = new System.Collections.Generic.Dictionary<string, BancoSpritesHoja>();

    private class Luchador
    {
        public bool esArtur;
        public RectTransform raiz;   // Espejo horizontal (scale.x = dirección)
        public RectTransform cuerpo; // Rotación de caída en el K.O.
        public RectTransform sombra, aura, faldon, torso, cabeza, rectEscudo;
        public RectTransform brazoDel, antebrazoDel, brazoTras, antebrazoTras;
        public RectTransform musloDel, espinillaDel, pieDel, musloTras, espinillaTras, pieTras;
        public RectTransform rectSpriteHoja;
        public Image imgSpriteHoja;
        public BancoSpritesHoja bancoSprites;
        public Image imgAura, escudo;
        public readonly List<Image> partes = new List<Image>();
        public readonly List<Color> tintes = new List<Color>();

        public float posX, posXAnterior, velocidadX;
        public int dir;
        public float vidaMaxima, vidaActual, vidaDiferida, furia;
        public EstadoLuchador estado = EstadoLuchador.Idle;
        public float tiempoEstado, duracionEstado, momentoImpacto;
        public bool golpeYaAplicado;
        public Pose pose;
        public bool poseIniciada;
        public float retroceso, flashGolpe, tiempoKO, anguloFaldon, faseCaminar;
    }

    private delegate Color Pintor(float x, float y);

    private static readonly Vector2 Centro = new Vector2(0.5f, 0.5f);
    private const float LongMuslo = 79f;
    private const float LongEspinilla = 77f;
    private const float SueloY = -285f;
    private const float EscalaLuchador = 1.15f;
    private const float SeparacionMinima = 135f;

    // Referencias UI de la Arena
    private GameObject panelArena;
    private RectTransform contenedorEscenario;
    private Image destelloImpactoPantalla;
    private Image rellenoVidaArtur;
    private Image rellenoDiferidoArtur;
    private Image rellenoFuriaArtur;
    private TMP_Text textoFuriaArtur;
    private Image rellenoVidaEnemigo;
    private Image rellenoDiferidoEnemigo;
    private TMP_Text textoNombreEnemigo;
    private TMP_Text textoReloj;
    private TMP_Text textoAnuncioCentral;
    private TMP_Text textoCombo;
    private GameObject panelDerrota;
    private GameObject marcoRetratoRival;
    private Image imgRetratoRival;

    // Luchadores y estado del encuentro
    private Luchador artur;
    private Luchador rival;
    private EnemySimple enemigoMundoActual;

    private float tiempoRestante = 60f;
    private bool combateActivo = false;
    private int contadorComboArtur = 0;
    private float temporizadorCombo = 0f;
    private float temporizadorIA = 0.35f;
    private int golpesComboPendientesIA = 0;
    private int golpesSeguidosRecibidosRival = 0;
    private bool rivalEnFuria = false;
    private bool esRivalElite = false;
    private bool esRivalVibora = false;
    private bool esRivalKrov = false;
    private bool blindajeKrovActivo = false;
    private bool fintaPendienteVibora = false;
    private float temporizadorVulnerableRival = 0f;
    private float dirDashRival = -1f;
    private float intensidadShake = 0f;
    private float hitStop = 0f;
    private float factorTiempo = 1f;
    private float temporizadorZoom = 0f;

    public static TekkenFightManager AsegurarInstancia()
    {
        if (Instancia != null)
            return Instancia;

        TekkenFightManager existente = FindAnyObjectByType<TekkenFightManager>();
        if (existente != null)
        {
            Instancia = existente;
            return Instancia;
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return null;

        GameObject go = new GameObject("Tekken_Arena_Manager", typeof(RectTransform));
        go.transform.SetParent(canvas.transform, false);
        Instancia = go.AddComponent<TekkenFightManager>();
        Instancia.ConstruirArenaUI();
        return Instancia;
    }

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        // Limpiar cachés estáticos al iniciar Play Mode para recargar siempre las texturas vivas desde disco
        bancoArturCache = null;
        bancoEnemigo1Cache = null;
        bancoEnemigo2Cache = null;

        if (panelArena == null)
            ConstruirArenaUI();
    }

    private void OnEnable()
    {
        if (Instancia == null)
            Instancia = this;
        if (panelArena == null || contenedorEscenario == null)
            ConstruirArenaUI();
    }

    // =========================================================================
    // CONSTRUCCIÓN DE LA ARENA
    // =========================================================================
    private void ConstruirArenaUI()
    {
        // Limpiar cualquier hijo antiguo (evita que tras un Hot-Reload de Unity queden imágenes en blanco sin sprite)
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        bancoArturCache = null;
        bancoEnemigo1Cache = null;
        bancoEnemigo2Cache = null;

        panelArena = gameObject;
        RectTransform rect = GetComponent<RectTransform>();
        if (rect == null)
            rect = gameObject.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image imgBase = gameObject.GetComponent<Image>();
        if (imgBase == null)
            imgBase = gameObject.AddComponent<Image>();
        imgBase.color = new Color(0.02f, 0.02f, 0.04f, 1f);

        // Contenedor del escenario (se sacude y hace zoom)
        GameObject escObj = new GameObject("Escenario_Pelea", typeof(RectTransform));
        escObj.transform.SetParent(transform, false);
        contenedorEscenario = escObj.GetComponent<RectTransform>();
        contenedorEscenario.anchorMin = Vector2.zero;
        contenedorEscenario.anchorMax = Vector2.one;
        contenedorEscenario.offsetMin = Vector2.zero;
        contenedorEscenario.offsetMax = Vector2.zero;

        // Cielo nocturno
        GameObject cieloObj = new GameObject("Fondo_CieloNoir", typeof(RectTransform));
        cieloObj.transform.SetParent(contenedorEscenario, false);
        RectTransform rCielo = cieloObj.GetComponent<RectTransform>();
        rCielo.anchorMin = new Vector2(-0.1f, -0.1f);
        rCielo.anchorMax = new Vector2(1.1f, 1.1f);
        rCielo.offsetMin = Vector2.zero;
        rCielo.offsetMax = Vector2.zero;
        Image fondoCielo = cieloObj.AddComponent<Image>();
        fondoCielo.color = new Color(0.05f, 0.07f, 0.13f, 1f);

        // Siluetas de edificios con neón
        for (int i = -4; i <= 4; i++)
        {
            float altoEdificio = 280f + Mathf.Abs((i * 73) % 180);
            CrearBloqueEscenario(contenedorEscenario, "Edificio_" + i, new Vector2(i * 210f, -40f), new Vector2(185f, altoEdificio), new Color(0.03f, 0.04f, 0.07f, 0.95f));
            CrearBloqueEscenario(contenedorEscenario, "Neon_" + i, new Vector2(i * 210f, 30f), new Vector2(120f, 8f), (i % 2 == 0) ? new Color(0.95f, 0.25f, 0.65f, 0.45f) : new Color(0.20f, 0.65f, 0.95f, 0.45f));
        }

        // Foco de luz cenital sobre el ring
        GameObject foco = CrearBloqueEscenario(contenedorEscenario, "Foco_Ring", new Vector2(0f, -60f), new Vector2(1300f, 620f), new Color(1f, 1f, 1f, 0.10f));
        foco.GetComponent<Image>().sprite = PintarFoco();

        // Suelo
        CrearBloqueEscenario(contenedorEscenario, "Suelo_Arena", new Vector2(0f, -385f), new Vector2(2400f, 330f), new Color(0.07f, 0.08f, 0.11f, 1f));
        CrearBloqueEscenario(contenedorEscenario, "Linea_Ring", new Vector2(0f, -222f), new Vector2(2400f, 5f), new Color(0.95f, 0.75f, 0.25f, 0.55f));
        CrearBloqueEscenario(contenedorEscenario, "Reflejo_Charco", new Vector2(0f, -300f), new Vector2(1400f, 60f), new Color(0.30f, 0.45f, 0.80f, 0.07f));

        // Artur se crea una sola vez; el rival se crea en cada pelea según el enemigo
        artur = CrearLuchador(true, Color.black, 1);

        // Destello de impacto a pantalla completa
        GameObject flashObj = new GameObject("Flash_Impacto", typeof(RectTransform));
        flashObj.transform.SetParent(transform, false);
        RectTransform rFlash = flashObj.GetComponent<RectTransform>();
        rFlash.anchorMin = Vector2.zero;
        rFlash.anchorMax = Vector2.one;
        rFlash.offsetMin = Vector2.zero;
        rFlash.offsetMax = Vector2.zero;
        destelloImpactoPantalla = flashObj.AddComponent<Image>();
        destelloImpactoPantalla.color = new Color(1f, 0.9f, 0.6f, 0f);
        destelloImpactoPantalla.raycastTarget = false;

        ConstruirHUDTekken();
        ConstruirPanelDerrota();

        panelArena.SetActive(false);
        EstaEnPelea = false;
    }

    private void ConstruirHUDTekken()
    {
        GameObject hudTop = new GameObject("HUD_Tekken_Superior", typeof(RectTransform));
        hudTop.transform.SetParent(transform, false);
        RectTransform rTop = hudTop.GetComponent<RectTransform>();
        rTop.anchorMin = new Vector2(0.5f, 1f);
        rTop.anchorMax = new Vector2(0.5f, 1f);
        rTop.pivot = new Vector2(0.5f, 1f);
        rTop.anchoredPosition = new Vector2(0f, -24f);
        rTop.sizeDelta = new Vector2(1600f, 130f);

        GameObject relojFondo = CrearBloqueEscenario(hudTop.transform, "Fondo_Reloj", new Vector2(0f, -42f), new Vector2(110f, 76f), new Color(0.08f, 0.09f, 0.14f, 0.98f));
        textoReloj = CrearTextoUI(relojFondo.transform, "Texto_Reloj", "60", Vector2.zero, new Vector2(100f, 70f), 42f, new Color(1f, 0.85f, 0.28f), TextAlignmentOptions.Center);

        CrearBarraTekken(hudTop.transform, true, new Vector2(-420f, -35f), out rellenoDiferidoArtur, out rellenoVidaArtur);
        CrearTextoUI(hudTop.transform, "Nombre_Artur", "ARTUR JONES", new Vector2(-420f, -2f), new Vector2(680f, 32f), 22f, new Color(0.55f, 0.82f, 1f), TextAlignmentOptions.Left);

        GameObject fondoFuria = CrearBloqueEscenario(hudTop.transform, "Fondo_Furia", new Vector2(-560f, -72f), new Vector2(400f, 18f), new Color(0.06f, 0.08f, 0.12f, 0.95f));
        GameObject relFuria = CrearBloqueEscenario(fondoFuria.transform, "Relleno_Furia", Vector2.zero, new Vector2(394f, 12f), new Color(0.85f, 0.12f, 0.12f, 1f));
        rellenoFuriaArtur = relFuria.GetComponent<Image>();
        ConfigurarBarraHorizontal(rellenoFuriaArtur, true);
        textoFuriaArtur = CrearTextoUI(hudTop.transform, "Texto_Furia", "FURIA: 0%", new Vector2(-560f, -96f), new Vector2(460f, 24f), 14.5f, new Color(1f, 0.70f, 0.70f), TextAlignmentOptions.Left);

        CrearBarraTekken(hudTop.transform, false, new Vector2(420f, -35f), out rellenoDiferidoEnemigo, out rellenoVidaEnemigo);
        textoNombreEnemigo = CrearTextoUI(hudTop.transform, "Nombre_Enemigo", "GUARDIA DE LA ORGANIZACIÓN", new Vector2(420f, -2f), new Vector2(680f, 32f), 22f, new Color(1f, 0.45f, 0.45f), TextAlignmentOptions.Right);

        marcoRetratoRival = CrearBloqueEscenario(hudTop.transform, "Marco_Retrato_Jefe", new Vector2(732f, -92f), new Vector2(108f, 108f), new Color(0.06f, 0.07f, 0.11f, 0.95f));
        GameObject retImgObj = new GameObject("Img_Retrato_Jefe", typeof(RectTransform));
        retImgObj.transform.SetParent(marcoRetratoRival.transform, false);
        RectTransform rRet = retImgObj.GetComponent<RectTransform>();
        rRet.anchorMin = Vector2.zero; rRet.anchorMax = Vector2.one;
        rRet.offsetMin = new Vector2(4f, 4f); rRet.offsetMax = new Vector2(-4f, -4f);
        imgRetratoRival = retImgObj.AddComponent<Image>();
        imgRetratoRival.preserveAspect = true;
        imgRetratoRival.raycastTarget = false;
        marcoRetratoRival.SetActive(false);

        textoCombo = CrearTextoUI(transform, "Texto_Combo", "", new Vector2(-560f, 110f), new Vector2(500f, 90f), 44f, new Color(1f, 0.82f, 0.20f), TextAlignmentOptions.Left);
        textoAnuncioCentral = CrearTextoUI(transform, "Texto_AnuncioCentral", "", new Vector2(0f, 60f), new Vector2(1100f, 180f), 68f, new Color(1f, 0.86f, 0.22f), TextAlignmentOptions.Center);

        // Anclar SIEMPRE al borde INFERIOR real de la pantalla (y = 0f) para que nunca quede fuera de cámara en ninguna proporción de ventana
        GameObject barraComandos = CrearBloqueEscenario(transform, "Barra_Comandos_Tekken", Vector2.zero, new Vector2(1560f, 52f), new Color(0.03f, 0.04f, 0.07f, 0.95f));
        RectTransform rBarraCmd = barraComandos.GetComponent<RectTransform>();
        rBarraCmd.anchorMin = new Vector2(0.5f, 0f);
        rBarraCmd.anchorMax = new Vector2(0.5f, 0f);
        rBarraCmd.pivot = new Vector2(0.5f, 0f);
        rBarraCmd.anchoredPosition = new Vector2(0f, 14f);

        GameObject lineaOroCmd = CrearBloqueEscenario(barraComandos.transform, "Borde_Sup_Comandos", new Vector2(0f, 25f), new Vector2(1560f, 3f), new Color(0.95f, 0.76f, 0.22f, 0.90f));
        lineaOroCmd.GetComponent<Image>().raycastTarget = false;

        CrearTextoUI(
            barraComandos.transform,
            "Texto_Comandos",
            "<b><color=#FFD54F>[A / D]</color></b> Moverse  |  <b><color=#81D4FA>[Mantener S]</color></b> Cubrirse  |  <b><color=#81D4FA>[W]</color></b> Esquiva  |  <b><color=#FF8A65>[J / Clic Izq]</color></b> Puño  |  <b><color=#FF8A65>[K / Clic Der]</color></b> Patada  |  <b><color=#A5D6A7>[Q]</color></b> Botiquín  |  <b><color=#FF5252>[L / Espacio]</color></b> Rage Art",
            Vector2.zero,
            new Vector2(1530f, 46f),
            17f,
            new Color(0.96f, 0.93f, 0.84f),
            TextAlignmentOptions.Center
        );
    }

    private void CrearBarraTekken(Transform padre, bool izquierdaADerecha, Vector2 pos, out Image rellenoRojo, out Image rellenoAmarillo)
    {
        GameObject marco = CrearBloqueEscenario(padre, "Marco_Barra", pos, new Vector2(680f, 34f), new Color(0.12f, 0.14f, 0.18f, 0.98f));
        GameObject diferido = CrearBloqueEscenario(marco.transform, "Vida_Diferida_Roja", Vector2.zero, new Vector2(670f, 24f), new Color(0.85f, 0.15f, 0.15f, 1f));
        GameObject actual = CrearBloqueEscenario(marco.transform, "Vida_Actual", Vector2.zero, new Vector2(670f, 24f), izquierdaADerecha ? new Color(0.96f, 0.80f, 0.18f, 1f) : new Color(0.92f, 0.26f, 0.22f, 1f));

        rellenoRojo = diferido.GetComponent<Image>();
        rellenoAmarillo = actual.GetComponent<Image>();
        ConfigurarBarraHorizontal(rellenoRojo, izquierdaADerecha);
        ConfigurarBarraHorizontal(rellenoAmarillo, izquierdaADerecha);
    }

    private void ConfigurarBarraHorizontal(Image img, bool origenIzquierda)
    {
        Texture2D tex = new Texture2D(4, 4);
        for (int i = 0; i < 16; i++)
            tex.SetPixel(i % 4, i / 4, Color.white);
        tex.Apply();
        img.sprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillOrigin = origenIzquierda ? (int)Image.OriginHorizontal.Left : (int)Image.OriginHorizontal.Right;
        img.fillAmount = 1f;
    }

    private void ConstruirPanelDerrota()
    {
        panelDerrota = CrearBloqueEscenario(transform, "Panel_Derrota", Vector2.zero, new Vector2(780f, 300f), new Color(0.03f, 0.035f, 0.06f, 0.97f));
        CrearTextoUI(panelDerrota.transform, "Txt_Caido", "HAS CAÍDO EN COMBATE", new Vector2(0f, 88f), new Vector2(720f, 50f), 32f, new Color(0.95f, 0.25f, 0.25f), TextAlignmentOptions.Center);
        CrearTextoUI(
            panelDerrota.transform,
            "Txt_Reintentar",
            "<b><color=#81D4FA>[E]</color> Evadir / Escapar herido</b>  <size=17>(Vuelves a la entrada de la sala con 1/5 de vida)</size>\n\n" +
            "<b><color=#A5D6A7>[ENTER]</color> Cargar último Punto de Control</b>  <size=17>(Reapareces en el Checkpoint con 4/5 de vida)</size>\n\n" +
            "<b><color=#FFD54F>[R]</color> Reintentar pelea directa</b>",
            new Vector2(0f, -24f),
            new Vector2(730f, 175f),
            20f,
            Color.white,
            TextAlignmentOptions.Center
        );
        panelDerrota.SetActive(false);
    }

    // =========================================================================
    // CONSTRUCCIÓN DEL LUCHADOR ARTICULADO
    // =========================================================================
    private Luchador CrearLuchador(bool esArtur, Color colorRopa, int dir, bool usarSpritePesado = false)
    {
        Luchador l = new Luchador();
        l.esArtur = esArtur;
        l.dir = dir;

        GameObject raizObj = new GameObject(esArtur ? "Luchador_Artur" : "Luchador_Rival", typeof(RectTransform));
        raizObj.transform.SetParent(contenedorEscenario, false);
        l.raiz = raizObj.GetComponent<RectTransform>();
        l.raiz.sizeDelta = new Vector2(10f, 10f);
        l.raiz.localScale = new Vector3(dir * EscalaLuchador, EscalaLuchador, 1f);

        l.sombra = CrearParte(l.raiz, "Sombra", Centro, Centro, new Vector2(210f, 34f), Vector2.zero, PintarSombra(), null, Color.white);

        GameObject cuerpoObj = new GameObject("Cuerpo", typeof(RectTransform));
        cuerpoObj.transform.SetParent(l.raiz, false);
        l.cuerpo = cuerpoObj.GetComponent<RectTransform>();
        l.cuerpo.sizeDelta = new Vector2(10f, 10f);

        // Paleta definitiva de Artur: abrigo oscuro (#141418), camisa negra abierta, antebrazos descubiertos (mangas remangadas)
        Color ropa = esArtur ? new Color(0.09f, 0.09f, 0.11f) : colorRopa;
        Color pantalon = esArtur ? new Color(0.11f, 0.11f, 0.13f) : new Color(0.17f, 0.22f, 0.34f);
        Color calzado = esArtur ? new Color(0.05f, 0.05f, 0.06f) : new Color(0.80f, 0.80f, 0.82f);
        Color suela = esArtur ? new Color(0.16f, 0.16f, 0.17f) : new Color(0.50f, 0.50f, 0.53f);
        Color piel = esArtur ? new Color(0.76f, 0.60f, 0.50f) : new Color(0.66f, 0.47f, 0.36f);
        Color colorBrazoSup = esArtur ? ropa : piel;

        // En Artur: brazo superior con manga de abrigo remangada, antebrazo de piel con el amuleto/cinta de Mila en la muñeca
        Sprite sBrazo = PintarSegmento(24, 56, 10f, colorBrazoSup, esArtur, null, 0f, !esArtur);
        Sprite sAntebrazo = PintarSegmento(22, 54, 9f, piel, false, esArtur ? new Color(0.72f, 0.58f, 0.46f) : (Color?)null, 0.14f, false);
        Sprite sPuno = PintarPuno(piel, false, !esArtur);
        Sprite sMuslo = PintarSegmento(30, 64, 12f, pantalon, false, null, 0f, false);
        Sprite sEspinilla = PintarSegmento(26, 62, 10f, pantalon, false, calzado, 0.36f, false);
        Sprite sPie = PintarPie(calzado, suela);

        Color tinteTrasero = new Color(0.60f, 0.60f, 0.66f, 1f); // Extremidades traseras en sombra = profundidad

        // Orden de dibujo: aura -> brazo trasero -> pierna trasera -> faldón -> pierna delantera -> torso -> cabeza -> brazo delantero
        l.aura = CrearParte(l.cuerpo, "Aura_Furia", Centro, new Vector2(0.5f, 0.06f), new Vector2(420f, 520f), Vector2.zero, PintarAura(), null, Color.white);
        l.imgAura = l.aura.GetComponent<Image>();
        l.imgAura.color = new Color(1f, 1f, 1f, 0f);

        l.brazoTras = CrearBrazo(l, "Tras", sBrazo, sAntebrazo, sPuno, tinteTrasero, out l.antebrazoTras);
        l.musloTras = CrearPierna(l, "Tras", sMuslo, sEspinilla, sPie, tinteTrasero, out l.espinillaTras, out l.pieTras);

        if (esArtur)
            l.faldon = CrearParte(l.cuerpo, "Faldon_Gabardina", Centro, new Vector2(0.5f, 0.95f), new Vector2(104f, 124f), Vector2.zero, PintarFaldon(ropa), l, Color.white);

        l.musloDel = CrearPierna(l, "Del", sMuslo, sEspinilla, sPie, Color.white, out l.espinillaDel, out l.pieDel);
        l.torso = CrearParte(l.cuerpo, "Torso", Centro, new Vector2(0.5f, 0.04f), new Vector2(98f, 158f), Vector2.zero, PintarTorso(esArtur, ropa), l, Color.white);
        l.cabeza = CrearParte(l.cuerpo, "Cabeza", Centro, new Vector2(0.47f, 0.06f), new Vector2(72f, 82f), Vector2.zero, PintarCabeza(esArtur), l, Color.white);

        l.brazoDel = CrearBrazo(l, "Del", sBrazo, sAntebrazo, sPuno, Color.white, out l.antebrazoDel);

        // Si existen las hojas de sprites 2D estilo Tekken en Assets/Resources/Fighters/, usarlas directamente
        l.bancoSprites = esArtur ? ObtenerBancoSpritesArtur() : ObtenerBancoSpritesEnemigo(usarSpritePesado);
        if (l.bancoSprites != null && l.bancoSprites.idle != null && l.bancoSprites.idle.Length > 0)
        {
            foreach (Image imgParte in l.partes)
            {
                if (imgParte != null)
                    imgParte.gameObject.SetActive(false);
            }
            l.partes.Clear();
            l.tintes.Clear();

            l.rectSpriteHoja = CrearParte(
                l.cuerpo,
                "Sprite_Hoja_Tekken",
                Centro,
                new Vector2(0.5f, 0f),
                new Vector2(384f, 384f),
                Vector2.zero,
                l.bancoSprites.idle[0],
                l,
                Color.white
            );
            l.imgSpriteHoja = l.rectSpriteHoja.GetComponent<Image>();
            l.imgSpriteHoja.preserveAspect = true;
        }

        l.rectEscudo = CrearParte(l.cuerpo, "Escudo_Guardia", Centro, Centro, new Vector2(34f, 230f), Vector2.zero, PintarEscudo(), null, Color.white);
        l.escudo = l.rectEscudo.GetComponent<Image>();
        l.escudo.color = new Color(1f, 1f, 1f, 0f);

        return l;
    }

    private RectTransform CrearBrazo(Luchador l, string sufijo, Sprite sup, Sprite ante, Sprite puno, Color tinte, out RectTransform antebrazo)
    {
        RectTransform b = CrearParte(l.cuerpo, "BrazoSup_" + sufijo, Centro, new Vector2(0.5f, 0.92f), new Vector2(34f, 76f), Vector2.zero, sup, l, tinte);
        antebrazo = CrearParte(b, "Antebrazo_" + sufijo, new Vector2(0.5f, 0.08f), new Vector2(0.5f, 0.92f), new Vector2(30f, 74f), Vector2.zero, ante, l, tinte);
        CrearParte(antebrazo, "Puno_" + sufijo, new Vector2(0.5f, 0.06f), new Vector2(0.5f, 0.78f), new Vector2(38f, 38f), Vector2.zero, puno, l, tinte);
        return b;
    }

    private RectTransform CrearPierna(Luchador l, string sufijo, Sprite muslo, Sprite espinilla, Sprite pie, Color tinte, out RectTransform esp, out RectTransform pieRt)
    {
        RectTransform m = CrearParte(l.cuerpo, "Muslo_" + sufijo, Centro, new Vector2(0.5f, 0.93f), new Vector2(42f, 90f), Vector2.zero, muslo, l, tinte);
        esp = CrearParte(m, "Espinilla_" + sufijo, new Vector2(0.5f, 0.06f), new Vector2(0.5f, 0.94f), new Vector2(36f, 88f), Vector2.zero, espinilla, l, tinte);
        pieRt = CrearParte(esp, "Pie_" + sufijo, new Vector2(0.5f, 0.06f), new Vector2(0.3f, 0.65f), new Vector2(60f, 22f), Vector2.zero, pie, l, tinte);
        return m;
    }

    private RectTransform CrearParte(RectTransform padre, string nombre, Vector2 anchor, Vector2 pivot, Vector2 tam, Vector2 pos, Sprite sprite, Luchador registro, Color tinte)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = anchor;
        r.anchorMax = anchor;
        r.pivot = pivot;
        r.sizeDelta = tam;
        r.anchoredPosition = pos;

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = tinte;
        img.raycastTarget = false;
        img.enabled = (sprite != null);

        if (registro != null)
        {
            registro.partes.Add(img);
            registro.tintes.Add(tinte);
        }
        return r;
    }

    // =========================================================================
    // INICIO DEL COMBATE
    // =========================================================================
    public void IniciarCombate(EnemySimple enemigo)
    {
        if (EstaEnPelea || enemigo == null)
            return;

        if (panelArena == null || contenedorEscenario == null)
            ConstruirArenaUI();

        enemigoMundoActual = enemigo;
        EstaEnPelea = true;
        combateActivo = false;

        transform.SetAsLastSibling();
        panelArena.SetActive(true);
        if (panelDerrota != null)
            panelDerrota.SetActive(false);

        // Recrear ambos luchadores limpios al iniciar combate para garantizar que ningún sprite se pierda tras recargas del Editor
        bancoArturCache = null;
        bancoEnemigo1Cache = null;
        bancoEnemigo2Cache = null;

        for (int i = contenedorEscenario.childCount - 1; i >= 0; i--)
        {
            Transform hijo = contenedorEscenario.GetChild(i);
            if (hijo.name.StartsWith("Luchador_"))
                Destroy(hijo.gameObject);
        }

        artur = CrearLuchador(true, Color.black, 1);

        Health saludEnemigo = enemigo.GetComponent<Health>();
        int hpBase = saludEnemigo != null ? saludEnemigo.VidaMaxima : 4;
        string nombreObj = enemigo.gameObject.name;

        esRivalVibora = nombreObj.Contains("Salazar") || nombreObj.Contains("Vibora");
        esRivalKrov = nombreObj.Contains("Krov");
        esRivalElite = esRivalVibora || esRivalKrov || nombreObj.Contains("Jefe") || nombreObj.Contains("Boss") || nombreObj.Contains("Marcus");
        bool usarSpriteMatonPesado = !esRivalVibora && (esRivalKrov || nombreObj.Contains("Elite") || nombreObj.Contains("Seguridad") || nombreObj.Contains("Trajeado") || nombreObj.Contains("Jefe") || hpBase >= 5);

        rival = CrearLuchador(false, ColorSegunEnemigo(nombreObj), -1, usarSpriteMatonPesado);

        // Sincronizar la vida de entrada de Artur con su Barra de Vida real del mapa (incluyendo mejoras como el Chaleco Kevlar 7 HP = 140 vida en duelo)
        PlayerMovement movMapa = FindAnyObjectByType<PlayerMovement>();
        Health saludMapa = movMapa != null ? movMapa.GetComponent<Health>() : null;
        float vidaMaxTekkenArtur = (saludMapa != null && saludMapa.VidaMaxima > 5)
            ? (100f * (saludMapa.VidaMaxima / 5f))
            : 100f;

        ReiniciarLuchador(artur, -320f, vidaMaxTekkenArtur);
        if (saludMapa != null && saludMapa.VidaMaxima > 0)
        {
            float fraccionVida = Mathf.Clamp((float)saludMapa.VidaActual / saludMapa.VidaMaxima, 0.25f, 1f);
            artur.vidaActual = vidaMaxTekkenArtur * fraccionVida;
            artur.vidaDiferida = artur.vidaActual;
        }
        artur.furia = 25f;

        // Vida equilibrada: matones y guardias normales son accesibles (~85-115 HP); solo los Jefes tendrán mucha vida
        float vidaTotalRival = esRivalElite ? (hpBase * 38f + 60f) : (hpBase * 21f + 10f);
        ReiniciarLuchador(rival, 320f, vidaTotalRival);

        // Sincronizar la vida con la que quedó el enemigo en la calle si Artur le disparó o lo hirió antes del cuerpo a cuerpo
        bool rivalEntraHerido = false;
        if (saludEnemigo != null && saludEnemigo.VidaMaxima > 0 && saludEnemigo.VidaActual < saludEnemigo.VidaMaxima)
        {
            float fraccionRival = Mathf.Clamp((float)saludEnemigo.VidaActual / saludEnemigo.VidaMaxima, 0.08f, 1f);
            rival.vidaActual = vidaTotalRival * fraccionRival;
            rival.vidaDiferida = rival.vidaActual;
            rivalEntraHerido = true;
        }

        rival.furia = 0f;
        rivalEnFuria = false;
        blindajeKrovActivo = esRivalKrov;
        fintaPendienteVibora = false;
        temporizadorVulnerableRival = 0f;
        golpesComboPendientesIA = 0;
        golpesSeguidosRecibidosRival = 0;

        string nombreLimpio = esRivalVibora
            ? "SALAZAR \"LA VÍBORA\" — JEFE DEL CASINO"
            : (esRivalKrov ? "COMISARIO KROV — JEFE FINAL DEL ACTO II" : enemigo.gameObject.name.Replace("_", " ").ToUpperInvariant());
        if (textoNombreEnemigo != null)
            textoNombreEnemigo.text = nombreLimpio;

        if (marcoRetratoRival != null && imgRetratoRival != null)
        {
            Sprite spJefe = esRivalVibora
                ? DialogueUI.CargarRetratoArchivo("Salazar")
                : (esRivalKrov ? DialogueUI.CargarRetratoArchivo("Krov") : null);
            marcoRetratoRival.SetActive(spJefe != null);
            if (spJefe != null)
                imgRetratoRival.sprite = spJefe;
        }

        tiempoRestante = 60f;
        contadorComboArtur = 0;
        hitStop = 0f;
        factorTiempo = 1f;
        temporizadorZoom = 0f;
        if (textoCombo != null)
            textoCombo.text = "";

        AnimarLuchador(artur, 0.016f);
        AnimarLuchador(rival, 0.016f);
        ActualizarBarrasUI(1f);

        if (rivalEntraHerido)
        {
            int pct = Mathf.Max(1, Mathf.RoundToInt((rival.vidaActual / rival.vidaMaxima) * 100f));
            CrearTextoFlotante(rival.posX, 185f, $"¡HERIDO DE BALA! ({pct}% VIDA)", new Color(1f, 0.58f, 0.20f), 25f);
        }

        StopAllCoroutines();
        StartCoroutine(CorrutinaIntroPelea(nombreLimpio));
    }

    private void ReiniciarLuchador(Luchador l, float posX, float vida)
    {
        l.posX = posX;
        l.posXAnterior = posX;
        l.velocidadX = 0f;
        l.vidaMaxima = vida;
        l.vidaActual = vida;
        l.vidaDiferida = vida;
        l.estado = EstadoLuchador.Idle;
        l.tiempoEstado = 0f;
        l.duracionEstado = 0f;
        l.retroceso = 0f;
        l.flashGolpe = 0f;
        l.tiempoKO = 0f;
        l.poseIniciada = false;
        l.cuerpo.localRotation = Quaternion.identity;
        l.cuerpo.anchoredPosition = Vector2.zero;
    }

    private Color ColorSegunEnemigo(string nombre)
    {
        if (nombre.Contains("Elite"))
            return new Color(0.16f, 0.05f, 0.06f);
        if (nombre.Contains("Seguridad"))
            return new Color(0.42f, 0.08f, 0.32f);
        if (nombre.Contains("Maton"))
            return new Color(0.34f, 0.20f, 0.12f);
        return new Color(0.50f, 0.10f, 0.10f);
    }

    private IEnumerator CorrutinaIntroPelea(string nombreRival)
    {
        ProceduralAudioManager audio = ProceduralAudioManager.AsegurarInstancia();
        audio.ActivarMusicaPelea(true);

        if (textoAnuncioCentral != null)
        {
            textoAnuncioCentral.gameObject.SetActive(true);
            textoAnuncioCentral.text = $"ARTUR JONES  vs  {nombreRival}\n<size=52><color=#FF5252>GET READY...</color></size>";
        }

        yield return new WaitForSecondsRealtime(1.1f);

        audio.ReproducirAnuncioFight();
        if (textoAnuncioCentral != null)
            textoAnuncioCentral.text = "<size=84><color=#FFD54F>FIGHT!</color></size>";

        combateActivo = true;
        yield return new WaitForSecondsRealtime(0.55f);

        if (textoAnuncioCentral != null)
            textoAnuncioCentral.gameObject.SetActive(false);
    }

    // =========================================================================
    // BUCLE PRINCIPAL
    // =========================================================================
    private void Update()
    {
        if (!EstaEnPelea)
            return;

        float dtReal = Time.unscaledDeltaTime;

        if (panelDerrota != null && panelDerrota.activeSelf)
        {
            // Opción 1: [E] Evadir y escapar herido (queda con 1/5 de vida en la entrada de la sala y el rival conserva el daño sufrido)
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (enemigoMundoActual != null && rival != null && rival.vidaMaxima > 0f)
                {
                    Health hEnem = enemigoMundoActual.GetComponent<Health>();
                    if (hEnem != null)
                    {
                        int hpRestanteRival = Mathf.Clamp(Mathf.CeilToInt((rival.vidaActual / rival.vidaMaxima) * hEnem.VidaMaxima), 1, hEnem.VidaMaxima);
                        if (hpRestanteRival < hEnem.VidaActual)
                            hEnem.RestaurarVidaEspecifica(hpRestanteRival);
                    }
                }
                panelDerrota.SetActive(false);
                EstaEnPelea = false;
                panelArena.SetActive(false);
                CheckpointManager.AsegurarInstancia().EvadirHaciaEntradaSegura(enemigoMundoActual);
                return;
            }

            // Opción 2: [ENTER] Volver al último Punto de Control (Checkpoint) con 4/5 de vida
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                if (enemigoMundoActual != null)
                    enemigoMundoActual.ReiniciarTrasEvasion();
                panelDerrota.SetActive(false);
                EstaEnPelea = false;
                panelArena.SetActive(false);
                CheckpointManager.AsegurarInstancia().RestaurarUltimoCheckpoint(4);
                return;
            }

            // Opción 3: [R] Reintentar duelo directo
            if (Input.GetKeyDown(KeyCode.R))
            {
                panelDerrota.SetActive(false);
                EstaEnPelea = false;
                IniciarCombate(enemigoMundoActual);
            }
            return;
        }

        // Hit-stop (congelación breve al impactar) y cámara lenta tras el K.O.
        float dt;
        if (hitStop > 0f)
        {
            hitStop -= dtReal;
            dt = 0f;
        }
        else
        {
            dt = dtReal * factorTiempo;
        }
        factorTiempo = Mathf.MoveTowards(factorTiempo, 1f, dtReal * 0.6f);

        ActualizarCamara(dtReal);

        if (combateActivo)
        {
            tiempoRestante = Mathf.Max(0f, tiempoRestante - dt);
            if (textoReloj != null)
                textoReloj.text = Mathf.CeilToInt(tiempoRestante).ToString("00");

            if (contadorComboArtur > 0)
            {
                temporizadorCombo -= dtReal;
                if (temporizadorCombo <= 0f)
                {
                    contadorComboArtur = 0;
                    if (textoCombo != null)
                        textoCombo.text = "";
                }
            }

            ProcesarControlArtur(dt);
            ProcesarIARival(dt);
        }

        ActualizarLuchador(artur, rival, dt);
        ActualizarLuchador(rival, artur, dt);
        MantenerSeparacion();

        if (combateActivo && tiempoRestante <= 0f)
        {
            // Tiempo agotado: gana quien conserve más porcentaje de vida
            bool ganaArtur = (artur.vidaActual / artur.vidaMaxima) >= (rival.vidaActual / rival.vidaMaxima);
            Luchador perdedor = ganaArtur ? rival : artur;
            perdedor.estado = EstadoLuchador.KO;
            combateActivo = false;
            StartCoroutine(CorrutinaFinDePelea(ganaArtur));
        }

        AnimarLuchador(artur, dt);
        AnimarLuchador(rival, dt);
        ActualizarBarrasUI(dtReal);
    }

    private void ActualizarCamara(float dtReal)
    {
        if (intensidadShake > 0f)
        {
            intensidadShake = Mathf.MoveTowards(intensidadShake, 0f, dtReal * 45f);
            contenedorEscenario.anchoredPosition = Random.insideUnitCircle * intensidadShake;
        }
        else
        {
            contenedorEscenario.anchoredPosition = Vector2.zero;
        }

        temporizadorZoom -= dtReal;
        float zoomObjetivo = temporizadorZoom > 0f ? 1.09f : 1f;
        float z = Mathf.Lerp(contenedorEscenario.localScale.x, zoomObjetivo, 1f - Mathf.Exp(-7f * dtReal));
        contenedorEscenario.localScale = new Vector3(z, z, 1f);

        if (destelloImpactoPantalla != null && destelloImpactoPantalla.color.a > 0f)
        {
            Color c = destelloImpactoPantalla.color;
            c.a = Mathf.MoveTowards(c.a, 0f, dtReal * 3.5f);
            destelloImpactoPantalla.color = c;
        }
    }

    // =========================================================================
    // CONTROL DEL JUGADOR E IA
    // =========================================================================
    private void ProcesarControlArtur(float dt)
    {
        if (artur.estado == EstadoLuchador.Aturdido || artur.estado == EstadoLuchador.KO)
            return;

        bool ocupado = artur.estado == EstadoLuchador.AtacandoPuno ||
                       artur.estado == EstadoLuchador.AtacandoPatada ||
                       artur.estado == EstadoLuchador.AtacandoEspecial ||
                       artur.estado == EstadoLuchador.Esquivando;
        if (ocupado)
            return;

        // Tecla Q en pelea: Usar un Botiquín médico para recuperar +40% de salud en pleno combate
        if (Input.GetKeyDown(KeyCode.Q) && artur.vidaActual < artur.vidaMaxima - 1f)
        {
            PlayerResources rec = PlayerResources.Instancia != null ? PlayerResources.Instancia : FindAnyObjectByType<PlayerResources>();
            if (rec != null && rec.Botiquines > 0)
            {
                PlayerMovement movMapa = FindAnyObjectByType<PlayerMovement>();
                Health saludMapa = movMapa != null ? movMapa.GetComponent<Health>() : null;
                if (saludMapa != null)
                    saludMapa.RestaurarVidaEspecifica(Mathf.Max(0, saludMapa.VidaMaxima - 2)); // Permitir consumo en PlayerResources
                if (rec.IntentarUsarBotiquin())
                {
                    artur.vidaActual = Mathf.Min(artur.vidaMaxima, artur.vidaActual + 42f);
                    artur.vidaDiferida = Mathf.Max(artur.vidaDiferida, artur.vidaActual);
                    CrearTextoFlotante(artur.posX, 185f, "+BOTIQUÍN (+VIDA)", new Color(0.45f, 1f, 0.58f), 26f);
                }
            }
            return;
        }

        if ((Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.Space)) && artur.furia >= 100f)
        {
            artur.furia = 0f;
            IniciarAtaque(artur, EstadoLuchador.AtacandoEspecial, 0.75f, 0.55f);
            temporizadorZoom = 0.9f;
            CrearTextoFlotante(artur.posX, 190f, "¡RAGE ART!", new Color(1f, 0.25f, 0.25f), 34f);
            return;
        }

        if (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0))
        {
            IniciarAtaque(artur, EstadoLuchador.AtacandoPuno, 0.30f, 0.40f);
            return;
        }

        if (Input.GetKeyDown(KeyCode.K) || Input.GetMouseButtonDown(1))
        {
            IniciarAtaque(artur, EstadoLuchador.AtacandoPatada, 0.50f, 0.45f);
            return;
        }

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            artur.estado = EstadoLuchador.Esquivando;
            artur.tiempoEstado = 0.24f;
            artur.duracionEstado = 0.24f;
            ProceduralAudioManager.AsegurarInstancia().ReproducirWhooshAtaque();
            return;
        }

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            artur.estado = EstadoLuchador.Bloqueando;
            return;
        }

        float mov = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            mov -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            mov += 1f;

        if (Mathf.Abs(mov) > 0.01f)
        {
            artur.estado = EstadoLuchador.Caminando;
            artur.faseCaminar += dt * 9f * Mathf.Sign(mov);
            artur.posX = Mathf.Clamp(artur.posX + mov * 360f * dt, -700f, rival.posX - SeparacionMinima);
            if (dt > 0f)
                ProceduralAudioManager.AsegurarInstancia().ReproducirPaso();
        }
        else
        {
            artur.estado = EstadoLuchador.Idle;
        }
    }

    private void ProcesarIARival(float dt)
    {
        if (rival.estado == EstadoLuchador.Aturdido || rival.estado == EstadoLuchador.KO)
            return;

        // El Modo Furia (Enrage) y Ataque Letal se reservan EXCLUSIVAMENTE para los Jefes importantes de la historia
        if (esRivalElite && !rivalEnFuria && rival.vidaActual <= rival.vidaMaxima * 0.45f)
        {
            rivalEnFuria = true;
            rival.furia = 100f;
            string gritoFuria = esRivalVibora ? "¡VENENO DE LA VÍBORA!" : "¡JEFE EN FURIA!";
            CrearTextoFlotante(rival.posX, 195f, gritoFuria, new Color(1f, 0.20f, 0.20f), 30f);
        }

        // Ventana de castigo: si Salazar acaba de fallar su patada pesada, queda desequilibrado y descubierto sin poder esquivar ni cubrirse
        if (temporizadorVulnerableRival > 0f)
        {
            temporizadorVulnerableRival -= dt;
            if (rival.estado != EstadoLuchador.Aturdido)
                rival.estado = EstadoLuchador.Idle;
            return;
        }

        bool ocupado = rival.estado == EstadoLuchador.AtacandoPuno ||
                       rival.estado == EstadoLuchador.AtacandoPatada ||
                       rival.estado == EstadoLuchador.AtacandoEspecial ||
                       rival.estado == EstadoLuchador.Esquivando ||
                       rival.estado == EstadoLuchador.Bloqueando;
        if (ocupado)
            return;

        float distancia = Mathf.Abs(rival.posX - artur.posX);
        float multVel = esRivalVibora
            ? (rivalEnFuria ? 1.48f : 1.32f)
            : (esRivalElite ? (rivalEnFuria ? 1.30f : 1.10f) : 0.88f);

        // Si Salazar acaba de amagar una finta hacia atrás, entra de golpe con una ráfaga veloz o su patada de estocada
        if (esRivalVibora && fintaPendienteVibora)
        {
            fintaPendienteVibora = false;
            rival.posX = Mathf.Max(artur.posX + SeparacionMinima, rival.posX - 78f);
            if (Random.value < 0.62f)
            {
                golpesComboPendientesIA = 2; // Ráfaga veloz de 3 golpes que remata en patada
                CrearTextoFlotante(rival.posX, 172f, "¡RÁFAGA VELOZ!", new Color(1f, 0.82f, 0.24f), 23f);
                IniciarAtaque(rival, EstadoLuchador.AtacandoPuno, 0.24f, 0.38f);
            }
            else
            {
                CrearTextoFlotante(rival.posX, 178f, "¡PATADA DE VÍBORA! [ESQUIVA W]", new Color(1f, 0.45f, 0.18f), 24f);
                IniciarAtaque(rival, EstadoLuchador.AtacandoPatada, 0.54f, 0.48f);
            }
            temporizadorIA = 0.24f;
            return;
        }

        // 1. REACCIÓN DE LA IA A LOS ATAQUES DE ARTUR (Salazar prioriza esquivar hacia atrás con agilidad felina)
        if (distancia <= 260f)
        {
            if (artur.estado == EstadoLuchador.AtacandoPatada || artur.estado == EstadoLuchador.AtacandoEspecial)
            {
                float probEsquiva = esRivalVibora ? 0.68f : (esRivalElite ? 0.50f : 0.12f);
                if (Random.value < probEsquiva)
                {
                    rival.estado = EstadoLuchador.Esquivando;
                    rival.tiempoEstado = esRivalVibora ? 0.20f : 0.22f;
                    rival.duracionEstado = rival.tiempoEstado;
                    dirDashRival = 1f; // Esquiva rápida hacia atrás
                    golpesComboPendientesIA = esRivalVibora ? 3 : (esRivalElite ? 2 : 1);
                    temporizadorIA = esRivalVibora ? 0.08f : 0.15f;
                    CrearTextoFlotante(rival.posX, 155f, esRivalVibora ? "¡PASO ATRÁS!" : "¡ESQUIVA!", new Color(1f, 0.78f, 0.25f), 22f);
                    return;
                }
            }
            else if (artur.estado == EstadoLuchador.AtacandoPuno)
            {
                if (esRivalVibora && Random.value < 0.48f)
                {
                    // Salazar esquiva hacia atrás incluso jabs y prepara finta de contraataque
                    rival.estado = EstadoLuchador.Esquivando;
                    rival.tiempoEstado = 0.18f;
                    rival.duracionEstado = 0.18f;
                    dirDashRival = 1f;
                    fintaPendienteVibora = true;
                    temporizadorIA = 0.06f;
                    CrearTextoFlotante(rival.posX, 155f, "¡ESQUIVA VELOZ!", new Color(0.55f, 0.98f, 0.75f), 22f);
                    return;
                }
                if (Random.value < (esRivalElite ? 0.45f : 0.14f))
                {
                    rival.estado = EstadoLuchador.Bloqueando;
                    rival.tiempoEstado = 0.28f;
                    rival.duracionEstado = 0.28f;
                    golpesComboPendientesIA = 1;
                    temporizadorIA = 0.18f;
                    return;
                }
            }
        }

        // 2. CONTINUAR RÁFAGA DE COMBO ENEMIGO SI TIENE GOLPES ENCADENADOS
        if (golpesComboPendientesIA > 0 && distancia <= 245f)
        {
            golpesComboPendientesIA--;
            // Salazar siempre remata su ráfaga de jabs rápidos con su Patada de Víbora (que deja hueco si Artur la esquiva con [W] o retrocede con [A])
            if (golpesComboPendientesIA == 0 && (esRivalVibora || artur.estado == EstadoLuchador.Bloqueando || Random.value < 0.45f))
            {
                if (esRivalVibora)
                {
                    CrearTextoFlotante(rival.posX, 178f, "¡REMATE DE VÍBORA! [W ESQUIVA]", new Color(1f, 0.48f, 0.16f), 23f);
                    IniciarAtaque(rival, EstadoLuchador.AtacandoPatada, 0.54f, 0.48f);
                }
                else
                {
                    IniciarAtaque(rival, EstadoLuchador.AtacandoPatada, 0.46f / multVel, 0.44f);
                }
            }
            else
            {
                float durPuno = esRivalVibora ? 0.22f : (0.30f / multVel);
                if (esRivalVibora)
                    rival.posX = Mathf.Max(artur.posX + SeparacionMinima, rival.posX - 36f);
                IniciarAtaque(rival, EstadoLuchador.AtacandoPuno, durPuno, 0.38f);
            }
            temporizadorIA = esRivalVibora ? 0.20f : (Random.Range(0.32f, 0.55f) / multVel);
            return;
        }

        // 3. ACERCARSE CAMINANDO SI ESTÁ LEJOS
        if (distancia > 195f)
        {
            rival.estado = EstadoLuchador.Caminando;
            rival.faseCaminar += dt * 9.5f * multVel;
            rival.posX = Mathf.MoveTowards(rival.posX, artur.posX + 165f, 300f * multVel * dt);
            return;
        }

        rival.estado = EstadoLuchador.Idle;
        temporizadorIA -= dt;
        if (temporizadorIA > 0f)
            return;

        temporizadorIA = esRivalVibora
            ? Random.Range(0.18f, 0.36f)
            : (esRivalElite ? Random.Range(0.26f, 0.50f) : Random.Range(0.55f, 0.95f));

        // 3B. FINTA RÁPIDA EXCLUSIVA DE SALAZAR "LA VÍBORA"
        if (esRivalVibora && Random.value < 0.36f)
        {
            rival.estado = EstadoLuchador.Esquivando;
            rival.tiempoEstado = 0.15f;
            rival.duracionEstado = 0.15f;
            dirDashRival = 1f;
            fintaPendienteVibora = true;
            CrearTextoFlotante(rival.posX, 165f, "¡FINTA!", new Color(0.65f, 1f, 0.78f), 24f);
            return;
        }

        // 4. CASTIGAR SI ARTUR SE QUEDA CUBRIÉNDOSE CON [S]
        if (artur.estado == EstadoLuchador.Bloqueando && Random.value < (esRivalElite ? 0.85f : 0.45f))
        {
            CrearTextoFlotante(rival.posX, 170f, "¡ROMPE-GUARDIA!", new Color(1f, 0.45f, 0.15f), 24f);
            IniciarAtaque(rival, EstadoLuchador.AtacandoPatada, 0.45f / multVel, 0.44f);
            return;
        }

        // 5. ATAQUE LETAL / EMBESTIDA DE KROV
        if (esRivalKrov && Random.value < (rivalEnFuria ? 0.36f : 0.24f))
        {
            CrearTextoFlotante(rival.posX, 195f, "¡EMBESTIDA LETAL DE KROV! [ESQUIVA CON W]", new Color(1f, 0.22f, 0.22f), 27f);
            temporizadorZoom = 0.65f;
            IniciarAtaque(rival, EstadoLuchador.AtacandoEspecial, 0.68f, 0.54f);
            return;
        }
        if (esRivalElite && rivalEnFuria && Random.value < 0.25f)
        {
            CrearTextoFlotante(rival.posX, 195f, "¡ATAQUE LETAL! [ESQUIVA CON W]", new Color(1f, 0.18f, 0.18f), 28f);
            temporizadorZoom = 0.65f;
            IniciarAtaque(rival, EstadoLuchador.AtacandoEspecial, 0.62f, 0.52f);
            return;
        }

        // 6. ATAQUE NORMAL DEL ENEMIGO
        float azar = Random.value;
        if (azar < 0.58f)
        {
            golpesComboPendientesIA = esRivalElite ? 2 : 0;
            IniciarAtaque(rival, EstadoLuchador.AtacandoPuno, 0.32f / multVel, 0.40f);
        }
        else if (azar < 0.84f)
        {
            golpesComboPendientesIA = esRivalElite ? 1 : 0;
            IniciarAtaque(rival, EstadoLuchador.AtacandoPatada, 0.48f / multVel, 0.45f);
        }
        else
        {
            rival.estado = EstadoLuchador.Bloqueando;
            rival.tiempoEstado = 0.35f;
            rival.duracionEstado = 0.35f;
        }
    }

    private void IniciarAtaque(Luchador atacante, EstadoLuchador tipoAtaque, float duracion, float momentoImpacto)
    {
        atacante.estado = tipoAtaque;
        atacante.tiempoEstado = duracion;
        atacante.duracionEstado = duracion;
        atacante.momentoImpacto = momentoImpacto;
        atacante.golpeYaAplicado = false;
    }

    private void AbrirHuecoCastigoVibora()
    {
        temporizadorVulnerableRival = 1.15f;
        temporizadorIA = 1.20f;
        golpesComboPendientesIA = 0;
        fintaPendienteVibora = false;
        golpesSeguidosRecibidosRival = 0;
        CrearTextoFlotante(rival.posX, 188f, "¡FALLÓ PATADA — HUECO ABIERTO!", new Color(0.42f, 1f, 0.65f), 26f);
    }

    private void RomperBlindajeKrov(string mensaje)
    {
        blindajeKrovActivo = false;
        temporizadorVulnerableRival = 2.6f;
        temporizadorIA = 1.1f;
        golpesComboPendientesIA = 0;
        golpesSeguidosRecibidosRival = 0;
        CrearTextoFlotante(rival.posX, 190f, mensaje, new Color(1f, 0.78f, 0.25f), 25f);
    }

    private void ActualizarLuchador(Luchador l, Luchador oponente, float dt)
    {
        if (l == null || oponente == null || l.estado == EstadoLuchador.KO)
            return;

        if (l.estado == EstadoLuchador.Esquivando)
        {
            if (l == artur)
            {
                float dirDash = (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) ? -1f : 1f;
                l.posX = Mathf.Clamp(l.posX + dirDash * 620f * dt, -700f, oponente.posX - SeparacionMinima);
            }
            else
            {
                float velDashRival = esRivalVibora ? 760f : 580f;
                l.posX = Mathf.Clamp(l.posX + dirDashRival * velDashRival * dt, oponente.posX + SeparacionMinima, 700f);
            }
        }

        if (l.tiempoEstado > 0f)
        {
            l.tiempoEstado -= dt;

            bool esAtaque = l.estado == EstadoLuchador.AtacandoPuno ||
                            l.estado == EstadoLuchador.AtacandoPatada ||
                            l.estado == EstadoLuchador.AtacandoEspecial;

            float progreso = l.duracionEstado > 0f ? 1f - l.tiempoEstado / l.duracionEstado : 1f;
            if (esAtaque && !l.golpeYaAplicado && progreso >= l.momentoImpacto)
            {
                l.golpeYaAplicado = true;
                EvaluarImpacto(l, oponente);
            }

            if (l.tiempoEstado <= 0f && l.estado != EstadoLuchador.KO)
            {
                l.tiempoEstado = 0f;
                l.estado = EstadoLuchador.Idle;
            }
        }
    }

    private void MantenerSeparacion()
    {
        if (artur == null || rival == null)
            return;

        float diferencia = rival.posX - artur.posX;
        if (diferencia < SeparacionMinima)
        {
            float falta = SeparacionMinima - diferencia;
            artur.posX -= falta * 0.5f;
            rival.posX += falta * 0.5f;
        }
        artur.posX = Mathf.Clamp(artur.posX, -720f, 720f);
        rival.posX = Mathf.Clamp(rival.posX, -720f, 720f);
    }

    // =========================================================================
    // IMPACTOS
    // =========================================================================
    private void EvaluarImpacto(Luchador atacante, Luchador defensor)
    {
        if (!combateActivo)
            return;

        ProceduralAudioManager audio = ProceduralAudioManager.AsegurarInstancia();
        bool esEspecial = atacante.estado == EstadoLuchador.AtacandoEspecial;
        bool esPatada = atacante.estado == EstadoLuchador.AtacandoPatada;

        float alcance = esEspecial ? 265f : esPatada ? 250f : 215f;
        float distancia = Mathf.Abs(defensor.posX - atacante.posX);

        // Golpe al aire: solo entonces suena el "whoosh"
        if (distancia > alcance)
        {
            audio.ReproducirWhooshAtaque();
            if (atacante == rival && esRivalVibora && (esPatada || esEspecial))
                AbrirHuecoCastigoVibora();
            else if (atacante == rival && esRivalKrov && esEspecial)
                RomperBlindajeKrov("¡FALLÓ EMBESTIDA — BLINDAJE ABIERTO!");
            return;
        }

        if (defensor.estado == EstadoLuchador.Esquivando)
        {
            audio.ReproducirWhooshAtaque();
            CrearTextoFlotante(defensor.posX, 150f, "¡EVADIDO!", new Color(0.55f, 0.95f, 1f), 24f);
            if (atacante == rival && esRivalVibora && (esPatada || esEspecial))
                AbrirHuecoCastigoVibora();
            else if (atacante == rival && esRivalKrov && esEspecial)
                RomperBlindajeKrov("¡ESQUIVADO — BLINDAJE ROTO!");
            return;
        }

        bool esArturAtacando = atacante == artur;
        float dañoRivalBase = esRivalVibora
            ? (esEspecial ? 26f : esPatada ? 15f : 6.5f) // Sus jabs de ráfaga son veloces pero ligeros; su peligro está en la velocidad
            : (esEspecial ? 28f : esPatada ? 14f : 8f) * (esRivalElite ? 1.35f : 1f);
        float daño = esArturAtacando
            ? (esEspecial ? 46f : esPatada ? 25f : 16f) * (temporizadorVulnerableRival > 0f ? 1.25f : 1f)
            : dañoRivalBase;
        bool rompeGuardia = esPatada || esEspecial;

        // Mecánica de Blindaje Pesado de Krov: bloquea jabs frontales hasta que Artur rompe la guardia con Patada [K] / Especial o esquiva su embestida
        if (esArturAtacando && esRivalKrov && blindajeKrovActivo)
        {
            if (rompeGuardia)
            {
                RomperBlindajeKrov("¡BLINDAJE ROTO CON PATADA! — ¡VULNERABLE!");
            }
            else
            {
                defensor.posX += 14f;
                defensor.retroceso = 5f;
                hitStop = 0.03f;
                audio.ReproducirBloqueoGuardia();
                CrearTextoFlotante(defensor.posX, 158f, "BLINDAJE FÉRREO [USA PATADA K]", new Color(0.58f, 0.85f, 1f), 22f);
                defensor.vidaActual = Mathf.Max(1f, defensor.vidaActual - 2f);
                return;
            }
        }
        else if (esArturAtacando && esRivalKrov && temporizadorVulnerableRival <= 0f && !blindajeKrovActivo)
        {
            // Recupera su escudo tras terminar la ventana vulnerable
            blindajeKrovActivo = true;
        }

        if (esArturAtacando && temporizadorVulnerableRival > 0f)
        {
            CrearTextoFlotante(defensor.posX, 195f, "¡CASTIGO AL HUECO!", new Color(0.45f, 1f, 0.68f), 26f);
        }

        // Sistema Anti-Spam: si Salazar está en ventana de castigo por haber fallado su patada, NO puede cortar el combo de Artur
        int limiteComboAntesDeContra = (temporizadorVulnerableRival > 0f) ? 6 : (esRivalElite ? 3 : 5);
        if (esArturAtacando && !esEspecial)
        {
            golpesSeguidosRecibidosRival++;
            if (golpesSeguidosRecibidosRival >= limiteComboAntesDeContra && defensor.vidaActual > 25f)
            {
                golpesSeguidosRecibidosRival = 0;
                defensor.estado = EstadoLuchador.Bloqueando;
                defensor.tiempoEstado = 0.18f;
                defensor.duracionEstado = 0.18f;
                golpesComboPendientesIA = esRivalElite ? 2 : 1;
                temporizadorIA = 0.08f;
                atacante.posX -= 50f;
                audio.ReproducirBloqueoGuardia();
                CrearTextoFlotante(defensor.posX, 165f, "¡CONTRA-GUARDIA!", new Color(1f, 0.55f, 0.20f), 24f);
                return;
            }
        }
        else if (!esArturAtacando)
        {
            golpesSeguidosRecibidosRival = 0;
        }

        if (defensor.estado == EstadoLuchador.Bloqueando && !rompeGuardia)
        {
            daño *= 0.20f;
            defensor.posX += atacante.dir * 30f;
            defensor.retroceso = 7f;
            hitStop = 0.035f;
            audio.ReproducirBloqueoGuardia();
            CrearTextoFlotante(defensor.posX, 140f, $"BLOQUEADO (-{Mathf.RoundToInt(daño)})", new Color(0.45f, 0.82f, 1f), 22f);
            defensor.vidaActual = Mathf.Max(1f, defensor.vidaActual - daño);
            return;
        }

        if (defensor.estado == EstadoLuchador.Bloqueando && rompeGuardia)
            CrearTextoFlotante(defensor.posX, 175f, "¡GUARDIA ROTA!", new Color(1f, 0.55f, 0.15f), 28f);

        defensor.vidaActual = Mathf.Max(0f, defensor.vidaActual - daño);
        defensor.estado = EstadoLuchador.Aturdido;
        defensor.tiempoEstado = esEspecial ? 0.55f : esPatada ? 0.40f : 0.28f;
        defensor.duracionEstado = defensor.tiempoEstado;
        defensor.retroceso = esEspecial ? 42f : esPatada ? 26f : 16f;
        defensor.flashGolpe = 1f;
        defensor.posX += atacante.dir * (esEspecial ? 120f : esPatada ? 70f : 30f);

        artur.furia = Mathf.Clamp(artur.furia + (esArturAtacando ? 18f : 24f), 0f, 100f);

        // Sonido según el tipo de golpe (un solo sonido por impacto)
        if (esEspecial)
            audio.ReproducirRageArt();
        else if (esPatada)
            audio.ReproducirImpactoPatada();
        else
            audio.ReproducirImpactoPuno();

        hitStop = esEspecial ? 0.16f : esPatada ? 0.09f : 0.05f;
        intensidadShake = esEspecial ? 22f : esPatada ? 13f : 7f;
        if (destelloImpactoPantalla != null)
            destelloImpactoPantalla.color = new Color(1f, 0.92f, 0.65f, esEspecial ? 0.40f : 0.14f);

        Color colorDaño = esArturAtacando ? new Color(1f, 0.86f, 0.22f) : new Color(1f, 0.30f, 0.30f);
        CrearTextoFlotante(defensor.posX, 130f, $"-{Mathf.RoundToInt(daño)}", colorDaño, esEspecial ? 40f : 28f);

        if (esArturAtacando)
        {
            contadorComboArtur++;
            temporizadorCombo = 1.85f;
            if (contadorComboArtur >= 2 && textoCombo != null)
                textoCombo.text = $"{contadorComboArtur} HITS COMBO!\n<size=24><color=#FF5252>¡IMPARABLE!</color></size>";
        }

        if (defensor.vidaActual <= 0.01f)
        {
            defensor.vidaActual = 0f;
            defensor.estado = EstadoLuchador.KO;
            combateActivo = false;
            factorTiempo = 0.25f;
            temporizadorZoom = 1.6f;
            StartCoroutine(CorrutinaFinDePelea(esArturAtacando));
        }
    }

    private IEnumerator CorrutinaFinDePelea(bool ganoArtur)
    {
        ProceduralAudioManager audio = ProceduralAudioManager.AsegurarInstancia();
        audio.ActivarMusicaPelea(false);
        audio.ReproducirKO();
        intensidadShake = 24f;

        if (textoAnuncioCentral != null)
        {
            textoAnuncioCentral.gameObject.SetActive(true);
            textoAnuncioCentral.text = ganoArtur
                ? "<size=92><color=#FF5252>K.O.!</color></size>\n<size=44><color=#FFD54F>ARTUR JONES WINS</color></size>"
                : "<size=82><color=#FF5252>DERROTADO</color></size>";
        }

        yield return new WaitForSecondsRealtime(2.0f);

        if (ganoArtur)
        {
            // Guardar la salud restante de la pelea en la Barra de Vida real del mapa de Artur
            PlayerMovement movMapa = FindAnyObjectByType<PlayerMovement>();
            Health saludMapa = movMapa != null ? movMapa.GetComponent<Health>() : null;
            if (saludMapa != null)
            {
                int puntosRestantes = Mathf.Clamp(Mathf.CeilToInt((artur.vidaActual / artur.vidaMaxima) * saludMapa.VidaMaxima), 1, saludMapa.VidaMaxima);
                saludMapa.RestaurarVidaEspecifica(puntosRestantes);
            }

            if (enemigoMundoActual != null)
                enemigoMundoActual.Morir();

            EstaEnPelea = false;
            panelArena.SetActive(false);
        }
        else if (panelDerrota != null)
        {
            panelDerrota.SetActive(true);
        }
    }

    // =========================================================================
    // ANIMACIÓN ESQUELÉTICA
    // =========================================================================
    private Pose PoseGuardia(Luchador l)
    {
        float t = Time.unscaledTime;
        if (l.esArtur)
        {
            // Guardia pesada y amenazante: balanceo lento, hombros cargados, mentón abajo
            float respira = Mathf.Sin(t * 2.4f);
            return Pose.Crear(Mathf.Sin(t * 1.6f) * 3f, 147f + respira * 2.5f, 12f + respira * 1.2f, 7f, 42f, 118f, 22f, 132f, 48f, 12f, -54f, 12f);
        }

        // Matón: saltitos de boxeador
        float bote = Mathf.Abs(Mathf.Sin(t * 5.2f));
        return Pose.Crear(0f, 144f + bote * 5f, 9f, 4f, 38f, 122f, 20f, 128f, 46f, 12f + bote * 3f, -52f, 12f + bote * 3f);
    }

    private Pose CalcularPoseObjetivo(Luchador l)
    {
        Pose guardia = PoseGuardia(l);
        float p = l.duracionEstado > 0f ? Mathf.Clamp01(1f - l.tiempoEstado / l.duracionEstado) : 1f;

        switch (l.estado)
        {
            case EstadoLuchador.Caminando:
            {
                float w = l.faseCaminar;
                Pose c = guardia;
                c.pieDel = new Vector2(48f + Mathf.Sin(w) * 26f, 12f + Mathf.Max(0f, Mathf.Cos(w)) * 16f);
                c.pieTras = new Vector2(-54f - Mathf.Sin(w) * 26f, 12f + Mathf.Max(0f, -Mathf.Cos(w)) * 16f);
                c.caderaY -= Mathf.Abs(Mathf.Cos(w)) * 4f;
                c.caderaX += Mathf.Sin(w) * 4f;
                c.torso += 3f;
                return c;
            }

            case EstadoLuchador.Bloqueando:
                return Pose.Crear(-6f, 137f, 17f, 15f, 24f, 150f, 14f, 156f, 52f, 12f, -60f, 12f);

            case EstadoLuchador.Esquivando:
                return Pose.Crear(-28f, 126f, -14f, -8f, 40f, 120f, 20f, 136f, 38f, 12f, -74f, 12f);

            case EstadoLuchador.AtacandoPuno:
            {
                // Anticipación (retrae el puño) -> golpe recto con giro de cadera -> recuperación
                Pose carga = guardia;
                carga.hombroDel = 26f; carga.codoDel = 140f; carga.torso -= 4f; carga.caderaX -= 5f;
                Pose golpe = guardia;
                golpe.hombroDel = 93f; golpe.codoDel = 3f; golpe.torso = 25f; golpe.cabeza = 10f; golpe.caderaX = 18f;
                golpe.pieDel = new Vector2(70f, 12f); golpe.hombroTras = 16f; golpe.codoTras = 142f;
                return EvaluarSecuencia(p, new[] { guardia, carga, golpe, golpe, guardia }, new[] { 0f, 0.18f, 0.40f, 0.55f, 1f });
            }

            case EstadoLuchador.AtacandoPatada:
            {
                // Recoge la rodilla -> extiende la pierna con el cuerpo hacia atrás -> recoge -> guardia
                Pose recogida = guardia;
                recogida.caderaY = 146f; recogida.torso = 2f; recogida.pieDel = new Vector2(38f, 92f);
                Pose extendida = Pose.Crear(-12f, 152f, -20f, -4f, 70f, 40f, -30f, 70f, 188f, 150f, -40f, 12f);
                return EvaluarSecuencia(p, new[] { guardia, recogida, extendida, extendida, recogida, guardia }, new[] { 0f, 0.22f, 0.45f, 0.58f, 0.80f, 1f });
            }

            case EstadoLuchador.AtacandoEspecial:
            {
                // Se agacha cargando el brazo trasero -> gancho ascendente devastador
                Pose carga = Pose.Crear(-10f, 126f, 28f, 16f, 55f, 105f, -75f, 35f, 58f, 12f, -66f, 12f);
                Pose golpe = Pose.Crear(34f, 163f, -10f, -12f, 30f, 80f, 168f, -12f, 80f, 12f, -18f, 22f);
                return EvaluarSecuencia(p, new[] { guardia, carga, carga, golpe, golpe, guardia }, new[] { 0f, 0.28f, 0.42f, 0.55f, 0.74f, 1f });
            }

            case EstadoLuchador.Aturdido:
                return Pose.Crear(-20f, 141f, -24f, -22f, 15f, 30f, -12f, 28f, 30f, 12f, -76f, 12f);

            case EstadoLuchador.KO:
                return Pose.Crear(-10f, 140f, -14f, -25f, 150f, 10f, 165f, 5f, 40f, 12f, -40f, 12f);

            default:
                return guardia;
        }
    }

    private static Pose EvaluarSecuencia(float p, Pose[] poses, float[] tiempos)
    {
        if (p <= tiempos[0])
            return poses[0];

        for (int i = 0; i < tiempos.Length - 1; i++)
        {
            if (p <= tiempos[i + 1])
            {
                float tt = Mathf.InverseLerp(tiempos[i], tiempos[i + 1], p);
                tt = tt * tt * (3f - 2f * tt); // Suavizado (ease in-out)
                return Pose.Mezclar(poses[i], poses[i + 1], tt);
            }
        }
        return poses[poses.Length - 1];
    }

    private void AnimarLuchador(Luchador l, float dt)
    {
        if (l == null || l.raiz == null)
            return;

        // Velocidad horizontal en espacio local (para la inercia de la gabardina)
        if (dt > 0f)
        {
            l.velocidadX = (l.posX - l.posXAnterior) / dt * l.dir;
            l.posXAnterior = l.posX;
        }

        Pose objetivo = CalcularPoseObjetivo(l);
        if (!l.poseIniciada)
        {
            l.pose = objetivo;
            l.poseIniciada = true;
        }

        bool atacando = l.estado == EstadoLuchador.AtacandoPuno || l.estado == EstadoLuchador.AtacandoPatada || l.estado == EstadoLuchador.AtacandoEspecial;
        float rigidez = atacando ? 38f : 15f;
        l.pose = Pose.Mezclar(l.pose, objetivo, 1f - Mathf.Exp(-rigidez * dt));
        Pose p = l.pose;

        // Reacción física al golpe: la cabeza y el torso salen despedidos hacia atrás
        l.retroceso = Mathf.Lerp(l.retroceso, 0f, 1f - Mathf.Exp(-9f * dt));
        float torsoAng = p.torso - l.retroceso * 0.9f;
        float cabezaAng = p.cabeza - l.retroceso * 1.3f;
        float caderaX = p.caderaX - l.retroceso * 0.6f;

        l.raiz.anchoredPosition = new Vector2(l.posX, SueloY);
        Vector2 cadera = new Vector2(caderaX, p.caderaY);

        // Tronco y cabeza
        Colocar(l.torso, cadera, -torsoAng);
        Vector2 cuello = cadera + Rotar(new Vector2(8f, 140f), -torsoAng);
        Colocar(l.cabeza, cuello, -(torsoAng * 0.5f + cabezaAng));

        // Brazos (ángulos absolutos) unidos a los hombros del torso
        Vector2 hombroDel = cadera + Rotar(new Vector2(16f, 122f), -torsoAng);
        Vector2 hombroTras = cadera + Rotar(new Vector2(-14f, 126f), -torsoAng);
        Colocar(l.brazoDel, hombroDel, p.hombroDel);
        l.antebrazoDel.localRotation = Quaternion.Euler(0f, 0f, p.codoDel);
        Colocar(l.brazoTras, hombroTras, p.hombroTras);
        l.antebrazoTras.localRotation = Quaternion.Euler(0f, 0f, p.codoTras);

        // Piernas con cinemática inversa: los pies se plantan en el suelo
        AplicarIK(l.musloDel, l.espinillaDel, l.pieDel, cadera + new Vector2(10f, -6f), p.pieDel);
        AplicarIK(l.musloTras, l.espinillaTras, l.pieTras, cadera + new Vector2(-12f, -6f), p.pieTras);

        // Gabardina con inercia: ondea al moverse y al patear
        if (l.faldon != null)
        {
            float objetivoF = Mathf.Clamp(-l.velocidadX * 0.05f, -28f, 28f) + Mathf.Sin(Time.unscaledTime * 2.3f) * 3f + torsoAng * 0.3f;
            if (l.estado == EstadoLuchador.AtacandoPatada)
                objetivoF -= 24f;
            if (l.estado == EstadoLuchador.AtacandoEspecial)
                objetivoF -= 30f;
            l.anguloFaldon = Mathf.Lerp(l.anguloFaldon, objetivoF, 1f - Mathf.Exp(-6f * dt));
            Colocar(l.faldon, cadera + Rotar(new Vector2(-6f, 30f), -torsoAng), l.anguloFaldon);
        }

        // Sombra que se encoge al elevarse
        l.sombra.anchoredPosition = new Vector2(caderaX * 0.8f, 2f);
        float elevacion = Mathf.Clamp01((p.caderaY - 140f) / 30f);
        l.sombra.localScale = new Vector3(1.05f - elevacion * 0.15f, 1f, 1f);

        // Aura roja de furia
        if (l.imgAura != null)
        {
            float alfa = l.furia >= 100f ? 0.55f + Mathf.Sin(Time.unscaledTime * 9f) * 0.2f : l.furia / 100f * 0.18f;
            if (l.estado == EstadoLuchador.AtacandoEspecial)
                alfa = 0.95f;
            l.imgAura.color = new Color(1f, 1f, 1f, alfa);
            float esc = 1f + Mathf.Sin(Time.unscaledTime * 6f) * 0.04f;
            l.aura.localScale = new Vector3(esc, esc, 1f);
            l.aura.anchoredPosition = new Vector2(caderaX, 0f);
        }

        // Escudo de guardia (desactivado si usa hoja de sprites porque el sprite ya tiene su propia pose de bloqueo)
        if (l.escudo != null)
        {
            bool mostrarEscudo = (l.imgSpriteHoja == null) && (l.estado == EstadoLuchador.Bloqueando);
            l.escudo.color = new Color(1f, 1f, 1f, mostrarEscudo ? 0.6f : 0f);
            Colocar(l.rectEscudo, cadera + Rotar(new Vector2(72f, 72f), -torsoAng), -torsoAng);
        }

        // Destello rojo al recibir daño
        l.flashGolpe = Mathf.MoveTowards(l.flashGolpe, 0f, Time.unscaledDeltaTime * 6f);
        Color tinteFlash = Color.Lerp(Color.white, new Color(1f, 0.35f, 0.30f, 1f), l.flashGolpe);
        for (int i = 0; i < l.partes.Count; i++)
        {
            if (l.partes[i] != null)
                l.partes[i].color = l.tintes[i] * tinteFlash;
        }

        // Caída por K.O. o animación por hoja de sprites
        if (l.imgSpriteHoja != null && l.bancoSprites != null)
        {
            if (l.estado == EstadoLuchador.KO)
                l.tiempoKO += dt;
            else
                l.tiempoKO = 0f;

            l.cuerpo.localRotation = Quaternion.identity;
            l.cuerpo.anchoredPosition = Vector2.zero;
            ActualizarFrameSpriteHoja(l);
        }
        else if (l.estado == EstadoLuchador.KO)
        {
            l.tiempoKO += dt;
            float t = Mathf.Clamp01(l.tiempoKO / 0.6f);
            float caida = t * t * 84f;
            if (l.tiempoKO > 0.6f)
            {
                float tr = l.tiempoKO - 0.6f;
                caida = 84f - Mathf.Abs(Mathf.Sin(tr * 10f)) * 7f * Mathf.Exp(-tr * 5f);
            }
            l.cuerpo.localRotation = Quaternion.Euler(0f, 0f, caida);
            l.cuerpo.anchoredPosition = new Vector2(-t * 40f, 0f);
        }
        else
        {
            l.tiempoKO = 0f;
            l.cuerpo.localRotation = Quaternion.identity;
            l.cuerpo.anchoredPosition = Vector2.zero;
        }
    }

    private void ActualizarFrameSpriteHoja(Luchador l)
    {
        BancoSpritesHoja b = l.bancoSprites;
        Sprite[] lista = b.idle;
        int indice = 0;
        float progreso = l.duracionEstado > 0f ? Mathf.Clamp01(1f - l.tiempoEstado / l.duracionEstado) : 0f;

        switch (l.estado)
        {
            case EstadoLuchador.Idle:
                lista = b.idle;
                indice = Mathf.FloorToInt(Time.unscaledTime * 6f) % lista.Length;
                break;

            case EstadoLuchador.Caminando:
            case EstadoLuchador.Esquivando:
                lista = (l.velocidadX < -10f && b.retroceder != null && b.retroceder.Length > 0) ? b.retroceder : b.avanzar;
                indice = Mathf.FloorToInt(Mathf.Abs(l.faseCaminar) * 1.4f) % lista.Length;
                break;

            case EstadoLuchador.Bloqueando:
                lista = b.bloqueo;
                indice = Mathf.Min(lista.Length - 1, Mathf.FloorToInt(Time.unscaledTime * 8f) % lista.Length);
                break;

            case EstadoLuchador.AtacandoPuno:
                lista = b.puno;
                indice = Mathf.Clamp(Mathf.FloorToInt(progreso * lista.Length), 0, lista.Length - 1);
                break;

            case EstadoLuchador.AtacandoPatada:
            case EstadoLuchador.AtacandoEspecial:
                lista = b.patada;
                indice = Mathf.Clamp(Mathf.FloorToInt(progreso * lista.Length), 0, lista.Length - 1);
                break;

            case EstadoLuchador.Aturdido:
                lista = b.dano;
                indice = Mathf.Clamp(Mathf.FloorToInt(progreso * lista.Length), 0, lista.Length - 1);
                break;

            case EstadoLuchador.KO:
                lista = b.ko;
                float progKO = Mathf.Clamp01(l.tiempoKO / 0.95f);
                indice = Mathf.Clamp(Mathf.FloorToInt(progKO * lista.Length), 0, lista.Length - 1);
                break;
        }

        if (lista != null && lista.Length > 0)
        {
            Sprite sp = lista[Mathf.Clamp(indice, 0, lista.Length - 1)];
            if (sp != null)
            {
                l.imgSpriteHoja.sprite = sp;
                // Tamaño 100% fijo e idéntico (384x384) para AMBOS luchadores en TODOS los frames (nunca crece al golpear)
                l.rectSpriteHoja.sizeDelta = new Vector2(384f, 384f);

                // Al caer en K.O., asentar el cuerpo tumbado directamente sobre la sombra del suelo para que no flote
                if (l.estado == EstadoLuchador.KO)
                {
                    float progKO = Mathf.Clamp01(l.tiempoKO / 0.75f);
                    l.rectSpriteHoja.anchoredPosition = new Vector2(0f, -18f * progKO);
                    if (l.sombra != null)
                    {
                        l.sombra.anchoredPosition = new Vector2(0f, -8f * progKO);
                        l.sombra.localScale = new Vector3(Mathf.Lerp(1.05f, 1.55f, progKO), Mathf.Lerp(1f, 0.75f, progKO), 1f);
                    }
                }
                else
                {
                    l.rectSpriteHoja.anchoredPosition = Vector2.zero;
                }
            }
        }
    }

    private static Texture2D CargarTexturaHoja(string nombreRecurso, string nombreArchivo)
    {
        string[] rutas =
        {
            Path.Combine(Application.streamingAssetsPath, "Fighters/" + nombreArchivo),
            Path.Combine(Application.dataPath, "Resources/Fighters/" + nombreArchivo)
        };
        foreach (string ruta in rutas)
        {
            if (File.Exists(ruta))
            {
                byte[] bytes = File.ReadAllBytes(ruta);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (tex.LoadImage(bytes))
                {
                    tex.filterMode = FilterMode.Point;
                    tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    return tex;
                }
            }
        }
        return Resources.Load<Texture2D>("Fighters/" + nombreRecurso);
    }

    private static Sprite[] RecortarFilaAtlas(Texture2D tex, int filaDesdeArriba, int totalFilas, int cantidadFrames)
    {
        int cellW = tex.width / 8;
        int cellH = tex.height / totalFilas;
        int y = tex.height - (filaDesdeArriba + 1) * cellH;
        Sprite[] res = new Sprite[cantidadFrames];

        for (int c = 0; c < cantidadFrames; c++)
        {
            int x = c * cellW;
            res[c] = Sprite.Create(tex, new Rect(x, y, cellW, cellH), new Vector2(0.5f, 0.01f), 100f);
        }
        return res;
    }

    private static bool BancoValido(BancoSpritesHoja b)
    {
        return b != null && b.idle != null && b.idle.Length > 0 && b.idle[0] != null && b.idle[0].texture != null;
    }

    private static BancoSpritesHoja ObtenerBancoSpritesArtur()
    {
        if (BancoValido(bancoArturCache))
            return bancoArturCache;

        Texture2D tex = CargarTexturaHoja("Artur_Atlas_Grid", "Artur_Atlas_Grid.png");
        if (tex == null)
            return null;

        bancoArturCache = new BancoSpritesHoja
        {
            escalaPx   = 2.40f,
            idle       = RecortarFilaAtlas(tex, 0, 8, 4),
            avanzar    = RecortarFilaAtlas(tex, 1, 8, 4),
            retroceder = RecortarFilaAtlas(tex, 2, 8, 4),
            puno       = RecortarFilaAtlas(tex, 3, 8, 4),
            patada     = RecortarFilaAtlas(tex, 4, 8, 4),
            bloqueo    = RecortarFilaAtlas(tex, 5, 8, 4),
            dano       = RecortarFilaAtlas(tex, 6, 8, 4),
            ko         = RecortarFilaAtlas(tex, 7, 8, 5)
        };
        return bancoArturCache;
    }

    private static BancoSpritesHoja ObtenerBancoSpritesEnemigo(bool esPesado)
    {
        if (!esPesado && BancoValido(bancoEnemigo1Cache))
            return bancoEnemigo1Cache;
        if (esPesado && BancoValido(bancoEnemigo2Cache))
            return bancoEnemigo2Cache;

        if (!BancoValido(bancoEnemigo1Cache))
        {
            Texture2D tex1 = CargarTexturaHoja("Enemigo1_Atlas_Grid", "Enemigo1_Atlas_Grid.png");
            if (tex1 != null)
            {
                Sprite[] av1 = RecortarFilaAtlas(tex1, 1, 7, 5);
                bancoEnemigo1Cache = new BancoSpritesHoja
                {
                    escalaPx   = 2.40f,
                    idle       = RecortarFilaAtlas(tex1, 0, 7, 3),
                    avanzar    = av1,
                    retroceder = new Sprite[] { av1[4], av1[3], av1[2], av1[1], av1[0] },
                    puno       = RecortarFilaAtlas(tex1, 2, 7, 4),
                    patada     = RecortarFilaAtlas(tex1, 3, 7, 4),
                    bloqueo    = RecortarFilaAtlas(tex1, 4, 7, 4),
                    dano       = RecortarFilaAtlas(tex1, 5, 7, 4),
                    ko         = RecortarFilaAtlas(tex1, 6, 7, 8)
                };
            }
        }

        if (!BancoValido(bancoEnemigo2Cache))
        {
            Texture2D tex2 = CargarTexturaHoja("Enemigo2_Atlas_Grid", "Enemigo2_Atlas_Grid.png");
            if (tex2 != null)
            {
                Sprite[] av2 = RecortarFilaAtlas(tex2, 1, 7, 5);
                bancoEnemigo2Cache = new BancoSpritesHoja
                {
                    escalaPx   = 2.40f,
                    idle       = RecortarFilaAtlas(tex2, 0, 7, 3),
                    avanzar    = av2,
                    retroceder = new Sprite[] { av2[4], av2[3], av2[2], av2[1], av2[0] },
                    puno       = RecortarFilaAtlas(tex2, 2, 7, 4),
                    patada     = RecortarFilaAtlas(tex2, 3, 7, 4),
                    bloqueo    = RecortarFilaAtlas(tex2, 4, 7, 4),
                    dano       = RecortarFilaAtlas(tex2, 5, 7, 4),
                    ko         = RecortarFilaAtlas(tex2, 6, 7, 8)
                };
            }
        }

        return esPesado ? bancoEnemigo2Cache : bancoEnemigo1Cache;
    }

    private static BancoSpritesHoja ObtenerBancoSprites6x2(string nombreHoja, float escalaPx, bool fallbackPesado)
    {
        if (bancos6x2Cache.TryGetValue(nombreHoja, out BancoSpritesHoja cached) && BancoValido(cached))
            return cached;

        Texture2D tex = CargarTexturaHoja("Sprites/" + nombreHoja, "Sprites/" + nombreHoja + ".png");
        if (tex == null)
            tex = Resources.Load<Texture2D>("Sprites/" + nombreHoja);
        if (tex == null)
            return ObtenerBancoSpritesEnemigo(fallbackPesado);

        Sprite[] fila0 = RecortarFilaAtlas(tex, 0, 2, 6);
        Sprite[] fila1 = RecortarFilaAtlas(tex, 1, 2, 6);
        if (fila0 == null || fila0.Length < 6 || fila1 == null || fila1.Length < 6)
            return ObtenerBancoSpritesEnemigo(fallbackPesado);

        BancoSpritesHoja banco = new BancoSpritesHoja
        {
            escalaPx   = escalaPx,
            idle       = new Sprite[] { fila1[0] },
            avanzar    = new Sprite[] { fila0[2], fila0[3], fila0[4], fila0[5] },
            retroceder = new Sprite[] { fila0[5], fila0[4], fila0[3], fila0[2] },
            puno       = new Sprite[] { fila1[0], fila1[1], fila1[1], fila1[0] },
            patada     = new Sprite[] { fila1[0], fila1[2], fila1[2], fila1[0] },
            bloqueo    = new Sprite[] { fila1[3], fila1[3] },
            dano       = new Sprite[] { fila1[4], fila1[4] },
            ko         = new Sprite[] { fila1[4], fila1[5], fila1[5] }
        };
        bancos6x2Cache[nombreHoja] = banco;
        return banco;
    }

    private static void Colocar(RectTransform rt, Vector2 posicion, float anguloZ)
    {
        rt.anchoredPosition = posicion;
        rt.localRotation = Quaternion.Euler(0f, 0f, anguloZ);
    }

    private static Vector2 Rotar(Vector2 v, float grados)
    {
        float r = grados * Mathf.Deg2Rad;
        float c = Mathf.Cos(r);
        float s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    // Cinemática inversa de dos huesos (muslo + espinilla) con la rodilla siempre hacia delante
    private static void AplicarIK(RectTransform muslo, RectTransform espinilla, RectTransform pie, Vector2 cadera, Vector2 objetivo)
    {
        Vector2 d = objetivo - cadera;
        float dist = Mathf.Clamp(d.magnitude, 20f, LongMuslo + LongEspinilla - 0.5f);
        float a = Mathf.Atan2(d.y, d.x);
        float cosB = Mathf.Clamp((LongMuslo * LongMuslo + dist * dist - LongEspinilla * LongEspinilla) / (2f * LongMuslo * dist), -1f, 1f);
        float b = Mathf.Acos(cosB);

        Vector2 r1 = cadera + new Vector2(Mathf.Cos(a + b), Mathf.Sin(a + b)) * LongMuslo;
        Vector2 r2 = cadera + new Vector2(Mathf.Cos(a - b), Mathf.Sin(a - b)) * LongMuslo;
        Vector2 rodilla = r1.x >= r2.x ? r1 : r2;
        Vector2 tobillo = cadera + (d.sqrMagnitude > 0.01f ? d.normalized : Vector2.down) * dist;

        float phi1 = Mathf.Atan2(rodilla.y - cadera.y, rodilla.x - cadera.x) * Mathf.Rad2Deg;
        float phi2 = Mathf.Atan2(tobillo.y - rodilla.y, tobillo.x - rodilla.x) * Mathf.Rad2Deg;
        float zMuslo = phi1 + 90f;
        float zEspinilla = Mathf.DeltaAngle(phi1, phi2);

        Colocar(muslo, cadera, zMuslo);
        espinilla.localRotation = Quaternion.Euler(0f, 0f, zEspinilla);
        pie.localRotation = Quaternion.Euler(0f, 0f, -(zMuslo + zEspinilla));
    }

    private void ActualizarBarrasUI(float dtReal)
    {
        if (artur != null)
        {
            artur.vidaDiferida = Mathf.MoveTowards(artur.vidaDiferida, artur.vidaActual, dtReal * 28f);
            if (rellenoVidaArtur != null)
                rellenoVidaArtur.fillAmount = artur.vidaActual / artur.vidaMaxima;
            if (rellenoDiferidoArtur != null)
                rellenoDiferidoArtur.fillAmount = artur.vidaDiferida / artur.vidaMaxima;
            if (rellenoFuriaArtur != null)
                rellenoFuriaArtur.fillAmount = artur.furia / 100f;
            if (textoFuriaArtur != null)
            {
                textoFuriaArtur.text = artur.furia >= 100f
                    ? "<color=#FFD54F>¡FURIA AL 100%! PULSA [L] O [ESPACIO] PARA RAGE ART</color>"
                    : $"FURIA: {Mathf.RoundToInt(artur.furia)}%  —  Golpea para cargar";
            }
        }

        if (rival != null)
        {
            rival.vidaDiferida = Mathf.MoveTowards(rival.vidaDiferida, rival.vidaActual, dtReal * 28f);
            if (rellenoVidaEnemigo != null)
                rellenoVidaEnemigo.fillAmount = rival.vidaActual / rival.vidaMaxima;
            if (rellenoDiferidoEnemigo != null)
                rellenoDiferidoEnemigo.fillAmount = rival.vidaDiferida / rival.vidaMaxima;
        }
    }

    // =========================================================================
    // TEXTOS FLOTANTES Y UTILIDADES UI
    // =========================================================================
    private void CrearTextoFlotante(float x, float y, string texto, Color color, float tamFuente)
    {
        GameObject obj = new GameObject("Daño_Flotante", typeof(RectTransform));
        obj.transform.SetParent(contenedorEscenario, false);
        RectTransform r = obj.GetComponent<RectTransform>();
        r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(380f, 60f);

        // Limpiar signos '¡' que en algunas fuentes SDF por defecto dibujan un rectángulo vacío '□'
        if (!string.IsNullOrEmpty(texto) && texto.Contains("¡"))
            texto = texto.Replace("¡", "");

        TMP_Text tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.fontSize = tamFuente;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        StartCoroutine(AnimarTextoFlotante(r, tmp));
    }

    private IEnumerator AnimarTextoFlotante(RectTransform r, TMP_Text tmp)
    {
        float t = 0f;
        Vector2 inicio = r.anchoredPosition;
        Color colInicial = tmp.color;

        while (t < 0.7f)
        {
            t += Time.unscaledDeltaTime;
            if (r != null)
            {
                r.anchoredPosition = inicio + new Vector2(0f, t * 95f);
                float esc = t < 0.1f ? Mathf.Lerp(1.6f, 1f, t / 0.1f) : 1f; // "pop" inicial
                r.localScale = new Vector3(esc, esc, 1f);
            }
            if (tmp != null)
                tmp.color = new Color(colInicial.r, colInicial.g, colInicial.b, 1f - (t / 0.7f));
            yield return null;
        }

        if (r != null)
            Destroy(r.gameObject);
    }

    private GameObject CrearBloqueEscenario(Transform padre, string nombre, Vector2 pos, Vector2 tam, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = tam;
        Image img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private TMP_Text CrearTextoUI(Transform padre, string nombre, string contenido, Vector2 pos, Vector2 tam, float fontSize, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = tam;
        TMP_Text t = go.AddComponent<TextMeshProUGUI>();
        t.text = contenido;
        t.fontSize = fontSize;
        t.fontStyle = FontStyles.Bold;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        return t;
    }

    // =========================================================================
    // PINTADO PROCEDURAL DE SPRITES (iluminación noir: luz cálida frontal + contraluz azul)
    // =========================================================================
    private static Sprite CrearSprite(int w, int h, Pintor pintor)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = pintor(x + 0.5f, y + 0.5f);
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
    }

    private static float SdCaja(float px, float py, float cx, float cy, float hx, float hy, float r)
    {
        float qx = Mathf.Abs(px - cx) - hx + r;
        float qy = Mathf.Abs(py - cy) - hy + r;
        float exterior = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
        return exterior + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
    }

    private static float SdElipse(float px, float py, float cx, float cy, float rx, float ry)
    {
        float nx = (px - cx) / rx;
        float ny = (py - cy) / ry;
        return (Mathf.Sqrt(nx * nx + ny * ny) - 1f) * Mathf.Min(rx, ry);
    }

    private static float SdSegmento(float px, float py, float ax, float ay, float bx, float by)
    {
        Vector2 p = new Vector2(px - ax, py - ay);
        Vector2 ba = new Vector2(bx - ax, by - ay);
        float t = Mathf.Clamp01(Vector2.Dot(p, ba) / Vector2.Dot(ba, ba));
        return (p - ba * t).magnitude;
    }

    private static Color Mul(Color c, float f)
    {
        return new Color(c.r * f, c.g * f, c.b * f, c.a);
    }

    private static Color Iluminar(Color baseC, float u, float v, float d)
    {
        if (d > 0.5f)
            return Color.clear;

        float luz = Mathf.Lerp(0.55f, 1.15f, u * u * (3f - 2f * u)) * Mathf.Lerp(0.82f, 1.04f, v);
        Color c = Mul(baseC, luz);

        if (u < 0.18f)
        {
            float rim = (1f - u / 0.18f) * 0.30f;
            c.r += 0.22f * rim;
            c.g += 0.36f * rim;
            c.b += 0.60f * rim;
        }

        if (d > -1.8f)
            c = Color.Lerp(c, new Color(0.015f, 0.015f, 0.02f, 1f), Mathf.Clamp01((d + 1.8f) / 1.8f) * 0.9f);

        c.a = Mathf.Clamp01(0.5f - d);
        return c;
    }

    private static Sprite PintarSegmento(int w, int h, float radio, Color baseC, bool brilloCuero, Color? bandaInferior, float altoBanda, bool tatuaje)
    {
        return CrearSprite(w, h, (x, y) =>
        {
            float d = SdCaja(x, y, w * 0.5f, h * 0.5f, w * 0.5f - 1f, h * 0.5f - 1f, radio);
            if (d > 0.5f)
                return Color.clear;

            float u = x / w;
            float v = y / h;
            Color b = baseC;
            if (bandaInferior.HasValue && y < h * altoBanda)
                b = bandaInferior.Value;
            if (tatuaje && v > 0.35f && v < 0.80f && u > 0.30f && Mathf.Abs(Mathf.Sin(v * 26f + u * 6f)) < 0.18f)
                b = Mul(baseC, 0.40f);

            Color c = Iluminar(b, u, v, d);
            if (brilloCuero && u > 0.60f && u < 0.70f)
                c = Mul(c, 1.45f);
            return c;
        });
    }

    private static Sprite PintarPuno(Color guante, bool nudilleras, bool vendas)
    {
        const int w = 28, h = 28;
        return CrearSprite(w, h, (x, y) =>
        {
            float d = SdCaja(x, y, 14f, 14f, 12.5f, 12.5f, 8f);
            if (d > 0.5f)
                return Color.clear;

            Color b = guante;
            if (vendas && ((int)(y / 3f)) % 2 == 0)
                b = new Color(0.86f, 0.84f, 0.78f);
            // Los nudillos quedan en la parte inferior (apuntan al rival al extender el brazo)
            if (nudilleras && y < 9f && x > 4f && x < 24f)
                b = (((int)(x / 5f)) % 2 == 0) ? new Color(0.90f, 0.70f, 0.28f) : new Color(0.48f, 0.35f, 0.12f);
            return Iluminar(b, x / w, y / h, d);
        });
    }

    private static Sprite PintarPie(Color calzado, Color suela)
    {
        const int w = 44, h = 16;
        return CrearSprite(w, h, (x, y) =>
        {
            float d = SdCaja(x, y, 24f, 8f, 19f, 6.5f, 6f);
            if (d > 0.5f)
                return Color.clear;
            Color b = y < 4.5f ? suela : calzado;
            Color c = Iluminar(b, x / w, y / h, d);
            if (y > 9f && x > 26f && x < 38f)
                c = Mul(c, 1.6f); // brillo de la puntera
            return c;
        });
    }

    private static Sprite PintarTorso(bool esArtur, Color ropa)
    {
        const int w = 64, h = 104;
        return CrearSprite(w, h, (x, y) =>
        {
            float u = x / w;
            float v = y / h;
            // Silueta en V: hombros anchos y cintura estrecha
            float semiAncho = Mathf.Lerp(w * 0.40f, w * 0.48f, Mathf.SmoothStep(0.2f, 0.8f, v));
            float d = SdCaja(x, y, w * 0.5f, h * 0.5f, semiAncho, h * 0.5f - 1.5f, 14f);
            if (d > 0.5f)
                return Color.clear;

            Color b = ropa;
            if (esArtur)
            {
                // Abrigo oscuro con solapas marcadas y camisa negra abierta en el cuello (sin corbata)
                float distAb = Mathf.Abs(u - 0.72f);
                float semiAb = 0.045f + Mathf.Max(0f, v - 0.28f) * 0.18f;
                if (v > 0.22f && v < 0.94f && distAb < semiAb)
                {
                    b = new Color(0.13f, 0.13f, 0.15f); // Camisa negra interior
                    if (v > 0.78f && distAb < 0.045f)
                        b = new Color(0.68f, 0.52f, 0.44f); // Cuello abierto (piel)
                }
                else if (v > 0.25f && v < 0.94f && distAb < semiAb + 0.055f)
                {
                    b = Mul(ropa, 1.55f); // Solapas del abrigo
                }

                // Detalle personal de Mila: la foto/recuerdo asomando levemente en el bolsillo interior junto al corazón
                if (v > 0.56f && v < 0.63f && u > 0.56f && u < 0.64f)
                    b = new Color(0.82f, 0.74f, 0.62f);

                if (v > 0.15f && v < 0.21f)
                    b = (u > 0.67f && u < 0.77f) ? new Color(0.72f, 0.74f, 0.78f) : new Color(0.04f, 0.04f, 0.05f); // Cinturón oscuro con hebilla plateada
                if (v < 0.15f && Mathf.Abs(u - 0.72f) < 0.012f)
                    b = Mul(ropa, 0.5f);
                if (v > 0.88f && u < 0.45f)
                    b = Mul(ropa, 1.3f); // Cuello del abrigo
            }
            else
            {
                float distAb = Mathf.Abs(u - 0.70f);
                if (v < 0.92f && distAb < 0.12f)
                    b = new Color(0.82f, 0.80f, 0.74f); // camiseta
                if (v > 0.78f && v < 0.82f && u > 0.55f && u < 0.85f)
                    b = new Color(0.90f, 0.72f, 0.25f); // cadena de oro
                if (v > 0.12f && v < 0.17f)
                    b = new Color(0.05f, 0.05f, 0.06f);
            }
            return Iluminar(b, u, v, d);
        });
    }

    private static Sprite PintarCabeza(bool esArtur)
    {
        const int w = 64, h = 72;
        Color piel = esArtur ? new Color(0.78f, 0.64f, 0.54f) : new Color(0.66f, 0.47f, 0.36f);
        Color pelo = esArtur ? new Color(0.09f, 0.09f, 0.10f) : new Color(0.12f, 0.08f, 0.06f);

        return CrearSprite(w, h, (x, y) =>
        {
            float dCraneo = SdElipse(x, y, 30f, 45f, 20f, 23f);
            float dMandibula = SdCaja(x, y, 36f, 28f, 11f, 15f, 7f);
            float dNariz = SdSegmento(x, y, 47f, 44f, 52f, 36f) - 2.6f;
            float dCuello = SdCaja(x, y, 30f, 8f, 9f, 9f, 3f);
            float d = Mathf.Min(Mathf.Min(dCraneo, dMandibula), Mathf.Min(dNariz, dCuello));
            if (d > 0.5f)
                return Color.clear;

            Color b = piel;
            if (y < 15f)
                b = Mul(piel, 0.72f); // cuello en sombra
            if (SdElipse(x, y, 25f, 40f, 4f, 6f) < 0f)
                b = Mul(piel, 0.78f); // oreja

            if (esArtur)
            {
                // Cabello castaño oscuro muy profundo, algo largo y desordenado con mechones cayendo sobre la frente y nuca
                Color castanoOscuro = new Color(0.11f, 0.08f, 0.07f);
                Color reflejoCabello = new Color(0.22f, 0.16f, 0.14f);
                bool enMelenaSuperior = y > 50f - Mathf.Sin(x * 0.45f) * 3.5f;
                bool enNucaLarga = x < 24f && y > 22f && y < 58f;
                bool enMechonFrente = (x > 38f && x < 49f && y > 44f && Mathf.Abs(x - 43f - (56f - y) * 0.25f) < 2.4f);

                if (enMelenaSuperior || enNucaLarga || enMechonFrente)
                {
                    b = (((int)(x + y * 0.5f)) % 5 == 0) ? reflejoCabello : castanoOscuro;
                }

                // Barba completa ligeramente descuidada (mandíbula, mentón, patillas y bigote)
                bool enBarba = (y >= 13f && y <= 31f && x >= 24f) || (y >= 31f && y <= 41f && x >= 24f && x <= 33f) || (y >= 26f && y <= 31f && x >= 41f && x <= 50f);
                if (enBarba && !enNucaLarga)
                {
                    b = Color.Lerp(b, new Color(0.12f, 0.09f, 0.08f), 0.82f);
                }

                // Pequeña cicatriz en la ceja y pómulo
                if (SdSegmento(x, y, 42f, 54f, 45f, 41f) < 0.85f)
                    b = new Color(0.56f, 0.34f, 0.30f);
            }
            else
            {
                // Cabeza rapada con brillo y perilla
                if (dCraneo < 0f && y > 58f)
                    b = Mul(piel, 1.12f);
                if (y < 24f && y > 12f && x > 36f)
                    b = new Color(0.10f, 0.07f, 0.05f);
            }

            // Ceja gruesa fruncida y mirada entrecerrada
            if (x > 38f && x < 50f && Mathf.Abs(y - (51f - (x - 38f) * 0.22f)) < 1.6f)
                b = pelo;
            if (x > 41f && x < 48f && y > 45f && y < 47.5f)
                b = new Color(0.05f, 0.05f, 0.06f);
            if (esArtur && Mathf.Abs(x - 45.5f) < 0.9f && Mathf.Abs(y - 46.2f) < 0.8f)
                b = new Color(0.75f, 0.85f, 0.95f); // brillo frío en el ojo
            if (x > 43f && x < 49f && Mathf.Abs(y - 24.5f) < 0.7f)
                b = Mul(piel, 0.45f); // boca apretada

            return Iluminar(b, x / w, y / h, d);
        });
    }

    private static Sprite PintarSombrero()
    {
        const int w = 80, h = 40;
        return CrearSprite(w, h, (x, y) =>
        {
            float dAla = SdElipse(x, y, 40f, 9f, 38f, 5f);
            float dCopa = SdCaja(x, y, 38f, 21f, 19f, 12f, 7f);
            float d = Mathf.Min(dAla, dCopa);
            if (d > 0.5f)
                return Color.clear;

            Color b = new Color(0.07f, 0.07f, 0.08f);
            if (dCopa < 0f && y > 10f && y < 16f)
                b = new Color(0.40f, 0.04f, 0.06f); // cinta granate
            if (dCopa < 0f && y > 29f && Mathf.Abs(x - 38f) < 3f)
                b = Mul(b, 0.5f); // pellizco de la copa
            return Iluminar(b, x / w, y / h, d);
        });
    }

    private static Sprite PintarFaldon(Color ropa)
    {
        const int w = 64, h = 76;
        return CrearSprite(w, h, (x, y) =>
        {
            float u = x / w;
            float v = y / h;
            float semi = w * 0.30f + (1f - v) * w * 0.17f;
            float dx = Mathf.Abs(x - w * 0.5f) - semi;
            float bajo = 2f + Mathf.Sin(x * 0.5f) * 1.5f;
            float dy = Mathf.Max(bajo - y, y - (h - 1f));
            float d = Mathf.Max(dx, dy);
            if (d > 0.5f)
                return Color.clear;
            Color b = Mul(ropa, 0.85f + Mathf.Sin(u * 20f) * 0.08f); // pliegues
            return Iluminar(b, u, v, d);
        });
    }

    private static Sprite PintarAura()
    {
        const int w = 64, h = 80;
        return CrearSprite(w, h, (x, y) =>
        {
            float nx = (x - w * 0.5f) / (w * 0.5f);
            float ny = (y - h * 0.45f) / (h * 0.55f);
            float a = Mathf.Clamp01(1f - Mathf.Sqrt(nx * nx + ny * ny));
            a *= a;
            float ruido = Mathf.PerlinNoise(x * 0.15f, y * 0.12f);
            return new Color(0.85f, 0.06f + ruido * 0.10f, 0.05f, a * (0.6f + ruido * 0.4f));
        });
    }

    private static Sprite PintarSombra()
    {
        const int w = 64, h = 16;
        return CrearSprite(w, h, (x, y) =>
        {
            float nx = (x - w * 0.5f) / (w * 0.5f);
            float ny = (y - h * 0.5f) / (h * 0.5f);
            float a = Mathf.Clamp01(1f - Mathf.Sqrt(nx * nx + ny * ny));
            return new Color(0f, 0f, 0f, a * 0.65f);
        });
    }

    private static Sprite PintarEscudo()
    {
        const int w = 16, h = 64;
        return CrearSprite(w, h, (x, y) =>
        {
            float d = SdCaja(x, y, 8f, 32f, 7f, 31f, 7f);
            float a = Mathf.Clamp01(-d / 4f) * 0.8f;
            return new Color(0.35f, 0.75f, 1f, a);
        });
    }

    private static Sprite PintarFoco()
    {
        const int w = 64, h = 32;
        return CrearSprite(w, h, (x, y) =>
        {
            float nx = (x - w * 0.5f) / (w * 0.5f);
            float ny = (y - h * 0.3f) / (h * 0.7f);
            float a = Mathf.Clamp01(1f - Mathf.Sqrt(nx * nx + ny * ny));
            return new Color(0.75f, 0.85f, 1f, a * a);
        });
    }
}
