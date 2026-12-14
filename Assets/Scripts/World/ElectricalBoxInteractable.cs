using UnityEngine;

// Caja Eléctrica de pared interactuable con [E] (Acto II - Clínica Forense y escenarios con vigilancia electrónica):
// Al cortar los fusibles, apaga permanentemente todas las Cámaras de Seguridad con Cono Láser vinculadas
// y reduce la iluminación de los quirófanos dejando la sala a media luz para facilitar el sigilo de Artur.
public class ElectricalBoxInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string nombreCuadro = "Caja Eléctrica — Circuito de Quirófanos y CCTV";
    [SerializeField] private SecurityCameraLaser[] camarasVinculadas;
    [SerializeField] private SubwayFlickerLight[] lucesATenuar;
    [SerializeField] private GameObject veloMediaLuzSala;
    [SerializeField] private bool corrienteCortada = false;
    [SerializeField] private bool desarmaAlarma = false;

    public void ConfigurarDesarmeAlarma(bool valor) { desarmaAlarma = valor; }

    private static Sprite spriteCajaActivaCache;
    private static Sprite spriteCajaCortadaCache;

    public bool CorrienteCortada => corrienteCortada;

    public void Configurar(
        string titulo,
        SecurityCameraLaser[] camaras,
        SubwayFlickerLight[] lucesSala = null,
        GameObject veloPenumbra = null)
    {
        nombreCuadro = titulo;
        camarasVinculadas = camaras;
        lucesATenuar = lucesSala;
        veloMediaLuzSala = veloPenumbra;
        if (veloMediaLuzSala != null)
            veloMediaLuzSala.SetActive(corrienteCortada);
        ActualizarSpriteCaja();
    }

    private void Awake()
    {
        ActualizarSpriteCaja();
        if (veloMediaLuzSala != null)
            veloMediaLuzSala.SetActive(corrienteCortada);
    }

    public string ObtenerTextoInteraccion()
    {
        if (!corrienteCortada)
            return $"[E] Cortar corriente ({nombreCuadro} — Apaga cámaras láser)";
        return "✓ Corriente cortada (Cámaras desactivadas · Sala a media luz)";
    }

    public bool PuedeInteractuar()
    {
        return gameObject.activeInHierarchy && !corrienteCortada;
    }

    public void Interactuar()
    {
        if (corrienteCortada)
            return;

        corrienteCortada = true;
        ProceduralAudioManager.AsegurarInstancia().ReproducirCorteElectrico();
        ActualizarSpriteCaja();

        // 1. Apagar todas las cámaras láser conectadas a este circuito
        int numApagadas = 0;
        if (camarasVinculadas != null)
        {
            foreach (SecurityCameraLaser cam in camarasVinculadas)
            {
                if (cam != null)
                {
                    cam.CortarEnergia();
                    numApagadas++;
                }
            }
        }

        // Si se guardó en escena sin referencias directas, apagar las cámaras cercanas en un radio de 30m
        if (numApagadas == 0)
        {
            SecurityCameraLaser[] todas = FindObjectsByType<SecurityCameraLaser>();
            foreach (SecurityCameraLaser cam in todas)
            {
                if (cam != null && Vector2.Distance(transform.position, cam.transform.position) <= 32f)
                    cam.CortarEnergia();
            }
        }

        // 2. Atenuar las luces del escenario y activar el velo de penumbra (sala a media luz)
        if (lucesATenuar != null)
        {
            foreach (SubwayFlickerLight luz in lucesATenuar)
            {
                if (luz != null)
                    luz.Configurar(new Color(0.18f, 0.34f, 0.42f, 0.08f), Random.Range(0.5f, 8f));
            }
        }

        if (veloMediaLuzSala != null)
            veloMediaLuzSala.SetActive(true);

        if (desarmaAlarma && AlarmSystemManager.Instancia != null)
            AlarmSystemManager.Instancia.Desarmar();

        CheckpointManager.AsegurarInstancia().MostrarAvisoPersonalizado(
            "⚡ CORRIENTE CORTADA — CÁMARAS DE SEGURIDAD APAGADAS · SALA A MEDIA LUZ",
            new Color(1f, 0.84f, 0.28f, 1f),
            3.4f
        );
    }

    private void ActualizarSpriteCaja()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = gameObject.AddComponent<SpriteRenderer>();

        if (spriteCajaActivaCache == null)
            spriteCajaActivaCache = GenerarSpriteCajaElectrica(true);
        if (spriteCajaCortadaCache == null)
            spriteCajaCortadaCache = GenerarSpriteCajaElectrica(false);

        sr.sprite = corrienteCortada ? spriteCajaCortadaCache : spriteCajaActivaCache;
        sr.sortingOrder = 6;
        sr.color = Color.white;
        transform.localScale = Vector3.one;
    }

    private static Sprite GenerarSpriteCajaElectrica(bool conCorriente)
    {
        const int w = 36;
        const int h = 44;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

        Color metalCaja = new Color(0.24f, 0.28f, 0.33f, 1f);
        Color bordeOsc = new Color(0.10f, 0.12f, 0.15f, 1f);
        Color amarilloRayo = new Color(0.96f, 0.78f, 0.16f, 1f);
        Color palancaRoja = new Color(0.86f, 0.18f, 0.18f, 1f);
        Color led = conCorriente ? new Color(0.22f, 0.98f, 0.48f, 1f) : new Color(0.38f, 0.12f, 0.12f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                tex.SetPixel(x, y, Color.clear);

                // Armario metálico (x = 4..27, y = 4..39)
                if (x >= 4 && x <= 27 && y >= 4 && y <= 39)
                {
                    bool borde = (x == 4 || x == 27 || y == 4 || y == 39 || (x == 6 && y > 6 && y < 37));
                    if (borde)
                    {
                        tex.SetPixel(x, y, bordeOsc);
                        continue;
                    }

                    Color c = metalCaja;

                    // Piloto luminoso superior derecho
                    if (x >= 21 && x <= 24 && y >= 33 && y <= 36)
                        c = led;
                    // Rejillas de ventilación inferiores
                    else if (y >= 8 && y <= 14 && (y % 2 == 0) && x >= 9 && x <= 22)
                        c = bordeOsc;
                    // Símbolo amarillo de Alto Voltaje / Rayo en el centro de la puerta
                    else if (y >= 18 && y <= 30 && x >= 11 && x <= 20)
                    {
                        int lx = x - 15;
                        int ly = y - 24;
                        bool rayo = (ly >= 0 && lx == ly / 2 - 1) || (ly == 0 && Mathf.Abs(lx) <= 2) || (ly <= 0 && lx == ly / 2 + 1);
                        if (rayo)
                            c = amarilloRayo;
                    }

                    tex.SetPixel(x, y, c);
                }

                // Palanca lateral de corte (arriba cuando hay corriente, bajada cuando se corta)
                if (x >= 28 && x <= 32)
                {
                    if (y >= 20 && y <= 24 && x <= 30)
                        tex.SetPixel(x, y, bordeOsc); // Eje

                    bool mango = conCorriente ? (y >= 24 && y <= 34 && x >= 29 && x <= 31) : (y >= 10 && y <= 20 && x >= 29 && x <= 31);
                    if (mango)
                        tex.SetPixel(x, y, palancaRoja);
                }
            }
        }

        tex.Apply();
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sp;
    }
}
