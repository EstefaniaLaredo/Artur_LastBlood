using System.Collections.Generic;
using UnityEngine;

// Generador de arte procedural Neo-Noir 2.5D de alta nitidez (28 píxeles por metro, sin estiramiento)
// para el "Casino & Hotel Sangre Real" (Acto II - Etapa 3).
// Pinta mármol negro con vetas doradas, alfombras rojas imperiales con filigrana de oro, mesas de ruleta con rueda y tapete,
// mesas semicirculares de Blackjack/Póker VIP, máquinas tragamonedas iluminadas, barra de cócteles, columnas, Caja Fuerte VIP y ventanales.
public class CasinoPropVisual : MonoBehaviour
{
    public enum TipoPiezaCasino
    {
        SueloMarmolNegro = 0,
        AlfombraRojaReal = 1,
        MuroCaobaOro = 2,
        MesaRuleta = 3,
        MesaBlackjackVIP = 4,
        MaquinaTragamonedas = 5,
        BarraCoctel = 6,
        SillonTerciopelo = 7,
        ColumnaMarmolOro = 8,
        CajaFuerteVIP = 9,
        EscritorioVIP = 10,
        VentanalAticoNeon = 11
    }

    [SerializeField] private TipoPiezaCasino tipo = TipoPiezaCasino.SueloMarmolNegro;
    [SerializeField] private Vector2 tamanoMetros = Vector2.one;
    [SerializeField] private Color colorTinte = Color.white;
    [SerializeField] private int ordenCapa = 0;

    private const float PPU = 28f;
    private static readonly Dictionary<string, Sprite> cacheSprites = new Dictionary<string, Sprite>();

    public void Configurar(TipoPiezaCasino tipoPieza, Vector2 tamano, int sortingOrder, Color? tinte = null)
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

        int w = Mathf.Clamp(Mathf.RoundToInt(tamanoMetros.x * PPU), 8, 1480);
        int h = Mathf.Clamp(Mathf.RoundToInt(tamanoMetros.y * PPU), 8, 920);
        string clave = $"CASINO_{(int)tipo}_{w}x{h}";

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

        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null && !col.isTrigger)
        {
            col.size = tamanoMetros;
            col.offset = Vector2.zero;
        }
    }

    private static void PintarSegunTipo(Texture2D tex, int w, int h, TipoPiezaCasino t)
    {
        switch (t)
        {
            case TipoPiezaCasino.SueloMarmolNegro:
                PintarSueloMarmol(tex, w, h);
                break;
            case TipoPiezaCasino.AlfombraRojaReal:
                PintarAlfombraRoja(tex, w, h);
                break;
            case TipoPiezaCasino.MuroCaobaOro:
                PintarMuroCasino(tex, w, h);
                break;
            case TipoPiezaCasino.MesaRuleta:
                PintarMesaRuleta(tex, w, h);
                break;
            case TipoPiezaCasino.MesaBlackjackVIP:
                PintarMesaBlackjack(tex, w, h);
                break;
            case TipoPiezaCasino.MaquinaTragamonedas:
                PintarTragamonedas(tex, w, h);
                break;
            case TipoPiezaCasino.BarraCoctel:
                PintarBarraCoctel(tex, w, h);
                break;
            case TipoPiezaCasino.SillonTerciopelo:
                PintarSillonTerciopelo(tex, w, h);
                break;
            case TipoPiezaCasino.ColumnaMarmolOro:
                PintarColumnaOro(tex, w, h);
                break;
            case TipoPiezaCasino.CajaFuerteVIP:
                PintarCajaFuerteVIP(tex, w, h);
                break;
            case TipoPiezaCasino.EscritorioVIP:
                PintarEscritorioVIP(tex, w, h);
                break;
            case TipoPiezaCasino.VentanalAticoNeon:
                PintarVentanalAtico(tex, w, h);
                break;
        }
    }

    // 1. Suelo de mármol obsidiana pulido con sutil junta dorada Art-Deco
    private static void PintarSueloMarmol(Texture2D tex, int w, int h)
    {
        Color marmolA = new Color(0.065f, 0.055f, 0.075f, 1f);
        Color marmolB = new Color(0.082f, 0.068f, 0.092f, 1f);
        Color juntaOro = new Color(0.24f, 0.18f, 0.09f, 1f);
        Color veta = new Color(0.12f, 0.10f, 0.14f, 1f);

        int paso = 32;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x % paso == 0 || y % paso == 0)
                {
                    tex.SetPixel(x, y, juntaOro);
                    continue;
                }
                int bx = x / paso;
                int by = y / paso;
                Color c = ((bx + by) % 2 == 0) ? marmolA : marmolB;

                // Veta diagonal suave de mármol
                if (((x + y * 2 + bx * 7) % 29) == 0 && Hash2D(x, y) < 150)
                    c = veta;

                tex.SetPixel(x, y, c);
            }
        }
    }

    // 2. Alfombra Roja Imperial "Sangre Real" con doble cenefa dorada y rombos de terciopelo carmesí
    private static void PintarAlfombraRoja(Texture2D tex, int w, int h)
    {
        Color carmesi = new Color(0.46f, 0.07f, 0.11f, 1f);
        Color carmesiOsc = new Color(0.34f, 0.045f, 0.08f, 1f);
        Color oroBrillante = new Color(0.90f, 0.72f, 0.22f, 1f);
        Color oroOsc = new Color(0.58f, 0.44f, 0.12f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int distBorde = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                if (distBorde <= 1)
                {
                    tex.SetPixel(x, y, oroOsc);
                }
                else if (distBorde == 3 || distBorde == 4 || distBorde == 7)
                {
                    tex.SetPixel(x, y, ((x + y) % 2 == 0) ? oroBrillante : oroOsc);
                }
                else
                {
                    // Patrón Art-Deco de rombos imperiales en el tejido carmesí
                    int rx = Mathf.Abs((x % 24) - 12);
                    int ry = Mathf.Abs((y % 24) - 12);
                    bool romboOro = (rx + ry == 9);
                    bool sombraTejido = (rx + ry < 9);
                    tex.SetPixel(x, y, romboOro ? oroOsc : (sombraTejido ? carmesi : carmesiOsc));
                }
            }
        }
    }

    // 3. Muros lujosos de caoba oscura y moldura dorada superior
    private static void PintarMuroCasino(Texture2D tex, int w, int h)
    {
        Color molduraOro = new Color(0.76f, 0.58f, 0.18f, 1f);
        Color caoba = new Color(0.24f, 0.10f, 0.11f, 1f);
        Color panelOsc = new Color(0.15f, 0.06f, 0.07f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2)
                    tex.SetPixel(x, y, molduraOro);
                else if (x % 14 == 0 || y == 4 || y == h - 5)
                    tex.SetPixel(x, y, panelOsc);
                else
                    tex.SetPixel(x, y, caoba);
            }
        }
    }

    // 4. Mesa de Ruleta Imperial (rueda giratoria de caoba/oro a la izquierda + paño verde con casillas rojas/negras y fichas)
    private static void PintarMesaRuleta(Texture2D tex, int w, int h)
    {
        Color sombra = new Color(0f, 0f, 0f, 0.50f);
        Color caoba = new Color(0.34f, 0.15f, 0.09f, 1f);
        Color oro = new Color(0.92f, 0.74f, 0.22f, 1f);
        Color panoVerde = new Color(0.09f, 0.38f, 0.24f, 1f);
        Color casillaRoja = new Color(0.78f, 0.14f, 0.16f, 1f);
        Color casillaNegra = new Color(0.10f, 0.11f, 0.14f, 1f);

        Vector2 centroRueda = new Vector2(h * 0.56f, h * 0.52f);
        float radioExt = Mathf.Min(h * 0.36f, 20f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (y < 3)
                {
                    tex.SetPixel(x, y, sombra);
                    continue;
                }

                // Marco exterior redondeado de caoba pulida
                bool borde = (x < 5 || x >= w - 5 || y < 7 || y >= h - 4);
                if (borde)
                {
                    bool filoOro = (x == 4 || x == w - 5 || y == 6 || y == h - 4);
                    tex.SetPixel(x, y, filoOro ? oro : caoba);
                    continue;
                }

                // Cilindro de la Ruleta a la izquierda
                float dRueda = Vector2.Distance(new Vector2(x, y), centroRueda);
                if (dRueda <= radioExt)
                {
                    if (dRueda > radioExt - 3.5f)
                    {
                        tex.SetPixel(x, y, caoba);
                    }
                    else if (dRueda > radioExt * 0.45f)
                    {
                        float ang = Mathf.Atan2(y - centroRueda.y, x - centroRueda.x) * Mathf.Rad2Deg + 180f;
                        int sector = Mathf.FloorToInt(ang / 20f);
                        tex.SetPixel(x, y, sector == 0 ? panoVerde : ((sector % 2 == 0) ? casillaRoja : casillaNegra));
                    }
                    else
                    {
                        // Cruceta central dorada de la ruleta
                        bool aspa = (Mathf.Abs(x - Mathf.RoundToInt(centroRueda.x)) <= 1 || Mathf.Abs(y - Mathf.RoundToInt(centroRueda.y)) <= 1);
                        tex.SetPixel(x, y, aspa ? oro : new Color(0.22f, 0.12f, 0.08f, 1f));
                    }
                    continue;
                }

                // Tapete verde con parrilla de apuestas (1..36) a la derecha de la rueda
                Color c = panoVerde;
                int xGridMin = Mathf.RoundToInt(h * 0.96f);
                int xGridMax = w - 12;
                int yGridMin = 12;
                int yGridMax = h - 9;

                if (x >= xGridMin && x <= xGridMax && y >= yGridMin && y <= yGridMax)
                {
                    int gx = x - xGridMin;
                    int gy = y - yGridMin;
                    int pasoCol = Mathf.Max(5, (xGridMax - xGridMin) / 8);
                    int pasoFila = Mathf.Max(4, (yGridMax - yGridMin) / 3);

                    if (gx % pasoCol == 0 || gy % pasoFila == 0 || x == xGridMax || y == yGridMax)
                    {
                        c = new Color(0.85f, 0.88f, 0.80f, 1f); // Líneas blancas/doradas del tapete
                    }
                    else
                    {
                        int col = gx / pasoCol;
                        int fila = gy / pasoFila;
                        c = ((col + fila) % 2 == 0) ? casillaRoja : casillaNegra;
                    }
                }

                // Montoncitos de fichas doradas en las esquinas de la mesa
                if ((Vector2.Distance(new Vector2(x, y), new Vector2(w - 9, h - 7)) <= 2.6f) ||
                    (Vector2.Distance(new Vector2(x, y), new Vector2(xGridMin - 4, 11)) <= 2.6f))
                {
                    c = oro;
                }

                tex.SetPixel(x, y, c);
            }
        }
    }

    // 5. Mesa Semicircular de Blackjack / Póker VIP con cartas blancas y fichas
    private static void PintarMesaBlackjack(Texture2D tex, int w, int h)
    {
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, Color.clear);

        Vector2 centroArco = new Vector2(w * 0.5f, h - 6f);
        float rx = w * 0.47f;
        float ry = h - 10f;

        Color caoba = new Color(0.32f, 0.13f, 0.09f, 1f);
        Color tapete = new Color(0.11f, 0.34f, 0.26f, 1f);
        Color oro = new Color(0.92f, 0.74f, 0.22f, 1f);
        Color carta = new Color(0.95f, 0.95f, 0.92f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (y > h - 4) continue;
                float nx = (x - centroArco.x) / rx;
                float ny = (centroArco.y - y) / ry;
                float distElipse = nx * nx + ny * ny;

                if (ny >= -0.05f && distElipse <= 1.0f)
                {
                    if (distElipse >= 0.78f || y >= h - 7)
                    {
                        tex.SetPixel(x, y, caoba); // Reposabrazos acolchado de madera/cuero
                    }
                    else if (Mathf.Abs(distElipse - 0.50f) < 0.045f)
                    {
                        tex.SetPixel(x, y, oro); // Arco dorado de seguro "BLACKJACK PAYS 3 TO 2"
                    }
                    else
                    {
                        Color c = tapete;
                        // Naipes repartidos sobre el tapete
                        if ((y >= h / 2 - 3 && y <= h / 2 + 2) && ((x >= w / 3 - 2 && x <= w / 3 + 2) || (x >= w / 2 - 2 && x <= w / 2 + 2) || (x >= (w * 2) / 3 - 2 && x <= (w * 2) / 3 + 2)))
                            c = carta;
                        tex.SetPixel(x, y, c);
                    }
                }
            }
        }
    }

    // 6. Hilera de Máquinas Tragamonedas doradas y carmesí ("777")
    private static void PintarTragamonedas(Texture2D tex, int w, int h)
    {
        Color carcasaOro = new Color(0.68f, 0.50f, 0.14f, 1f);
        Color cuerpoCarmesi = new Color(0.38f, 0.08f, 0.14f, 1f);
        Color rodilloBlanco = new Color(0.94f, 0.92f, 0.85f, 1f);
        Color simboloRojo = new Color(0.92f, 0.16f, 0.20f, 1f);

        int numMaquinas = Mathf.Max(1, h / 28);
        int altoMaq = h / numMaquinas;

        for (int y = 0; y < h; y++)
        {
            int ly = y % altoMaq;
            for (int x = 0; x < w; x++)
            {
                if (ly <= 1 || ly >= altoMaq - 2 || x <= 1 || x >= w - 2)
                {
                    tex.SetPixel(x, y, new Color(0.12f, 0.08f, 0.06f, 1f));
                    continue;
                }
                if (x <= 4 || x >= w - 5 || ly == 2 || ly == altoMaq - 3)
                {
                    tex.SetPixel(x, y, carcasaOro);
                    continue;
                }
                // Pantalla luminosa de 3 rodillos
                if (x >= 7 && x <= w - 8 && ly >= altoMaq / 3 && ly <= (altoMaq * 2) / 3 + 2)
                {
                    bool divRodillo = (x == w / 3 || x == (w * 2) / 3);
                    bool siete = (ly == altoMaq / 2 && !divRodillo);
                    tex.SetPixel(x, y, divRodillo ? carcasaOro : (siete ? simboloRojo : rodilloBlanco));
                }
                else
                {
                    tex.SetPixel(x, y, cuerpoCarmesi);
                }
            }
        }
    }

    // 7. Barra de Cócteles "Sangre Real" de caoba con botellas retroiluminadas en ámbar
    private static void PintarBarraCoctel(Texture2D tex, int w, int h)
    {
        Color caoba = new Color(0.30f, 0.12f, 0.08f, 1f);
        Color encimera = new Color(0.46f, 0.20f, 0.12f, 1f);
        Color laton = new Color(0.86f, 0.68f, 0.20f, 1f);
        Color botellaRoja = new Color(0.82f, 0.14f, 0.18f, 1f);
        Color botellaAmbar = new Color(0.95f, 0.68f, 0.18f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2)
                    tex.SetPixel(x, y, laton);
                else if (y <= 5)
                    tex.SetPixel(x, y, caoba);
                else if (y >= h - 8 && (x % 9 >= 3 && x % 9 <= 6) && x > 8 && x < w - 8)
                    tex.SetPixel(x, y, ((x / 9) % 2 == 0) ? botellaRoja : botellaAmbar); // Reserva 1984 y licores
                else
                    tex.SetPixel(x, y, (y % 7 == 0) ? caoba : encimera);
            }
        }
    }

    // 8. Sillón VIP de terciopelo rojo con ribetes de oro
    private static void PintarSillonTerciopelo(Texture2D tex, int w, int h)
    {
        Color terciopelo = new Color(0.56f, 0.10f, 0.16f, 1f);
        Color respaldo = new Color(0.38f, 0.06f, 0.10f, 1f);
        Color oro = new Color(0.82f, 0.64f, 0.18f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2)
                    tex.SetPixel(x, y, oro);
                else if (y >= h - 8 || x < 6 || x >= w - 6)
                    tex.SetPixel(x, y, respaldo);
                else if (x == w / 3 || x == (w * 2) / 3)
                    tex.SetPixel(x, y, respaldo);
                else
                    tex.SetPixel(x, y, terciopelo);
            }
        }
    }

    // 9. Columna de mármol negro y capiteles de oro
    private static void PintarColumnaOro(Texture2D tex, int w, int h)
    {
        Color oro = new Color(0.88f, 0.70f, 0.22f, 1f);
        Color marmol = new Color(0.14f, 0.12f, 0.16f, 1f);
        Color estria = new Color(0.24f, 0.20f, 0.26f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (y < 6 || y >= h - 6 || x <= 2 || x >= w - 3)
                    tex.SetPixel(x, y, (x == 0 || x == w - 1 || y == 0 || y == h - 1) ? new Color(0.42f, 0.30f, 0.08f, 1f) : oro);
                else
                    tex.SetPixel(x, y, (x % 5 == 0) ? estria : marmol);
            }
        }
    }

    // 10. Caja Fuerte VIP Acorazada de 4 Dígitos (Acero negro, timón dorado de 4 radios y teclado digital)
    private static void PintarCajaFuerteVIP(Texture2D tex, int w, int h)
    {
        Color aceroOsc = new Color(0.12f, 0.14f, 0.18f, 1f);
        Color aceroPuerta = new Color(0.20f, 0.23f, 0.28f, 1f);
        Color marcoOro = new Color(0.86f, 0.68f, 0.20f, 1f);
        Color pantalla = new Color(0.10f, 0.38f, 0.44f, 1f);

        Vector2 timon = new Vector2(w * 0.36f, h * 0.50f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3)
                {
                    tex.SetPixel(x, y, aceroOsc);
                    continue;
                }
                if (x == 4 || x == w - 5 || y == 4 || y == h - 5)
                {
                    tex.SetPixel(x, y, marcoOro);
                    continue;
                }

                // Timón giratorio dorado de bóveda a la izquierda
                float dT = Vector2.Distance(new Vector2(x, y), timon);
                if (Mathf.Abs(dT - 8.5f) <= 1.4f || (dT <= 8.5f && (Mathf.Abs(x - timon.x) <= 1f || Mathf.Abs(y - timon.y) <= 1f)))
                {
                    tex.SetPixel(x, y, marcoOro);
                    continue;
                }

                // Panel electrónico de 4 dígitos a la derecha
                if (x >= w * 0.60f && x <= w * 0.84f && y >= h * 0.30f && y <= h * 0.72f)
                {
                    bool visor = (y >= h * 0.56f && y <= h * 0.68f && x > w * 0.62f && x < w * 0.82f);
                    bool tecla = !visor && (x % 3 == 0) && (y % 3 == 0);
                    tex.SetPixel(x, y, visor ? pantalla : (tecla ? marcoOro : aceroOsc));
                    continue;
                }

                tex.SetPixel(x, y, aceroPuerta);
            }
        }
    }

    // 11. Escritorio ejecutivo de caoba y oro de Salazar
    private static void PintarEscritorioVIP(Texture2D tex, int w, int h)
    {
        Color caoba = new Color(0.32f, 0.13f, 0.09f, 1f);
        Color oro = new Color(0.84f, 0.66f, 0.18f, 1f);
        Color tapeteVerde = new Color(0.10f, 0.30f, 0.20f, 1f);
        Color papel = new Color(0.92f, 0.90f, 0.82f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3)
                    tex.SetPixel(x, y, oro);
                else if (x > w * 0.25f && x < w * 0.75f && y > 7 && y < h - 7)
                    tex.SetPixel(x, y, (x > w * 0.42f && x < w * 0.62f && y > 10 && y < h - 10) ? papel : tapeteVerde);
                else
                    tex.SetPixel(x, y, caoba);
            }
        }
    }

    // 12. Ventanal panorámico de la Suite Ático con luces de neón rojas y doradas de la ciudad bajo la lluvia
    private static void PintarVentanalAtico(Texture2D tex, int w, int h)
    {
        Color marco = new Color(0.16f, 0.12f, 0.14f, 1f);
        Color cieloNoir = new Color(0.06f, 0.05f, 0.12f, 1f);
        Color neonCarmesi = new Color(0.92f, 0.20f, 0.36f, 1f);
        Color neonOro = new Color(0.98f, 0.78f, 0.26f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3 || (x % (w / 4) <= 1))
                {
                    tex.SetPixel(x, y, marco);
                    continue;
                }
                Color c = cieloNoir;
                if (y < h * 0.55f && ((x / 7) % 3 != 0))
                {
                    c = new Color(0.03f, 0.03f, 0.06f, 1f); // Silueta de rascacielos
                    if (x % 5 == 0 && y % 4 == 0)
                        c = ((x + y) % 2 == 0) ? neonOro : neonCarmesi;
                }
                tex.SetPixel(x, y, c);
            }
        }
    }

    private static int Hash2D(int x, int y)
    {
        int h = (x * 374761393) ^ (y * 668265263);
        h = (h ^ (h >> 13)) * 1274126177;
        return (h ^ (h >> 16)) & 0xFF;
    }
}
