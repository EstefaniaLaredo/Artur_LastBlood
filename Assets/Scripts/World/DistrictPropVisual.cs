using System.Collections.Generic;
using UnityEngine;

// Arte procedural Neo-Noir 2.5D (28 px/m) para la Comisaría del Distrito Rojo y El Matadero Frigorífico (Acto II - Etapas 4 y 5).
public class DistrictPropVisual : MonoBehaviour
{
    public enum Tipo
    {
        SueloComisaria = 0, MuroComisaria = 1, Mostrador = 2, EscritorioPolicia = 3, BarrotesCelda = 4,
        EstanteriaPruebas = 5, PanelAlarma = 6, PuertaBoveda = 7, BancoEspera = 8, TableroCorcho = 9,
        SueloIndustrial = 10, MuroFrigorifico = 11, PuertaFrigorifica = 12, RielGanchos = 13,
        CintaTransportadora = 14, CajasCarne = 15, CamaCelda = 16
    }

    [SerializeField] private Tipo tipo;
    [SerializeField] private Vector2 tamanoMetros = Vector2.one;
    [SerializeField] private int ordenCapa = 0;

    private const float PPU = 28f;
    private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public void Configurar(Tipo t, Vector2 tam, int orden)
    {
        tipo = t;
        tamanoMetros = new Vector2(Mathf.Max(0.25f, tam.x), Mathf.Max(0.25f, tam.y));
        ordenCapa = orden;
        Aplicar();
    }

    private void Awake() { Aplicar(); }

    private void Aplicar()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sortingOrder = ordenCapa;
        transform.localScale = Vector3.one;

        int w = Mathf.Clamp(Mathf.RoundToInt(tamanoMetros.x * PPU), 8, 1480);
        int h = Mathf.Clamp(Mathf.RoundToInt(tamanoMetros.y * PPU), 8, 920);
        string clave = "DIST_" + (int)tipo + "_" + w + "x" + h;
        if (!cache.TryGetValue(clave, out Sprite sp) || sp == null)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            Pintar(tex, w, h, tipo);
            tex.Apply();
            sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), PPU);
            sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
            cache[clave] = sp;
        }
        sr.sprite = sp;
        sr.color = Color.white;

        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null && !col.isTrigger) { col.size = tamanoMetros; col.offset = Vector2.zero; }
    }

    private static void Rell(Texture2D t, int w, int h, Color c)
    {
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t.SetPixel(x, y, c);
    }

    private static void Rect(Texture2D t, int w, int h, int x0, int y0, int x1, int y1, Color c)
    {
        for (int y = Mathf.Max(0, y0); y <= Mathf.Min(h - 1, y1); y++)
            for (int x = Mathf.Max(0, x0); x <= Mathf.Min(w - 1, x1); x++)
                t.SetPixel(x, y, c);
    }

    private static Color M(Color c, float f) { return new Color(Mathf.Clamp01(c.r * f), Mathf.Clamp01(c.g * f), Mathf.Clamp01(c.b * f), c.a); }

    private static int Hs(int x, int y)
    {
        int h = (x * 374761393) ^ (y * 668265263);
        h = (h ^ (h >> 13)) * 1274126177;
        return (h ^ (h >> 16)) & 0xFF;
    }

    private static void Pintar(Texture2D t, int w, int h, Tipo tp)
    {
        switch (tp)
        {
            case Tipo.SueloComisaria:
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    bool junta = x % 28 == 0 || y % 28 == 0;
                    int tx = x / 28, ty = y / 28;
                    Color c = ((tx + ty) % 2 == 0) ? new Color(0.11f, 0.125f, 0.155f) : new Color(0.085f, 0.095f, 0.12f);
                    int r = Hs(x, y);
                    if (r < 22) c = M(c, 0.80f);
                    else if (r > 240) c = M(c, 1.12f);
                    if (x % 28 == 1 || y % 28 == 1) c = M(c, 1.08f);
                    t.SetPixel(x, y, junta ? new Color(0.04f, 0.045f, 0.06f) : c);
                }
                break;
            case Tipo.MuroComisaria:
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    Color c = new Color(0.11f, 0.15f, 0.22f);
                    if (x == 0 || x == w - 1 || y == 0 || y == h - 1) c = new Color(0.04f, 0.05f, 0.08f);
                    else if (y >= h - 4) c = new Color(0.24f, 0.30f, 0.40f);
                    else if (y <= 3) c = new Color(0.07f, 0.09f, 0.14f);
                    else if (x % 24 == 0 || y % 12 == 0) c = M(c, 0.78f);
                    else if (Hs(x, y) < 28) c = M(c, 0.90f);
                    t.SetPixel(x, y, c);
                }
                break;
            case Tipo.Mostrador:
                Rell(t, w, h, new Color(0.30f, 0.20f, 0.13f));
                Rect(t, w, h, 0, h - 8, w - 1, h - 1, new Color(0.52f, 0.38f, 0.24f));
                Rect(t, w, h, 0, 0, w - 1, 1, new Color(0.12f, 0.08f, 0.05f));
                Rect(t, w, h, 6, h / 2 - 2, w - 7, h / 2 + 2, new Color(0.25f, 0.45f, 0.75f));
                break;
            case Tipo.EscritorioPolicia:
                Rell(t, w, h, new Color(0.30f, 0.33f, 0.38f));
                Rect(t, w, h, 0, 0, w - 1, 2, new Color(0.10f, 0.12f, 0.15f));
                Rect(t, w, h, 0, h - 3, w - 1, h - 1, new Color(0.10f, 0.12f, 0.15f));
                Rect(t, w, h, 0, 0, 2, h - 1, new Color(0.10f, 0.12f, 0.15f));
                Rect(t, w, h, w - 3, 0, w - 1, h - 1, new Color(0.10f, 0.12f, 0.15f));
                Rect(t, w, h, w / 2 - 8, h / 2 - 5, w / 2 + 8, h / 2 + 5, new Color(0.88f, 0.86f, 0.76f));
                Rect(t, w, h, 8, h - 12, 14, h - 6, new Color(0.30f, 0.85f, 0.45f));
                break;
            case Tipo.BarrotesCelda:
                Rell(t, w, h, Color.clear);
                for (int x = 0; x < w; x += 7) Rect(t, w, h, x, 0, x + 1, h - 1, new Color(0.42f, 0.46f, 0.52f));
                Rect(t, w, h, 0, 0, w - 1, 2, new Color(0.18f, 0.20f, 0.24f));
                Rect(t, w, h, 0, h - 3, w - 1, h - 1, new Color(0.18f, 0.20f, 0.24f));
                break;
            case Tipo.EstanteriaPruebas:
                Rell(t, w, h, new Color(0.18f, 0.21f, 0.25f));
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    if (x <= 1 || x >= w - 2 || y <= 1 || y >= h - 2 || y == h / 2) { t.SetPixel(x, y, new Color(0.08f, 0.10f, 0.13f)); continue; }
                    if (y > 4 && y < h - 4 && x % 5 != 0)
                        t.SetPixel(x, y, ((x / 5 + y / (h / 2)) % 3 == 0) ? new Color(0.76f, 0.68f, 0.50f) : ((x / 5) % 3 == 1 ? new Color(0.55f, 0.48f, 0.36f) : new Color(0.70f, 0.30f, 0.28f)));
                }
                break;
            case Tipo.PanelAlarma:
                Rell(t, w, h, new Color(0.62f, 0.10f, 0.12f));
                Rect(t, w, h, 0, 0, w - 1, 1, Color.black); Rect(t, w, h, 0, h - 2, w - 1, h - 1, Color.black);
                Rect(t, w, h, 0, 0, 1, h - 1, Color.black); Rect(t, w, h, w - 2, 0, w - 1, h - 1, Color.black);
                Rect(t, w, h, w / 2 - 3, h / 2 - 6, w / 2 + 3, h / 2 + 6, new Color(0.96f, 0.92f, 0.90f));
                Rect(t, w, h, 3, h - 7, w - 4, h - 4, new Color(0.98f, 0.82f, 0.20f));
                break;
            case Tipo.PuertaBoveda:
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    if (x < 3 || x >= w - 3 || y < 3 || y >= h - 3) { t.SetPixel(x, y, new Color(0.08f, 0.10f, 0.13f)); continue; }
                    Color c = new Color(0.26f, 0.30f, 0.36f);
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(w * 0.38f, h * 0.5f));
                    if (Mathf.Abs(d - 9f) < 1.4f || (d < 9f && (Mathf.Abs(x - w * 0.38f) < 1f || Mathf.Abs(y - h * 0.5f) < 1f))) c = new Color(0.78f, 0.80f, 0.84f);
                    if (x > w * 0.62f && x < w * 0.86f && y > h * 0.35f && y < h * 0.70f)
                        c = (y > h * 0.58f) ? new Color(0.88f, 0.16f, 0.16f) : ((x % 3 == 0 && y % 3 == 0) ? new Color(0.92f, 0.78f, 0.30f) : new Color(0.10f, 0.12f, 0.15f));
                    t.SetPixel(x, y, c);
                }
                break;
            case Tipo.BancoEspera:
                Rell(t, w, h, new Color(0.34f, 0.22f, 0.14f));
                Rect(t, w, h, 0, 0, w - 1, 1, new Color(0.10f, 0.07f, 0.05f));
                Rect(t, w, h, 0, h - 5, w - 1, h - 1, new Color(0.48f, 0.34f, 0.22f));
                for (int x = 4; x < w; x += 9) Rect(t, w, h, x, 3, x, h - 6, new Color(0.22f, 0.14f, 0.09f));
                break;
            case Tipo.TableroCorcho:
                Rell(t, w, h, new Color(0.52f, 0.38f, 0.22f));
                Rect(t, w, h, 0, 0, w - 1, 2, new Color(0.20f, 0.14f, 0.08f)); Rect(t, w, h, 0, h - 3, w - 1, h - 1, new Color(0.20f, 0.14f, 0.08f));
                Rect(t, w, h, 0, 0, 2, h - 1, new Color(0.20f, 0.14f, 0.08f)); Rect(t, w, h, w - 3, 0, w - 1, h - 1, new Color(0.20f, 0.14f, 0.08f));
                for (int i = 0; i < 5; i++)
                {
                    int px = 8 + i * (w - 24) / 5;
                    Rect(t, w, h, px, h / 2 - 6, px + 9, h / 2 + 6, new Color(0.92f, 0.90f, 0.80f));
                    Rect(t, w, h, px + 4, h / 2 + 5, px + 5, h / 2 + 8, new Color(0.88f, 0.14f, 0.14f));
                }
                break;
            case Tipo.CamaCelda:
                Rell(t, w, h, new Color(0.28f, 0.32f, 0.38f));
                Rect(t, w, h, 0, 0, w - 1, 1, Color.black); Rect(t, w, h, 0, h - 2, w - 1, h - 1, Color.black);
                Rect(t, w, h, 3, 3, 14, h - 4, new Color(0.62f, 0.66f, 0.70f));
                break;
            case Tipo.SueloIndustrial:
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    Color c = new Color(0.085f, 0.095f, 0.115f);
                    int r = Hs(x / 2, y / 2);
                    if (r < 48) c = M(c, 0.78f); else if (r > 224) c = M(c, 1.18f);
                    if (x % 42 == 0 || y % 42 == 0) c = new Color(0.035f, 0.04f, 0.055f);
                    else if (x % 42 == 1 || y % 42 == 1) c = M(c, 1.10f);
                    if (Mathf.Abs(((x * 3 + y) % 211) - 5) < 2 && Hs(x, y) < 95) c = new Color(0.18f, 0.04f, 0.05f);
                    t.SetPixel(x, y, c);
                }
                break;
            case Tipo.MuroFrigorifico:
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    Color c = new Color(0.16f, 0.21f, 0.27f);
                    if (x == 0 || x == w - 1 || y == 0 || y == h - 1) c = new Color(0.05f, 0.07f, 0.10f);
                    else if (y >= h - 4) c = new Color(0.32f, 0.40f, 0.48f);
                    else if (y <= 3) c = new Color(0.24f, 0.31f, 0.38f);
                    else if (x % 16 == 0) c = new Color(0.09f, 0.12f, 0.16f);
                    else if (x % 16 == 1) c = new Color(0.24f, 0.30f, 0.37f);
                    if (x % 16 == 4 && (y == 5 || y == h - 6)) c = new Color(0.45f, 0.54f, 0.62f);
                    t.SetPixel(x, y, c);
                }
                break;
            case Tipo.PuertaFrigorifica:
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    Color c = new Color(0.42f, 0.48f, 0.54f);
                    if (x < 3 || x >= w - 3 || y < 3 || y >= h - 3) c = new Color(0.12f, 0.15f, 0.20f);
                    else if (Mathf.Abs(x - w / 2) <= 1) c = new Color(0.16f, 0.20f, 0.24f);
                    else if (x > w / 2 + 5 && x < w / 2 + 9 && y > h / 2 - 8 && y < h / 2 + 8) c = new Color(0.76f, 0.18f, 0.18f);
                    else if (y > h - 8 && Hs(x, y) < 120) c = new Color(0.58f, 0.68f, 0.76f);
                    t.SetPixel(x, y, c);
                }
                break;
            case Tipo.RielGanchos:
                Rell(t, w, h, Color.clear);
                // Riel de acero superior con soportes
                Rect(t, w, h, 0, h - 5, w - 1, h - 2, new Color(0.20f, 0.23f, 0.28f));
                Rect(t, w, h, 0, h - 3, w - 1, h - 3, new Color(0.48f, 0.52f, 0.58f));
                for (int x = 18; x < w - 16; x += 48)
                {
                    // Gancho metálico curvado
                    Rect(t, w, h, x, h - 13, x + 1, h - 5, new Color(0.55f, 0.60f, 0.66f));
                    Rect(t, w, h, x - 1, h - 14, x + 2, h - 13, new Color(0.70f, 0.74f, 0.80f));

                    // Corte orgánico de carne colgada (forma anatómica curva con hueso, grasa y sombra)
                    int topY = h - 13;
                    int botY = 4;
                    int lenY = Mathf.Max(8, topY - botY);
                    for (int cy = botY; cy <= topY; cy++)
                    {
                        float p = (float)(cy - botY) / lenY; // 0 abajo -> 1 arriba
                        float perfil = Mathf.Sin(Mathf.Pow(p, 0.72f) * Mathf.PI);
                        int halfW = Mathf.Max(1, Mathf.RoundToInt(perfil * 8.5f + Mathf.Sin(p * 7f) * 1.1f));
                        int shiftX = Mathf.RoundToInt(Mathf.Sin(p * 3.8f) * 1.8f);
                        for (int dx = -halfW; dx <= halfW; dx++)
                        {
                            int px = x + shiftX + dx;
                            if (px < 0 || px >= w) continue;
                            Color mc;
                            if (dx == -halfW || dx == halfW || cy == botY || cy == topY)
                                mc = new Color(0.14f, 0.04f, 0.05f);
                            else if (p > 0.78f || (Mathf.Abs(dx) <= 1 && p > 0.35f && p < 0.65f))
                                mc = new Color(0.84f, 0.78f, 0.68f); // hueso / tendón
                            else if (Hs(px, cy) > 205 || dx == -halfW + 2)
                                mc = new Color(0.86f, 0.66f, 0.64f); // vetas de grasa
                            else if (dx > 1)
                                mc = new Color(0.36f, 0.07f, 0.09f); // músculo en sombra
                            else
                                mc = new Color(0.58f, 0.12f, 0.14f); // carne roja real
                            t.SetPixel(px, cy, mc);
                        }
                    }
                    // Gota de sangre debajo del corte
                    if (x + 1 < w) { t.SetPixel(x, 1, new Color(0.45f, 0.05f, 0.07f)); t.SetPixel(x + 1, 0, new Color(0.35f, 0.04f, 0.05f)); }
                }
                break;
            case Tipo.CintaTransportadora:
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    bool vertical = h > w;
                    Color c = new Color(0.08f, 0.09f, 0.11f);
                    if (x == 0 || x == w - 1 || y == 0 || y == h - 1) c = new Color(0.03f, 0.04f, 0.05f);
                    else if ((!vertical && (y <= 3 || y >= h - 4)) || (vertical && (x <= 3 || x >= w - 4)))
                        c = new Color(0.36f, 0.40f, 0.46f);
                    else if ((!vertical && x % 10 < 2) || (vertical && y % 10 < 2))
                        c = new Color(0.18f, 0.20f, 0.24f);
                    if (Hs(x, y) < 16) c = M(c, 0.85f);
                    t.SetPixel(x, y, c);
                }
                // Piezas orgánicas de carne sobre la cinta transportadora
                if (h > w)
                {
                    for (int cy = 18; cy < h - 18; cy += 36)
                        PintarCorteCarneEnTabla(t, w, h, w / 2, cy, 8, 6);
                }
                else
                {
                    for (int cx = 22; cx < w - 22; cx += 40)
                        PintarCorteCarneEnTabla(t, w, h, cx, h / 2, 9, 6);
                }
                break;
            case Tipo.CajasCarne:
                // Mesa de carnicero / bandeja metálica abierta con cortes reales de carne, hueso y cuchilla
                Rell(t, w, h, new Color(0.24f, 0.28f, 0.32f));
                Rect(t, w, h, 0, 0, w - 1, 2, new Color(0.07f, 0.08f, 0.10f));
                Rect(t, w, h, 0, h - 3, w - 1, h - 1, new Color(0.07f, 0.08f, 0.10f));
                Rect(t, w, h, 0, 0, 2, h - 1, new Color(0.07f, 0.08f, 0.10f));
                Rect(t, w, h, w - 3, 0, w - 1, h - 1, new Color(0.07f, 0.08f, 0.10f));
                Rect(t, w, h, 4, 4, w - 5, h - 5, new Color(0.36f, 0.26f, 0.18f)); // tabla de madera de carnicero
                Rect(t, w, h, 5, 5, w - 6, h - 6, new Color(0.44f, 0.32f, 0.22f));
                // Manchas de sangre en la tabla
                PintarCorteCarneEnTabla(t, w, h, w / 3, h / 2 + 2, 10, 7);
                PintarCorteCarneEnTabla(t, w, h, (w * 2) / 3, h / 2 - 2, 9, 6);
                // Cuchilla de carnicero metálica a un lado
                Rect(t, w, h, w - 14, 7, w - 7, 13, new Color(0.76f, 0.80f, 0.85f));
                Rect(t, w, h, w - 14, 7, w - 7, 8, new Color(0.50f, 0.10f, 0.12f));
                Rect(t, w, h, w - 7, 9, w - 4, 11, new Color(0.16f, 0.10f, 0.07f));
                break;
        }
    }

    private static void PintarCorteCarneEnTabla(Texture2D t, int w, int h, int cx, int cy, int rx, int ry)
    {
        for (int dy = -ry - 1; dy <= ry + 1; dy++)
        {
            for (int dx = -rx - 1; dx <= rx + 1; dx++)
            {
                int px = cx + dx, py = cy + dy;
                if (px < 1 || px >= w - 1 || py < 1 || py >= h - 1) continue;
                float norm = (float)(dx * dx) / (rx * rx) + (float)(dy * dy) / (ry * ry);
                float onda = 0.18f * Mathf.Sin(dx * 0.7f + dy * 0.9f);
                if (norm <= 1.05f + onda)
                {
                    Color c;
                    if (norm > 0.82f + onda)
                        c = new Color(0.16f, 0.04f, 0.05f); // contorno oscuro
                    else if (dx > rx / 3 && Mathf.Abs(dy) <= 1)
                        c = new Color(0.88f, 0.84f, 0.74f); // hueso
                    else if (Hs(px, py) > 195 || norm > 0.68f)
                        c = new Color(0.86f, 0.68f, 0.65f); // grasa marmolada
                    else if (dy < -1)
                        c = new Color(0.42f, 0.08f, 0.10f); // sombra carne
                    else
                        c = new Color(0.66f, 0.14f, 0.16f); // filete / corte rojo
                    t.SetPixel(px, py, c);
                }
            }
        }
    }
}
