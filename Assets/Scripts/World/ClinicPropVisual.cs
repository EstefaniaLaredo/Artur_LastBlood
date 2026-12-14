using System.Collections.Generic;
using UnityEngine;

// Generador de arte procedural Neo-Noir 2.5D de alta nitidez (28 píxeles por metro, sin estiramiento)
// para la Clínica Forense Clandestina — Sector 19 (Acto II - Etapa 2).
// Genera suelos quirúrgicos, camillas con sangre, mesas de operaciones, monitores ECG, cajones frigoríficos de morgue,
// negatoscopios de rayos X, archivos médicos y tabiques estériles en Awake().
public class ClinicPropVisual : MonoBehaviour
{
    public enum TipoPiezaClinica
    {
        SueloClinica = 0,
        MuroClinica = 1,
        MesaQuirofano = 2,
        CamillaPasillo = 3,
        MonitorECG = 4,
        MesaInstrumental = 5,
        CajonesMorgue = 6,
        CamillaCadaver = 7,
        ArchivoMedico = 8,
        NegatoscopioRayosX = 9,
        EscritorioMedico = 10,
        RejillaDesague = 11,
        BiomboQuirurgico = 12
    }

    [SerializeField] private TipoPiezaClinica tipo = TipoPiezaClinica.SueloClinica;
    [SerializeField] private Vector2 tamanoMetros = Vector2.one;
    [SerializeField] private Color colorTinte = Color.white;
    [SerializeField] private int ordenCapa = 0;

    private const float PPU = 28f;
    private static readonly Dictionary<string, Sprite> cacheSprites = new Dictionary<string, Sprite>();

    public void Configurar(TipoPiezaClinica tipoPieza, Vector2 tamano, int sortingOrder, Color? tinte = null)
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

        int w = Mathf.Clamp(Mathf.RoundToInt(tamanoMetros.x * PPU), 8, 1280);
        int h = Mathf.Clamp(Mathf.RoundToInt(tamanoMetros.y * PPU), 8, 760);
        string clave = $"CLINICA_{(int)tipo}_{w}x{h}";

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

    private static void PintarSegunTipo(Texture2D tex, int w, int h, TipoPiezaClinica t)
    {
        switch (t)
        {
            case TipoPiezaClinica.SueloClinica:
                PintarSueloClinica(tex, w, h);
                break;
            case TipoPiezaClinica.MuroClinica:
                PintarMuroClinica(tex, w, h);
                break;
            case TipoPiezaClinica.MesaQuirofano:
                PintarMesaQuirofano(tex, w, h);
                break;
            case TipoPiezaClinica.CamillaPasillo:
                PintarCamilla(tex, w, h, false);
                break;
            case TipoPiezaClinica.CamillaCadaver:
                PintarCamilla(tex, w, h, true);
                break;
            case TipoPiezaClinica.MonitorECG:
                PintarMonitorECG(tex, w, h);
                break;
            case TipoPiezaClinica.MesaInstrumental:
                PintarMesaInstrumental(tex, w, h);
                break;
            case TipoPiezaClinica.CajonesMorgue:
                PintarCajonesMorgue(tex, w, h);
                break;
            case TipoPiezaClinica.ArchivoMedico:
                PintarArchivoMedico(tex, w, h);
                break;
            case TipoPiezaClinica.NegatoscopioRayosX:
                PintarNegatoscopio(tex, w, h);
                break;
            case TipoPiezaClinica.EscritorioMedico:
                PintarEscritorioMedico(tex, w, h);
                break;
            case TipoPiezaClinica.RejillaDesague:
                PintarRejillaDesague(tex, w, h);
                break;
            case TipoPiezaClinica.BiomboQuirurgico:
                PintarBiomboQuirurgico(tex, w, h);
                break;
        }
    }

    // 1. Suelo de baldosas hospitalarias verdosas/pizarra oscuras con juntas estériles y rastros de sangre seca
    private static void PintarSueloClinica(Texture2D tex, int w, int h)
    {
        Color losaA = new Color(0.085f, 0.125f, 0.135f, 1f);
        Color losaB = new Color(0.072f, 0.108f, 0.118f, 1f);
        Color junta = new Color(0.045f, 0.068f, 0.075f, 1f);
        Color sangreSeca = new Color(0.24f, 0.055f, 0.065f, 1f);

        int paso = 24;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x % paso == 0 || y % paso == 0)
                {
                    tex.SetPixel(x, y, junta);
                    continue;
                }

                int bx = x / paso;
                int by = y / paso;
                Color c = ((bx + by) % 2 == 0) ? losaA : losaB;

                int r = Hash2D(x, y);
                if (r < 16)
                    c = Mult(c, 0.86f);
                else if (r > 243)
                    c = Mult(c, 1.12f);

                // Sutil rastro de gotas de sangre desde la entrada sur hacia el Quirófano Oeste
                float curvaRastroY = Mathf.Lerp(h * 0.16f, h * 0.48f, Mathf.Clamp01((w * 0.52f - x) / (w * 0.35f)));
                if (x > w * 0.18f && x < w * 0.54f && Mathf.Abs(y - curvaRastroY) < 9f && (Hash2D(x / 3, y / 3) < 28))
                    c = Color.Lerp(c, sangreSeca, 0.75f);

                tex.SetPixel(x, y, c);
            }
        }
    }

    // 2. Muros y tabiques de clínica con zócalo de acero quirúrgico y azulejo verde hospitalario oscuro
    private static void PintarMuroClinica(Texture2D tex, int w, int h)
    {
        Color remateAcero = new Color(0.32f, 0.38f, 0.42f, 1f);
        Color azulejoClinico = new Color(0.14f, 0.28f, 0.29f, 1f);
        Color junta = new Color(0.08f, 0.16f, 0.17f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 3)
                    tex.SetPixel(x, y, remateAcero);
                else if (x % 9 == 0 || y % 6 == 0)
                    tex.SetPixel(x, y, junta);
                else
                    tex.SetPixel(x, y, azulejoClinico);
            }
        }
    }

    // 3. Mesa de Quirófano de acero inoxidable con sábana quirúrgica verde y manchas forenses
    private static void PintarMesaQuirofano(Texture2D tex, int w, int h)
    {
        Color sombra = new Color(0f, 0f, 0f, 0.48f);
        Color acero = new Color(0.58f, 0.65f, 0.70f, 1f);
        Color aceroOsc = new Color(0.24f, 0.29f, 0.34f, 1f);
        Color sabana = new Color(0.15f, 0.38f, 0.36f, 1f);
        Color almohada = new Color(0.76f, 0.82f, 0.85f, 1f);
        Color sangre = new Color(0.58f, 0.08f, 0.10f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                tex.SetPixel(x, y, Color.clear);
                if (y < 4 && x > 4 && x < w - 4)
                {
                    tex.SetPixel(x, y, sombra);
                    continue;
                }
                if (x < 3 || x >= w - 3 || y < 4 || y >= h - 3)
                    continue;

                bool marco = (x <= 5 || x >= w - 6 || y <= 6 || y >= h - 5);
                if (marco)
                {
                    tex.SetPixel(x, y, (y >= h - 5) ? acero : aceroOsc);
                    continue;
                }

                // Cabecera / almohadilla a la izquierda
                if (x >= 8 && x <= 20 && y >= 10 && y <= h - 9)
                {
                    tex.SetPixel(x, y, almohada);
                    continue;
                }

                Color c = (x > w * 0.36f) ? sabana : acero;
                // Mancha de intervención quirúrgica de urgencia en el centro
                float dSangre = Vector2.Distance(new Vector2(x, y), new Vector2(w * 0.54f, h * 0.52f));
                if (dSangre < 11f && Hash2D(x / 2, y / 2) < 175)
                    c = sangre;

                tex.SetPixel(x, y, c);
            }
        }
    }

    // 4. Camilla médica con ruedas (vacía o con cuerpo cubierto por sábana en la Morgue)
    private static void PintarCamilla(Texture2D tex, int w, int h, bool conSabanaCubierta)
    {
        Color baranda = new Color(0.48f, 0.54f, 0.60f, 1f);
        Color colchon = conSabanaCubierta ? new Color(0.68f, 0.74f, 0.78f, 1f) : new Color(0.22f, 0.30f, 0.36f, 1f);
        Color pliegue = Mult(colchon, 0.78f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x < 2 || x >= w - 2 || y < 2 || y >= h - 2)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }
                if (x <= 4 || x >= w - 5 || y <= 4 || y >= h - 5)
                {
                    tex.SetPixel(x, y, baranda);
                    continue;
                }

                Color c = colchon;
                if (conSabanaCubierta)
                {
                    // Pliegues longitudinales de sábana forense cubriendo silueta
                    float silueta = Mathf.Abs(y - h * 0.5f);
                    if (silueta > h * 0.26f || (x % 11 == 0 && silueta < h * 0.22f))
                        c = pliegue;
                    if (x > w * 0.42f && x < w * 0.55f && silueta < 5f)
                        c = new Color(0.52f, 0.10f, 0.12f, 1f);
                }
                else if (x < 16 && y > 7 && y < h - 7)
                {
                    c = new Color(0.75f, 0.80f, 0.84f, 1f);
                }
                tex.SetPixel(x, y, c);
            }
        }
    }

    // 5. Monitor cardíaco ECG sobre carrito médico con onda verde brillante
    private static void PintarMonitorECG(Texture2D tex, int w, int h)
    {
        Color carcasa = new Color(0.20f, 0.24f, 0.29f, 1f);
        Color pantalla = new Color(0.04f, 0.11f, 0.08f, 1f);
        Color ondaVerde = new Color(0.25f, 1.0f, 0.55f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x < 2 || x >= w - 2 || y < 2 || y >= h - 2)
                {
                    tex.SetPixel(x, y, new Color(0.08f, 0.10f, 0.13f, 1f));
                    continue;
                }

                if (x >= 5 && x <= w - 6 && y >= 9 && y <= h - 5)
                {
                    // Trazado del pulso QRS en pantalla
                    int midY = (9 + h - 5) / 2;
                    int pico = (x == w / 2 - 2) ? 6 : (x == w / 2 - 1 ? -4 : (x == w / 2 ? 3 : 0));
                    bool enOnda = Mathf.Abs(y - (midY + pico)) <= 1;
                    tex.SetPixel(x, y, enOnda ? ondaVerde : pantalla);
                }
                else
                {
                    tex.SetPixel(x, y, carcasa);
                }
            }
        }
    }

    // 6. Mesa auxiliar de acero con bisturíes y bandejas quirúrgicas
    private static void PintarMesaInstrumental(Texture2D tex, int w, int h)
    {
        Color acero = new Color(0.52f, 0.58f, 0.64f, 1f);
        Color borde = new Color(0.20f, 0.24f, 0.28f, 1f);
        Color instrumental = new Color(0.84f, 0.90f, 0.96f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2)
                    tex.SetPixel(x, y, borde);
                else if (y >= 7 && y <= h - 7 && (x % 5 == 0) && x >= 6 && x <= w - 7)
                    tex.SetPixel(x, y, instrumental); // Hilera de bisturíes y pinzas
                else
                    tex.SetPixel(x, y, acero);
            }
        }
    }

    // 7. Batería de cámaras frigoríficas de acero inoxidable de la Morgue
    private static void PintarCajonesMorgue(Texture2D tex, int w, int h)
    {
        Color marco = new Color(0.16f, 0.20f, 0.24f, 1f);
        Color puertaInox = new Color(0.46f, 0.53f, 0.59f, 1f);
        Color manilla = new Color(0.78f, 0.84f, 0.90f, 1f);

        int cols = Mathf.Max(2, w / 30);
        int anchoCol = w / cols;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool divVert = (x % anchoCol <= 2) || x >= w - 3;
                bool divHoriz = (y <= 2 || y >= h - 3 || Mathf.Abs(y - h / 2) <= 1);

                if (divVert || divHoriz)
                {
                    tex.SetPixel(x, y, marco);
                    continue;
                }

                int localX = x % anchoCol;
                int localY = y % (h / 2);
                // Tirador metálico y porta-etiqueta forense en cada puerta frigorífica
                if (localX >= anchoCol / 2 - 4 && localX <= anchoCol / 2 + 4 && localY >= 5 && localY <= 7)
                    tex.SetPixel(x, y, manilla);
                else if (localX >= anchoCol / 2 - 5 && localX <= anchoCol / 2 + 5 && localY >= 12 && localY <= 15)
                    tex.SetPixel(x, y, new Color(0.88f, 0.86f, 0.76f, 1f));
                else
                    tex.SetPixel(x, y, ((x + y) % 11 == 0) ? Mult(puertaInox, 1.08f) : puertaInox);
            }
        }
    }

    // 8. Estanterías metálicas de expedientes clínicos confidenciales
    private static void PintarArchivoMedico(Texture2D tex, int w, int h)
    {
        Color metal = new Color(0.18f, 0.25f, 0.28f, 1f);
        Color borde = new Color(0.08f, 0.11f, 0.14f, 1f);
        Color[] carpetas = {
            new Color(0.78f, 0.74f, 0.58f, 1f),
            new Color(0.28f, 0.62f, 0.68f, 1f),
            new Color(0.72f, 0.24f, 0.24f, 1f)
        };

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3 || y == h / 2)
                    tex.SetPixel(x, y, borde);
                else if (y > 5 && y < h - 5 && (x % 4 != 0))
                    tex.SetPixel(x, y, carpetas[(x / 4 + y / (h / 2)) % carpetas.Length]);
                else
                    tex.SetPixel(x, y, metal);
            }
        }
    }

    // 9. Negatoscopio retroiluminado con radiografía de tórax (Rayos X cian brillante en la pared)
    private static void PintarNegatoscopio(Texture2D tex, int w, int h)
    {
        Color marco = new Color(0.12f, 0.15f, 0.19f, 1f);
        Color placaOsc = new Color(0.07f, 0.16f, 0.22f, 1f);
        Color luzCian = new Color(0.55f, 0.94f, 0.98f, 1f);
        Color hueso = new Color(0.86f, 0.98f, 1.0f, 1f);

        int cx = w / 2;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x < 3 || x >= w - 3 || y < 3 || y >= h - 3 || x == cx)
                {
                    tex.SetPixel(x, y, marco);
                    continue;
                }

                // Dos placas de rayos X (izquierda y derecha)
                int centroPlaca = (x < cx) ? (cx / 2) : (cx + cx / 2);
                int dx = Mathf.Abs(x - centroPlaca);
                bool columna = (dx <= 1 && y >= 6 && y <= h - 6);
                bool costilla = (dx >= 2 && dx <= 11 && (y % 4 == 0) && y >= 8 && y <= h - 7);

                if (columna || costilla)
                    tex.SetPixel(x, y, hueso);
                else if (dx <= 13 && y >= 5 && y <= h - 5)
                    tex.SetPixel(x, y, placaOsc);
                else
                    tex.SetPixel(x, y, luzCian);
            }
        }
    }

    // 10. Escritorio metálico del Dr. Viktor Kael con ordenador y carpetas forenses
    private static void PintarEscritorioMedico(Texture2D tex, int w, int h)
    {
        Color superficie = new Color(0.22f, 0.28f, 0.33f, 1f);
        Color borde = new Color(0.10f, 0.13f, 0.17f, 1f);
        Color vademecum = new Color(0.85f, 0.84f, 0.78f, 1f);
        Color pantalla = new Color(0.32f, 0.88f, 0.94f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3)
                    tex.SetPixel(x, y, borde);
                else if (x >= 12 && x <= 32 && y >= h - 14 && y <= h - 6)
                    tex.SetPixel(x, y, pantalla); // Portátil médico
                else if (x >= w - 30 && x <= w - 14 && y >= 8 && y <= h - 10)
                    tex.SetPixel(x, y, vademecum); // Historial clínico abierto
                else
                    tex.SetPixel(x, y, superficie);
            }
        }
    }

    // 11. Rejilla metálica de desagüe en el suelo del quirófano
    private static void PintarRejillaDesague(Texture2D tex, int w, int h)
    {
        Color marco = new Color(0.24f, 0.28f, 0.32f, 1f);
        Color hueco = new Color(0.03f, 0.04f, 0.05f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3 || (x % 4 == 0))
                    tex.SetPixel(x, y, marco);
                else
                    tex.SetPixel(x, y, hueco);
            }
        }
    }

    // 12. Biombo quirúrgico plegable (sirve de cobertura sólida frente a las cámaras láser)
    private static void PintarBiomboQuirurgico(Texture2D tex, int w, int h)
    {
        Color bastidor = new Color(0.55f, 0.62f, 0.68f, 1f);
        Color tela = new Color(0.14f, 0.42f, 0.44f, 1f);
        Color pliegue = new Color(0.09f, 0.28f, 0.30f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2 || x == w / 3 || x == (w * 2) / 3)
                    tex.SetPixel(x, y, bastidor);
                else
                    tex.SetPixel(x, y, (x % 5 == 0) ? pliegue : tela);
            }
        }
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
