using System.Collections.Generic;
using UnityEngine;

// Generador de arte procedural Neo-Noir de alta nitidez (32 píxeles por metro, sin estiramiento)
// para la Estación de Metro Abandonada y el Tren de la Línea 04 (Acto II).
// Se ejecuta automáticamente en Awake() para que los sprites luzcan idénticos tanto al pulsar Play como al guardar Main.unity.
public class SubwayPropVisual : MonoBehaviour
{
    public enum TipoPieza
    {
        AndenSur = 0,
        AndenNorte = 1,
        FosoVias = 2,
        VagonTren = 3,
        PasarelaCruce = 4,
        BarandillaHierro = 5,
        ColumnaAzulejo = 6,
        Torniquetes = 7,
        CabinaControl = 8,
        BancoMetalico = 9,
        MaquinaExpendedora = 10,
        MapaRutasLuminoso = 11,
        CompuertaBlindada = 12,
        BocaMetroCalle = 13,
        HaloLuzRadial = 14,
        TuboFluorescente = 15,
        MuroAzulejoSubterraneo = 16
    }

    [SerializeField] private TipoPieza tipo = TipoPieza.AndenSur;
    [SerializeField] private Vector2 tamanoMetros = Vector2.one;
    [SerializeField] private Color colorTinte = Color.white;
    [SerializeField] private int ordenCapa = 0;

    private const float PPU = 28f;
    private static readonly Dictionary<string, Sprite> cacheSprites = new Dictionary<string, Sprite>();

    public void Configurar(TipoPieza tipoPieza, Vector2 tamano, int sortingOrder, Color? tinte = null)
    {
        tipo = tipoPieza;
        tamanoMetros = new Vector2(Mathf.Max(0.25f, tamano.x), Mathf.Max(0.25f, tamano.y));
        ordenCapa = sortingOrder;
        colorTinte = tinte ?? Color.white;
        AplicarVisual();
    }

    private void Awake()
    {
        AplicarVisual();
    }

    public void AplicarVisual()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = gameObject.AddComponent<SpriteRenderer>();

        sr.sortingOrder = ordenCapa;
        transform.localScale = Vector3.one;

        if (tipo == TipoPieza.HaloLuzRadial)
        {
            sr.sprite = ObtenerHaloRadial();
            sr.color = colorTinte;
            float escX = tamanoMetros.x / 4f;
            float escY = tamanoMetros.y / 4f;
            transform.localScale = new Vector3(escX, escY, 1f);
            return;
        }

        int w = Mathf.Clamp(Mathf.RoundToInt(tamanoMetros.x * PPU), 8, 1344);
        int h = Mathf.Clamp(Mathf.RoundToInt(tamanoMetros.y * PPU), 8, 512);
        string clave = $"{(int)tipo}_{w}x{h}";

        if (!cacheSprites.TryGetValue(clave, out Sprite sp) || sp == null)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

            PintarSegunTipo(tex, w, h, tipo);
            tex.Apply();

            sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), PPU);
            sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
            cacheSprites[clave] = sp;
        }

        sr.sprite = sp;
        sr.color = colorTinte;

        // Mantener cualquier BoxCollider2D sólido exactamente sincronizado con tamanoMetros
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null && !col.isTrigger)
        {
            col.size = tamanoMetros;
            col.offset = Vector2.zero;
        }
    }

    private static Sprite ObtenerHaloRadial()
    {
        const string clave = "HALO_RADIAL_128";
        if (cacheSprites.TryGetValue(clave, out Sprite sp) && sp != null)
            return sp;

        const int res = 128;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

        Vector2 centro = new Vector2((res - 1) * 0.5f, (res - 1) * 0.5f);
        float radioMax = res * 0.5f;

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), centro) / radioMax;
                float a = d >= 1f ? 0f : Mathf.Pow(1f - d, 2.35f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        sp = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), 32f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        cacheSprites[clave] = sp;
        return sp;
    }

    private static void PintarSegunTipo(Texture2D tex, int w, int h, TipoPieza t)
    {
        switch (t)
        {
            case TipoPieza.AndenSur:
                PintarAnden(tex, w, h, true);
                break;
            case TipoPieza.AndenNorte:
                PintarAnden(tex, w, h, false);
                break;
            case TipoPieza.FosoVias:
                PintarFosoYVias(tex, w, h);
                break;
            case TipoPieza.VagonTren:
                PintarVagonMetro25D(tex, w, h);
                break;
            case TipoPieza.PasarelaCruce:
                PintarPasarelaCruce(tex, w, h);
                break;
            case TipoPieza.BarandillaHierro:
                PintarBarandillaHierro(tex, w, h);
                break;
            case TipoPieza.ColumnaAzulejo:
                PintarColumnaEstacion(tex, w, h);
                break;
            case TipoPieza.Torniquetes:
                PintarTorniquetes(tex, w, h);
                break;
            case TipoPieza.CabinaControl:
                PintarCabinaControl(tex, w, h);
                break;
            case TipoPieza.BancoMetalico:
                PintarBancoMetalico(tex, w, h);
                break;
            case TipoPieza.MaquinaExpendedora:
                PintarMaquinaExpendedora(tex, w, h);
                break;
            case TipoPieza.MapaRutasLuminoso:
                PintarMapaLuminoso(tex, w, h);
                break;
            case TipoPieza.CompuertaBlindada:
                PintarCompuertaBlindada(tex, w, h);
                break;
            case TipoPieza.BocaMetroCalle:
                PintarBocaMetroCalle(tex, w, h);
                break;
            case TipoPieza.TuboFluorescente:
                PintarTuboFluorescente(tex, w, h);
                break;
            case TipoPieza.MuroAzulejoSubterraneo:
                PintarMuroSubterraneo(tex, w, h);
                break;
        }
    }

    // =========================================================================
    // 1. ANDENES DE BALDOSAS SUBTERRÁNEAS CON FRANJA TÁCTIL AMARILLA/NEGRA
    // =========================================================================
    private static void PintarAnden(Texture2D tex, int w, int h, bool bordePeligroArriba)
    {
        Color losaA = new Color(0.145f, 0.165f, 0.20f, 1f);
        Color losaB = new Color(0.130f, 0.150f, 0.185f, 1f);
        Color junta = new Color(0.085f, 0.095f, 0.12f, 1f);
        Color bordilloHormigon = new Color(0.24f, 0.26f, 0.30f, 1f);
        Color sombraBordillo = new Color(0.06f, 0.07f, 0.09f, 1f);
        Color amarilloPeligro = new Color(0.90f, 0.70f, 0.12f, 1f);
        Color negroPeligro = new Color(0.10f, 0.10f, 0.12f, 1f);

        int pasoBaldosa = 28; // 1 metro

        for (int y = 0; y < h; y++)
        {
            int distBorde = bordePeligroArriba ? (h - 1 - y) : y;

            for (int x = 0; x < w; x++)
            {
                // Bordillo de piedra del andén hacia el foso
                if (distBorde < 4)
                {
                    tex.SetPixel(x, y, distBorde == 0 ? sombraBordillo : bordilloHormigon);
                    continue;
                }

                // Franja amarilla y negra diagonal de precaución ("NO REBASAR LA LÍNEA")
                if (distBorde >= 4 && distBorde < 13)
                {
                    if (distBorde == 4 || distBorde == 12)
                    {
                        tex.SetPixel(x, y, sombraBordillo);
                    }
                    else
                    {
                        bool franjaAmarilla = (((x + distBorde * 2) / 9) % 2) == 0;
                        // Puntitos táctiles en relieve
                        bool relieve = (x % 4 == 0) && (distBorde % 3 == 0);
                        Color c = franjaAmarilla ? amarilloPeligro : negroPeligro;
                        if (relieve && franjaAmarilla)
                            c = new Color(1f, 0.84f, 0.28f, 1f);
                        tex.SetPixel(x, y, c);
                    }
                    continue;
                }

                // Cuadrícula de losas cerámicas sucias de estación subterránea
                int bx = x / pasoBaldosa;
                int by = y / pasoBaldosa;
                bool esJunta = (x % pasoBaldosa == 0) || (y % pasoBaldosa == 0);

                if (esJunta)
                {
                    tex.SetPixel(x, y, junta);
                    continue;
                }

                Color baseLosa = ((bx + by) % 2 == 0) ? losaA : losaB;
                int ruido = Hash2D(x, y);

                // Manchas húmedas y desgaste natural
                if (ruido < 18)
                    baseLosa = Mult(baseLosa, 0.84f);
                else if (ruido > 240)
                    baseLosa = Mult(baseLosa, 1.12f);

                // Sombra proyectada junto a los muros exteriores
                int distMuro = bordePeligroArriba ? y : (h - 1 - y);
                if (distMuro < 14)
                    baseLosa = Mult(baseLosa, Mathf.Lerp(0.58f, 1f, distMuro / 14f));

                tex.SetPixel(x, y, baseLosa);
            }
        }
    }

    // =========================================================================
    // 2. FOSO PROFUNDO CON GRAVA, TRAVIESAS EMPERNADAS, RIELES 3D Y TERCER RIEL
    // =========================================================================
    private static void PintarFosoYVias(Texture2D tex, int w, int h)
    {
        Color paredFoso = new Color(0.065f, 0.075f, 0.095f, 1f);
        Color gravaBase = new Color(0.085f, 0.09f, 0.105f, 1f);
        Color gravaOscura = new Color(0.045f, 0.05f, 0.06f, 1f);
        Color gravaClara = new Color(0.135f, 0.145f, 0.165f, 1f);
        Color charcoAceite = new Color(0.03f, 0.045f, 0.065f, 1f);

        Color maderaTraviesa = new Color(0.21f, 0.145f, 0.095f, 1f);
        Color maderaOscura = new Color(0.12f, 0.08f, 0.055f, 1f);
        Color placaHierro = new Color(0.26f, 0.28f, 0.32f, 1f);

        int yRielSur = Mathf.RoundToInt(h * 0.29f);
        int yRielNorte = Mathf.RoundToInt(h * 0.71f);
        int yTercerRiel = Mathf.RoundToInt(h * 0.84f);

        // 1. Fondo de balasto (grava triturada) y muro hundido bajo el andén norte
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // Pared vertical en sombra del foso bajo el Andén Norte (efecto 2.5D real)
                if (y >= h - 14)
                {
                    float f = (y - (h - 14)) / 14f;
                    Color pared = Mult(paredFoso, Mathf.Lerp(0.85f, 0.45f, f));
                    if (y == h - 7 && (x % 24 < 18))
                        pared = new Color(0.18f, 0.15f, 0.10f, 1f); // Cableado del túnel
                    tex.SetPixel(x, y, pared);
                    continue;
                }

                // Sombra junto al bordillo sur
                int r = Hash2D(x / 2, y / 2);
                Color c = r < 70 ? gravaOscura : (r > 195 ? gravaClara : gravaBase);

                // Manchas oscuras de grasa entre las vías
                float ondaAceite = Mathf.Sin(x * 0.035f) * 8f + Mathf.Cos(x * 0.09f) * 4f;
                if (Mathf.Abs(y - (h * 0.5f + ondaAceite)) < 7f && (Hash2D(x, y) < 165))
                    c = charcoAceite;

                if (y < 8)
                    c = Mult(c, 0.65f);

                tex.SetPixel(x, y, c);
            }
        }

        // 2. Traviesas de roble envejecido con placas de sujeción y pernos cada ~24px
        int pasoTraviesa = 26;
        int yMinTrav = Mathf.RoundToInt(h * 0.17f);
        int yMaxTrav = Mathf.RoundToInt(h * 0.82f);

        for (int tx = 14; tx < w - 10; tx += pasoTraviesa)
        {
            for (int y = yMinTrav; y <= yMaxTrav; y++)
            {
                for (int dx = -5; dx <= 5; dx++)
                {
                    int px = tx + dx;
                    if (px < 0 || px >= w) continue;

                    // Sombra derecha de cada traviesa
                    if (dx == 5)
                    {
                        tex.SetPixel(px, y, new Color(0.02f, 0.02f, 0.03f, 1f));
                        continue;
                    }

                    bool borde = (dx == -5 || dx == 4 || y == yMinTrav || y == yMaxTrav);
                    bool veta = ((y + tx) % 6 == 0);
                    Color cm = (borde || veta) ? maderaOscura : maderaTraviesa;

                    // Placas de acero y remaches donde apoyan los rieles
                    if (Mathf.Abs(y - yRielSur) <= 5 || Mathf.Abs(y - yRielNorte) <= 5)
                    {
                        cm = placaHierro;
                        if (Mathf.Abs(dx) == 3 && (Mathf.Abs(y - yRielSur) == 4 || Mathf.Abs(y - yRielNorte) == 4))
                            cm = new Color(0.62f, 0.66f, 0.72f, 1f); // Perno brillante
                    }

                    tex.SetPixel(px, y, cm);
                }
            }
        }

        // 3. Dos Rieles Continuos de Acero Laminado con relieve 3D (sombra, alma, cabeza pulida)
        int[] rieles = { yRielSur, yRielNorte };
        foreach (int ry in rieles)
        {
            for (int x = 0; x < w; x++)
            {
                PintarPixelSeguro(tex, w, h, x, ry - 3, new Color(0.03f, 0.03f, 0.04f, 1f)); // Sombra inferior
                PintarPixelSeguro(tex, w, h, x, ry - 2, new Color(0.24f, 0.27f, 0.32f, 1f)); // Patín del riel
                PintarPixelSeguro(tex, w, h, x, ry - 1, new Color(0.42f, 0.47f, 0.54f, 1f)); // Alma metálica
                PintarPixelSeguro(tex, w, h, x, ry,     new Color(0.76f, 0.82f, 0.88f, 1f)); // Brillo superior de acero
                PintarPixelSeguro(tex, w, h, x, ry + 1, new Color(0.55f, 0.60f, 0.68f, 1f)); // Borde norte
                PintarPixelSeguro(tex, w, h, x, ry + 2, new Color(0.16f, 0.18f, 0.22f, 1f));
            }
        }

        // 4. Tercer Riel Electrificado (cubierta protectora amarilla industrial con aisladores cerámicos)
        for (int x = 10; x < w - 10; x++)
        {
            bool aislador = (x % 52) < 5;
            Color cSup = aislador ? new Color(0.78f, 0.82f, 0.86f, 1f) : new Color(0.76f, 0.56f, 0.12f, 1f);
            Color cInf = aislador ? new Color(0.42f, 0.46f, 0.50f, 1f) : new Color(0.46f, 0.32f, 0.08f, 1f);
            PintarPixelSeguro(tex, w, h, x, yTercerRiel - 1, new Color(0.04f, 0.04f, 0.05f, 1f));
            PintarPixelSeguro(tex, w, h, x, yTercerRiel,     cInf);
            PintarPixelSeguro(tex, w, h, x, yTercerRiel + 1, cSup);
        }
    }

    // =========================================================================
    // 3. VAGÓN DE METRO SERIE L-04 EN PERSPECTIVA 2.5D (VENTANAS, CABINA, BOGIES, TECHO AC)
    // =========================================================================
    private static void PintarVagonMetro25D(Texture2D tex, int w, int h)
    {
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, Color.clear);

        int margenIzq = 10;
        int margenDer = w - 12;
        int ySombraBase = 3;
        int yBogieTop = 18;
        int yFaldones = 22;
        int yTechoInicio = Mathf.RoundToInt(h * 0.66f);
        int yTechoFin = h - 5;

        Color sombraSuelo = new Color(0.01f, 0.015f, 0.02f, 0.78f);
        Color aceroOscuro = new Color(0.18f, 0.21f, 0.25f, 1f);
        Color aceroMedio = new Color(0.30f, 0.35f, 0.40f, 1f);
        Color aceroClaro = new Color(0.45f, 0.50f, 0.56f, 1f);
        Color franjaLinea04 = new Color(0.10f, 0.52f, 0.62f, 1f);
        Color oxido = new Color(0.40f, 0.23f, 0.14f, 1f);
        Color cristalOscuro = new Color(0.06f, 0.09f, 0.13f, 1f);
        Color luzEmergenciaInt = new Color(0.42f, 0.14f, 0.12f, 1f);
        Color marcoVentana = new Color(0.12f, 0.14f, 0.17f, 1f);

        // 1. Sombra proyectada bajo el vagón y bogies con ruedas de acero sobre los rieles
        for (int y = ySombraBase; y <= yFaldones; y++)
        {
            for (int x = margenIzq + 4; x < margenDer - 4; x++)
            {
                tex.SetPixel(x, y, sombraSuelo);
            }
        }

        int[] centrosBogie = { margenIzq + 68, margenDer - 78 };
        foreach (int bx in centrosBogie)
        {
            for (int y = 5; y <= yBogieTop + 3; y++)
            {
                for (int x = bx - 38; x <= bx + 38; x++)
                {
                    if (x < 0 || x >= w) continue;
                    // Dos ruedas de acero por bogie
                    float dRueda1 = Vector2.Distance(new Vector2(x, y), new Vector2(bx - 22, 11));
                    float dRueda2 = Vector2.Distance(new Vector2(x, y), new Vector2(bx + 22, 11));
                    if (dRueda1 <= 9.5f || dRueda2 <= 9.5f)
                    {
                        float d = Mathf.Min(dRueda1, dRueda2);
                        Color cr = d > 7.2f ? new Color(0.55f, 0.60f, 0.66f, 1f) : (d < 3f ? aceroClaro : new Color(0.12f, 0.14f, 0.17f, 1f));
                        tex.SetPixel(x, y, cr);
                    }
                    else if (y >= 11 && y <= 18 && Mathf.Abs(x - bx) <= 34)
                    {
                        tex.SetPixel(x, y, new Color(0.14f, 0.16f, 0.19f, 1f)); // Bastidor de suspensión
                    }
                }
            }
        }

        // Enganches / topes (couplers) en ambos extremos del tren
        for (int y = 18; y <= 30; y++)
        {
            for (int x = 2; x < margenIzq + 4; x++)
                tex.SetPixel(x, y, new Color(0.15f, 0.16f, 0.18f, 1f));
            for (int x = margenDer - 4; x < w - 2; x++)
                tex.SetPixel(x, y, new Color(0.15f, 0.16f, 0.18f, 1f));
        }

        // 2. Cuerpo lateral del vagón (alzado frontal 2.5D: faldón, chapa acanalada, franja Línea 04, puertas y ventanas)
        for (int y = yBogieTop; y < yTechoInicio; y++)
        {
            // Ligero morro aerodinámico inclinado en la cabina derecha
            int inclinacionCabina = (y > yBogieTop + 14) ? ((y - (yBogieTop + 14)) / 5) : 0;
            int xMaxFila = margenDer - inclinacionCabina;

            for (int x = margenIzq; x <= xMaxFila; x++)
            {
                bool bordeExt = (x == margenIzq || x == xMaxFila || y == yBogieTop || y == yTechoInicio - 1);
                if (bordeExt)
                {
                    tex.SetPixel(x, y, new Color(0.08f, 0.10f, 0.12f, 1f));
                    continue;
                }

                Color c = aceroMedio;

                // Faldón inferior oscuro con estrías de acero inoxidable
                if (y < yBogieTop + 12)
                {
                    c = (y % 3 == 0) ? aceroOscuro : new Color(0.24f, 0.27f, 0.31f, 1f);
                }
                // Franja corporativa "LÍNEA 04" turquesa desgastada con filete amarillo
                else if (y >= yBogieTop + 13 && y <= yBogieTop + 21)
                {
                    c = (y == yBogieTop + 13) ? new Color(0.82f, 0.66f, 0.18f, 1f) : franjaLinea04;
                }
                // Chapa superior con nervaduras horizontales
                else if (y >= yTechoInicio - 8)
                {
                    c = (y == yTechoInicio - 3) ? aceroClaro : aceroMedio;
                }

                // Juntas verticales de paneles remachados
                if ((x - margenIzq) % 64 == 0)
                    c = Mult(c, 0.72f);

                // Manchas realistas de óxido y humedad subterránea
                int hOx = Hash2D(x / 3, y / 2);
                if (hOx < 20 && ((x * 7 + y * 3) % 19 < 7))
                    c = Color.Lerp(c, oxido, 0.65f);

                tex.SetPixel(x, y, c);
            }
        }

        // 3. Dos puertas correderas dobles de pasajeros (una entreabierta mostrando el interior oscuro)
        int[] centrosPuertas = { margenIzq + Mathf.RoundToInt((w - 60) * 0.27f), margenIzq + Mathf.RoundToInt((w - 60) * 0.63f) };
        int yPuertaMin = yBogieTop + 4;
        int yPuertaMax = yTechoInicio - 7;

        for (int p = 0; p < centrosPuertas.Length; p++)
        {
            int cx = centrosPuertas[p];
            bool entreabierta = (p == 0);
            for (int y = yPuertaMin; y <= yPuertaMax; y++)
            {
                for (int x = cx - 22; x <= cx + 22; x++)
                {
                    if (x <= margenIzq || x >= margenDer) continue;

                    // Hueco central oscuro si la puerta está forzada/entreabierta
                    if (entreabierta && Mathf.Abs(x - cx) <= 4)
                    {
                        Color hueco = (y == yPuertaMin + 1)
                            ? new Color(0.85f, 0.68f, 0.14f, 1f) // Umbral amarillo
                            : (Mathf.Abs(x - cx) == 0 && y > yPuertaMin + 8 ? new Color(0.65f, 0.58f, 0.20f, 1f) : new Color(0.03f, 0.04f, 0.06f, 1f));
                        tex.SetPixel(x, y, hueco);
                        continue;
                    }

                    bool marco = (x == cx - 22 || x == cx + 22 || y == yPuertaMin || y == yPuertaMax || Mathf.Abs(x - cx) == (entreabierta ? 5 : 0));
                    if (marco)
                    {
                        tex.SetPixel(x, y, marcoVentana);
                        continue;
                    }

                    // Ventanillas altas de las hojas de la puerta
                    bool ventPuerta = (y >= yBogieTop + 26 && y <= yTechoInicio - 13) &&
                                      ((x >= cx - 17 && x <= cx - (entreabierta ? 8 : 4)) || (x >= cx + (entreabierta ? 8 : 4) && x <= cx + 17));
                    if (ventPuerta)
                        tex.SetPixel(x, y, ((x + y) % 13 == 0) ? new Color(0.18f, 0.25f, 0.32f, 1f) : cristalOscuro);
                    else
                        tex.SetPixel(x, y, new Color(0.26f, 0.30f, 0.35f, 1f));
                }
            }
        }

        // 4. Ventanas panorámicas del vagón con siluetas de barras interiores y tenue luz roja de emergencia
        int yVentMin = yBogieTop + 25;
        int yVentMax = yTechoInicio - 11;
        for (int vx = margenIzq + 20; vx < margenDer - 58; vx += 44)
        {
            // Evitar solapar con las 2 puertas dobles
            if (Mathf.Abs(vx + 16 - centrosPuertas[0]) < 38 || Mathf.Abs(vx + 16 - centrosPuertas[1]) < 38)
                continue;

            for (int y = yVentMin; y <= yVentMax; y++)
            {
                for (int x = vx; x <= vx + 32; x++)
                {
                    bool marco = (x == vx || x == vx + 32 || y == yVentMin || y == yVentMax);
                    if (marco)
                    {
                        tex.SetPixel(x, y, marcoVentana);
                        continue;
                    }

                    Color cv = Color.Lerp(cristalOscuro, luzEmergenciaInt, (y - yVentMin) / (float)(yVentMax - yVentMin) * 0.45f);
                    // Barra vertical interior / reflejo diagonal de cristal agrietado
                    if (x == vx + 16)
                        cv = new Color(0.32f, 0.34f, 0.38f, 1f);
                    else if ((x - vx) + (y - yVentMin) == 22 || (x - vx) + (y - yVentMin) == 23)
                        cv = new Color(0.22f, 0.30f, 0.38f, 1f);

                    tex.SetPixel(x, y, cv);
                }
            }
        }

        // 5. Cabina del conductor en el extremo derecho (parabrisas blindado y pilotos rojos encendidos)
        int xCabInicio = margenDer - 44;
        for (int y = yVentMin - 2; y <= yVentMax + 1; y++)
        {
            int incl = (y - (yBogieTop + 14)) / 5;
            for (int x = xCabInicio; x <= margenDer - incl - 3; x++)
            {
                bool marco = (x == xCabInicio || x == margenDer - incl - 3 || y == yVentMin - 2 || y == yVentMax + 1);
                tex.SetPixel(x, y, marco ? marcoVentana : new Color(0.08f, 0.14f, 0.18f, 1f));
            }
        }
        // Faros rojos de cola / posición en ambos extremos
        for (int dy = 0; dy < 5; dy++)
        {
            for (int dx = 0; dx < 5; dx++)
            {
                PintarPixelSeguro(tex, w, h, margenDer - 7 + dx, yBogieTop + 15 + dy, new Color(0.95f, 0.16f, 0.16f, 1f));
                PintarPixelSeguro(tex, w, h, margenIzq + 3 + dx, yBogieTop + 15 + dy, new Color(0.85f, 0.14f, 0.14f, 1f));
            }
        }

        // 6. Techo curvado en perspectiva 2.5D con costillas longitudinales y 2 equipos de Aire Acondicionado (HVAC)
        for (int y = yTechoInicio; y <= yTechoFin; y++)
        {
            float t = (y - yTechoInicio) / (float)Mathf.Max(1, yTechoFin - yTechoInicio);
            int recorteX = Mathf.RoundToInt(t * 12f);
            for (int x = margenIzq + recorteX; x <= margenDer - recorteX; x++)
            {
                bool borde = (y == yTechoFin || x == margenIzq + recorteX || x == margenDer - recorteX);
                if (borde)
                {
                    tex.SetPixel(x, y, new Color(0.10f, 0.12f, 0.15f, 1f));
                    continue;
                }

                // Sombreado cilíndrico del techo metálico + nervaduras
                float curvaLuz = 1.08f - Mathf.Abs(t - 0.32f) * 0.48f;
                Color ct = Mult(new Color(0.28f, 0.32f, 0.37f, 1f), curvaLuz);
                if (y % 5 == 0)
                    ct = Mult(ct, 0.84f);

                if (Hash2D(x / 4, y / 3) < 28)
                    ct = Color.Lerp(ct, oxido, 0.45f);

                tex.SetPixel(x, y, ct);
            }
        }

        // Unidades de ventilación HVAC sobre el techo con dos rejillas circulares de ventilador cada una
        int[] centrosHVAC = { Mathf.RoundToInt(w * 0.34f), Mathf.RoundToInt(w * 0.68f) };
        int yHvacMin = yTechoInicio + 7;
        int yHvacMax = yTechoFin - 7;
        foreach (int hx in centrosHVAC)
        {
            for (int y = yHvacMin; y <= yHvacMax; y++)
            {
                for (int x = hx - 36; x <= hx + 36; x++)
                {
                    if (x < 0 || x >= w || y < 0 || y >= h) continue;
                    bool marco = (x == hx - 36 || x == hx + 36 || y == yHvacMin || y == yHvacMax);
                    if (marco)
                    {
                        tex.SetPixel(x, y, new Color(0.12f, 0.14f, 0.17f, 1f));
                        continue;
                    }

                    float cy = (yHvacMin + yHvacMax) * 0.5f;
                    float rMax = (yHvacMax - yHvacMin) * 0.38f;
                    float dFan1 = Vector2.Distance(new Vector2(x, y), new Vector2(hx - 16, cy));
                    float dFan2 = Vector2.Distance(new Vector2(x, y), new Vector2(hx + 16, cy));
                    if (dFan1 <= rMax || dFan2 <= rMax)
                    {
                        bool rejilla = ((x + y) % 3 == 0);
                        tex.SetPixel(x, y, rejilla ? new Color(0.18f, 0.20f, 0.24f, 1f) : new Color(0.06f, 0.07f, 0.09f, 1f));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(0.34f, 0.38f, 0.43f, 1f));
                    }
                }
            }
        }
    }

    // =========================================================================
    // 4. PASARELA INDUSTRIAL DE CRUCE SOBRE LAS VÍAS
    // =========================================================================
    private static void PintarPasarelaCruce(Texture2D tex, int w, int h)
    {
        Color madera = new Color(0.27f, 0.19f, 0.12f, 1f);
        Color maderaOsc = new Color(0.16f, 0.11f, 0.07f, 1f);
        Color aceroBorde = new Color(0.32f, 0.36f, 0.42f, 1f);
        Color amarillo = new Color(0.88f, 0.68f, 0.14f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // Bordes laterales metálicos con franjas de seguridad y pernos
                if (x < 7 || x >= w - 7)
                {
                    bool franja = ((y / 8) % 2) == 0;
                    tex.SetPixel(x, y, (x <= 1 || x >= w - 2) ? new Color(0.08f, 0.09f, 0.11f, 1f) : (franja ? amarillo : aceroBorde));
                    continue;
                }

                // Rampas metálicas biseladas en los extremos Norte y Sur que apoyan en cada andén
                if (y < 10 || y >= h - 10)
                {
                    bool estria = (y % 3 == 0);
                    tex.SetPixel(x, y, estria ? Mult(aceroBorde, 0.78f) : aceroBorde);
                    continue;
                }

                // Tablones horizontales gruesos claveteados sobre las vías
                bool juntaTablon = (y % 11 == 0);
                Color c = juntaTablon ? maderaOsc : madera;
                if (!juntaTablon && (x == 13 || x == w - 14) && (y % 11 == 5))
                    c = new Color(0.60f, 0.64f, 0.70f, 1f); // Remache
                else if (Hash2D(x, y) < 28)
                    c = Mult(c, 0.88f);

                tex.SetPixel(x, y, c);
            }
        }
    }

    // =========================================================================
    // 5. BARANDILLA DE HIERRO FORJADO (TRANSPARENTE ENTRE BARROTES PARA VER LAS VÍAS Y EL TREN)
    // =========================================================================
    private static void PintarBarandillaHierro(Texture2D tex, int w, int h)
    {
        Color hierroClaro = new Color(0.36f, 0.42f, 0.48f, 1f);
        Color hierroOsc = new Color(0.14f, 0.17f, 0.21f, 1f);
        Color amarilloPasamanos = new Color(0.76f, 0.60f, 0.16f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                tex.SetPixel(x, y, Color.clear);

                bool pasamanosSup = (y >= h - 4 && y <= h - 1);
                bool travesanoMed = (y >= h / 2 - 1 && y <= h / 2 + 1);
                bool postePrincipal = (x % 42 < 4) || x < 4 || x >= w - 4;
                bool barroteFino = (x % 14 < 2);

                if (pasamanosSup)
                    tex.SetPixel(x, y, y == h - 2 ? amarilloPasamanos : hierroClaro);
                else if (postePrincipal)
                    tex.SetPixel(x, y, hierroClaro);
                else if (travesanoMed || barroteFino)
                    tex.SetPixel(x, y, hierroOsc);
            }
        }
    }

    // =========================================================================
    // 6. MOBILIARIO DE ESTACIÓN (COLUMNAS, TORNIQUETES, CABINAS, BANCOS, EXPENDEDORA, COMPUERTA Y BOCA DE CALLE)
    // =========================================================================
    private static void PintarColumnaEstacion(Texture2D tex, int w, int h)
    {
        Color zocalo = new Color(0.14f, 0.16f, 0.19f, 1f);
        Color azulejo = new Color(0.16f, 0.34f, 0.38f, 1f);
        Color junta = new Color(0.09f, 0.18f, 0.21f, 1f);
        Color hormigonSup = new Color(0.24f, 0.27f, 0.32f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x < 2 || x >= w - 2 || y < 2 || y >= h - 2)
                {
                    tex.SetPixel(x, y, new Color(0.06f, 0.07f, 0.09f, 1f));
                    continue;
                }
                if (y < 10)
                    tex.SetPixel(x, y, zocalo);
                else if (y > h - 12)
                    tex.SetPixel(x, y, hormigonSup);
                else if (x % 7 == 0 || y % 7 == 0)
                    tex.SetPixel(x, y, junta);
                else
                    tex.SetPixel(x, y, x < 6 ? Mult(azulejo, 1.22f) : (x > w - 6 ? Mult(azulejo, 0.75f) : azulejo));
            }
        }
    }

    private static void PintarTorniquetes(Texture2D tex, int w, int h)
    {
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, Color.clear);

        int numCuerpos = 4;
        int sep = w / numCuerpos;
        Color inox = new Color(0.46f, 0.52f, 0.58f, 1f);
        Color inoxOsc = new Color(0.20f, 0.24f, 0.29f, 1f);

        for (int i = 0; i < numCuerpos; i++)
        {
            int cx = i * sep + 8;
            // Pedestal de acero inoxidable del torniquete
            for (int y = 2; y < h - 2; y++)
            {
                for (int x = cx; x < cx + 11 && x < w; x++)
                {
                    bool borde = (x == cx || x == cx + 10 || y == 2 || y == h - 3);
                    Color c = borde ? inoxOsc : inox;
                    // Lector LED verde/rojo en la parte frontal
                    if (y >= h - 9 && y <= h - 6 && x >= cx + 3 && x <= cx + 7)
                        c = (i == 1) ? new Color(0.20f, 0.92f, 0.45f, 1f) : new Color(0.92f, 0.18f, 0.20f, 1f);
                    tex.SetPixel(x, y, c);
                }
            }

            // Barras metálicas del trípode entre pedestales
            if (i < numCuerpos - 1)
            {
                for (int x = cx + 11; x < cx + sep - 2 && x < w; x++)
                {
                    PintarPixelSeguro(tex, w, h, x, h / 2, new Color(0.65f, 0.70f, 0.76f, 1f));
                    PintarPixelSeguro(tex, w, h, x, h / 2 - 1, inoxOsc);
                }
            }
        }
    }

    private static void PintarCabinaControl(Texture2D tex, int w, int h)
    {
        Color chapa = new Color(0.18f, 0.23f, 0.28f, 1f);
        Color mostrador = new Color(0.30f, 0.34f, 0.39f, 1f);
        Color cristal = new Color(0.10f, 0.22f, 0.28f, 1f);
        Color monitor = new Color(0.22f, 0.88f, 0.72f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool borde = (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2);
                if (borde)
                {
                    tex.SetPixel(x, y, new Color(0.07f, 0.09f, 0.12f, 1f));
                    continue;
                }

                // Mostrador frontal y zócalo metálico
                if (y < h * 0.38f)
                {
                    tex.SetPixel(x, y, (y > h * 0.30f) ? mostrador : ((x % 12 == 0) ? Mult(chapa, 0.75f) : chapa));
                    continue;
                }

                // Ventanal con malla de seguridad y monitor CRT encendido dentro
                if (y < h - 8 && x > 6 && x < w - 6)
                {
                    if (x == w / 3 || x == (w * 2) / 3)
                    {
                        tex.SetPixel(x, y, chapa);
                        continue;
                    }
                    // Monitor encendido dentro de la cabina
                    if (x >= 16 && x <= 34 && y >= h * 0.48f && y <= h * 0.74f)
                    {
                        tex.SetPixel(x, y, (y % 3 == 0) ? Mult(monitor, 0.75f) : monitor);
                        continue;
                    }
                    Color cv = ((x + y) % 8 == 0) ? Mult(cristal, 1.28f) : cristal;
                    tex.SetPixel(x, y, cv);
                    continue;
                }

                tex.SetPixel(x, y, mostrador);
            }
        }
    }

    private static void PintarBancoMetalico(Texture2D tex, int w, int h)
    {
        Color metal = new Color(0.32f, 0.37f, 0.43f, 1f);
        Color separador = new Color(0.14f, 0.17f, 0.21f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (y < 3)
                {
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0.45f));
                    continue;
                }
                bool marco = (x <= 1 || x >= w - 2 || y == 3 || y >= h - 4);
                bool asientoDiv = (x == w / 4 || x == w / 2 || x == (w * 3) / 4);
                if (marco || asientoDiv)
                    tex.SetPixel(x, y, separador);
                else
                    tex.SetPixel(x, y, ((x + y) % 3 == 0) ? Mult(metal, 0.85f) : metal);
            }
        }
    }

    private static void PintarMaquinaExpendedora(Texture2D tex, int w, int h)
    {
        Color carcasa = new Color(0.14f, 0.20f, 0.26f, 1f);
        Color vitrina = new Color(0.18f, 0.56f, 0.68f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2)
                    tex.SetPixel(x, y, new Color(0.06f, 0.08f, 0.11f, 1f));
                else if (x >= 5 && x <= w - 12 && y >= 10 && y <= h - 7)
                    tex.SetPixel(x, y, (y % 6 == 0) ? new Color(0.08f, 0.12f, 0.16f, 1f) : vitrina);
                else if (x >= w - 9 && x <= w - 5 && y >= h / 2 && y <= h / 2 + 8)
                    tex.SetPixel(x, y, new Color(0.95f, 0.30f, 0.22f, 1f));
                else
                    tex.SetPixel(x, y, carcasa);
            }
        }
    }

    private static void PintarMapaLuminoso(Texture2D tex, int w, int h)
    {
        Color marco = new Color(0.14f, 0.17f, 0.22f, 1f);
        Color fondoPanel = new Color(0.86f, 0.89f, 0.92f, 1f);
        Color linea04 = new Color(0.08f, 0.62f, 0.76f, 1f);
        Color lineaRoja = new Color(0.84f, 0.18f, 0.22f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x < 3 || x >= w - 3 || y < 3 || y >= h - 3)
                {
                    tex.SetPixel(x, y, marco);
                    continue;
                }

                Color c = fondoPanel;
                if (Mathf.Abs(y - h / 2) <= 1 && x > 8 && x < w - 8)
                    c = linea04;
                else if (Mathf.Abs((x - w / 3) - (y - h / 3)) <= 1 && x > 10 && x < w - 10)
                    c = lineaRoja;

                if (Mathf.Abs(y - h / 2) <= 2 && (x % 16 == 0) && x > 10 && x < w - 10)
                    c = new Color(0.10f, 0.12f, 0.16f, 1f); // Nodos de estación

                tex.SetPixel(x, y, c);
            }
        }
    }

    private static void PintarCompuertaBlindada(Texture2D tex, int w, int h)
    {
        Color marcoPesado = new Color(0.14f, 0.17f, 0.21f, 1f);
        Color aceroPuerta = new Color(0.26f, 0.34f, 0.40f, 1f);
        Color amarillo = new Color(0.88f, 0.68f, 0.14f, 1f);
        Color negro = new Color(0.10f, 0.11f, 0.13f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x < 5 || x >= w - 5 || y < 4 || y >= h - 4)
                {
                    tex.SetPixel(x, y, marcoPesado);
                    continue;
                }

                // Franja inferior de advertencia biológica/forense
                if (y >= 4 && y < 12)
                {
                    bool fr = (((x + y) / 6) % 2) == 0;
                    tex.SetPixel(x, y, fr ? amarillo : negro);
                    continue;
                }

                // Junta central acorazada y cerrojos hidráulicos
                if (Mathf.Abs(x - w / 2) <= 2)
                {
                    tex.SetPixel(x, y, negro);
                    continue;
                }
                if ((y == h / 2 - 4 || y == h / 2 + 6) && Mathf.Abs(x - w / 2) <= 14)
                {
                    tex.SetPixel(x, y, new Color(0.58f, 0.64f, 0.70f, 1f)); // Barras de cierre
                    continue;
                }

                // Mirilla blindada estrecha
                if (y >= h - 18 && y <= h - 11 && ((x >= 14 && x <= w / 2 - 10) || (x >= w / 2 + 10 && x <= w - 14)))
                {
                    tex.SetPixel(x, y, new Color(0.08f, 0.18f, 0.22f, 1f));
                    continue;
                }

                tex.SetPixel(x, y, aceroPuerta);
            }
        }
    }

    private static void PintarBocaMetroCalle(Texture2D tex, int w, int h)
    {
        Color pretilPiedra = new Color(0.22f, 0.26f, 0.31f, 1f);
        Color barandaTeal = new Color(0.10f, 0.42f, 0.50f, 1f);
        Color amarilloPeldaño = new Color(0.84f, 0.68f, 0.16f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // Murete exterior en U que rodea el hueco de la escalera subterránea
                bool mureteLat = (x < 9 || x >= w - 9);
                bool mureteFondo = (y < 8);
                if (mureteLat || mureteFondo)
                {
                    bool baranda = (x >= 3 && x <= 6) || (x >= w - 7 && x <= w - 4) || (y >= 3 && y <= 5);
                    tex.SetPixel(x, y, baranda ? barandaTeal : pretilPiedra);
                    continue;
                }

                // Peldaños que se hunden progresivamente hacia la oscuridad subterránea
                float prof = 1f - ((y - 8f) / Mathf.Max(1f, h - 8f)); // arriba (entrada desde acera) -> abajo (hondo)
                int numEscalon = (h - 1 - y) / 7;
                bool filoEscalon = ((h - 1 - y) % 7) == 0;

                float luz = Mathf.Clamp(0.24f - numEscalon * 0.032f, 0.025f, 0.26f);
                Color c = new Color(luz, luz + 0.015f, luz + 0.03f, 1f);
                if (filoEscalon && prof < 0.72f)
                    c = Color.Lerp(c, amarilloPeldaño, 0.55f * (1f - prof));

                tex.SetPixel(x, y, c);
            }
        }
    }

    private static void PintarTuboFluorescente(Texture2D tex, int w, int h)
    {
        Color soporte = new Color(0.18f, 0.21f, 0.26f, 1f);
        Color tubo = new Color(0.88f, 0.97f, 1f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x < 4 || x >= w - 4 || y == 0 || y == h - 1)
                    tex.SetPixel(x, y, soporte);
                else
                    tex.SetPixel(x, y, tubo);
            }
        }
    }

    private static void PintarMuroSubterraneo(Texture2D tex, int w, int h)
    {
        Color hormigonSup = new Color(0.26f, 0.31f, 0.37f, 1f);
        Color azulejoMuro = new Color(0.14f, 0.26f, 0.31f, 1f);
        Color junta = new Color(0.08f, 0.14f, 0.18f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (y >= h - 4 || y <= 1 || x <= 1 || x >= w - 2)
                    tex.SetPixel(x, y, hormigonSup);
                else if (x % 10 == 0 || y % 6 == 0)
                    tex.SetPixel(x, y, junta);
                else
                    tex.SetPixel(x, y, azulejoMuro);
            }
        }
    }

    private static void PintarPixelSeguro(Texture2D tex, int w, int h, int x, int y, Color c)
    {
        if (x >= 0 && x < w && y >= 0 && y < h)
            tex.SetPixel(x, y, c);
    }

    private static Color Mult(Color c, float f)
    {
        return new Color(Mathf.Clamp01(c.r * f), Mathf.Clamp01(c.g * f), Mathf.Clamp01(c.b * f), c.a);
    }

    private static int Hash2D(int x, int y)
    {
        int h = (x * 374761393) ^ (y * 668265263);
        h = (h ^ (h >> 13)) * 1274126177;
        return (h ^ (h >> 16)) & 0xFF;
    }
}
