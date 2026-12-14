using TMPro;
using UnityEngine;

// Cámara de Seguridad motorizada con Cono Láser de vigilancia (Acto II - Clínica Forense y zonas de alta seguridad).
// Barre un arco configurable: si Artur entra en su haz láser sin cobertura sólida, dispara una alarma electrónica
// y alerta a todos los guardias cercanos hacia la posición del intruso.
// Se apaga por completo cuando Artur corta la corriente en la Caja Eléctrica correspondiente.
public class SecurityCameraLaser : MonoBehaviour
{
    [SerializeField] private float anguloCentralGrados = 180f; // 0=Arriba, 90=Izq, 180=Abajo, -90=Der (misma convención del cono)
    [SerializeField] private float amplitudBarridoGrados = 48f;
    [SerializeField] private float velocidadBarrido = 1.15f;
    [SerializeField] private float desfaseTiempo = 0f;
    [SerializeField] private float alcanceLaser = 6.6f;
    [SerializeField] private float aperturaConoGrados = 46f;
    [SerializeField] private float radioAlertaGuardias = 18f;
    [SerializeField] private bool energiaActiva = true;

    private Transform jugador;
    private Transform cabezalRotatorio;
    private SpriteRenderer renderCabezal;
    private SpriteRenderer renderConoLaser;
    private TextMeshPro etiquetaEstado;

    private Vector2 direccionMirada = Vector2.down;
    private float progresoDeteccion = 0f;
    private float enfriamientoSonidoAlarma = 0f;
    private float temporizadorEtiquetaOff = 0f;

    private static Sprite spriteCabezalActivoCache;
    private static Sprite spriteCabezalApagadoCache;
    private static Sprite spriteConoLaserCache;

    public bool EnergiaActiva => energiaActiva;
    public bool DetectandoIntruso { get; private set; }
    public bool SospechandoIntruso => energiaActiva && progresoDeteccion > 0.15f && !DetectandoIntruso;

    public void Configurar(float anguloCentro, float amplitud, float velocidad, float alcance, float desfase = 0f)
    {
        anguloCentralGrados = anguloCentro;
        amplitudBarridoGrados = amplitud;
        velocidadBarrido = velocidad;
        alcanceLaser = alcance;
        desfaseTiempo = desfase;
        ConstruirVisuales();
        ActualizarOrientacion(anguloCentralGrados);
    }

    private void Awake()
    {
        ConstruirVisuales();
        ActualizarOrientacion(anguloCentralGrados);
    }

    private void Start()
    {
        BuscarJugador();
    }

    private void BuscarJugador()
    {
        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null)
            jugador = pm.transform;
    }

    private void ConstruirVisuales()
    {
        if (cabezalRotatorio != null && renderConoLaser != null)
            return;

        // Limpiar posibles hijos previos si se reconstruye
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform h = transform.GetChild(i);
            h.SetParent(null);
            if (Application.isPlaying)
                Destroy(h.gameObject);
            else
                DestroyImmediate(h.gameObject);
        }

        if (spriteCabezalActivoCache == null)
            spriteCabezalActivoCache = GenerarSpriteCabezalCamara(true);
        if (spriteCabezalApagadoCache == null)
            spriteCabezalApagadoCache = GenerarSpriteCabezalCamara(false);
        if (spriteConoLaserCache == null)
            spriteConoLaserCache = GenerarSpriteConoLaser();

        // Soporte fijo en pared/techo
        SpriteRenderer srBase = GetComponent<SpriteRenderer>();
        if (srBase == null)
            srBase = gameObject.AddComponent<SpriteRenderer>();
        srBase.sprite = GenerarSpriteSoportePared();
        srBase.sortingOrder = 14;
        transform.localScale = Vector3.one;

        // Cabezal giratorio de la cámara + cono láser
        GameObject cabObj = new GameObject("Cabezal_Camara");
        cabObj.transform.SetParent(transform, false);
        cabezalRotatorio = cabObj.transform;

        renderCabezal = cabObj.AddComponent<SpriteRenderer>();
        renderCabezal.sprite = energiaActiva ? spriteCabezalActivoCache : spriteCabezalApagadoCache;
        renderCabezal.sortingOrder = 15;

        GameObject conoObj = new GameObject("Cono_Laser_Rojo");
        conoObj.transform.SetParent(cabezalRotatorio, false);
        conoObj.transform.localPosition = new Vector3(0f, 0.22f, 0f);
        float anchoEscala = alcanceLaser * Mathf.Tan(aperturaConoGrados * 0.5f * Mathf.Deg2Rad) * 2.15f;
        conoObj.transform.localScale = new Vector3(Mathf.Max(2.2f, anchoEscala), alcanceLaser, 1f);

        renderConoLaser = conoObj.AddComponent<SpriteRenderer>();
        renderConoLaser.sprite = spriteConoLaserCache;
        renderConoLaser.sortingOrder = 4;
        renderConoLaser.color = new Color(1f, 0.14f, 0.20f, 0.28f);
        renderConoLaser.enabled = energiaActiva;

        GameObject txtObj = new GameObject("Etiqueta_AlertaCamara");
        txtObj.transform.SetParent(transform, false);
        txtObj.transform.localPosition = new Vector3(0f, 0.92f, 0f);
        etiquetaEstado = txtObj.AddComponent<TextMeshPro>();
        etiquetaEstado.text = "";
        etiquetaEstado.fontSize = 2.6f;
        etiquetaEstado.fontStyle = FontStyles.Bold;
        etiquetaEstado.alignment = TextAlignmentOptions.Center;
        etiquetaEstado.sortingOrder = 22;
        RectTransform rt = txtObj.GetComponent<RectTransform>();
        if (rt != null)
            rt.sizeDelta = new Vector2(6f, 1.4f);
    }

    private void Update()
    {
        if (etiquetaEstado != null)
            etiquetaEstado.transform.rotation = Quaternion.identity;

        if (!energiaActiva)
        {
            if (temporizadorEtiquetaOff > 0f)
            {
                temporizadorEtiquetaOff -= Time.deltaTime;
                if (temporizadorEtiquetaOff <= 0f && etiquetaEstado != null)
                    etiquetaEstado.text = "<size=2.0><color=#546E7A>[OFF]</color></size>";
            }
            return;
        }

        if (DialogueUI.EstaEnDialogo || MilaMemoryCutsceneUI.EstaEnRecuerdo || StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || KeypadUI.EstaAbierto)
            return;

        if (jugador == null)
        {
            BuscarJugador();
            return;
        }

        if (enfriamientoSonidoAlarma > 0f)
            enfriamientoSonidoAlarma -= Time.deltaTime;

        // Si no tiene bloqueado al intruso, barre suavemente de lado a lado; si lo detecta, apunta directo a Artur
        if (!DetectandoIntruso)
        {
            float angulo = anguloCentralGrados + Mathf.Sin(Time.time * velocidadBarrido + desfaseTiempo) * amplitudBarridoGrados;
            ActualizarOrientacion(angulo);
        }

        float distancia = Vector2.Distance(transform.position, jugador.position);
        bool veIntruso = ComprobarJugadorEnHazLaser(distancia);

        if (veIntruso)
        {
            // Seguir levemente el movimiento del intruso al fijarlo
            Vector2 dirIntruso = ((Vector2)jugador.position - (Vector2)transform.position).normalized;
            float anguloHaciaJugador = Mathf.Atan2(dirIntruso.y, dirIntruso.x) * Mathf.Rad2Deg - 90f;
            if (progresoDeteccion > 0.35f)
                ActualizarOrientacion(anguloHaciaJugador);

            progresoDeteccion = Mathf.MoveTowards(progresoDeteccion, 1.25f, Time.deltaTime * 3.1f);

            if (progresoDeteccion >= 0.85f)
            {
                DetectandoIntruso = true;
                float parpadeo = 0.38f + 0.16f * Mathf.Abs(Mathf.Sin(Time.time * 16f));
                if (renderConoLaser != null)
                    renderConoLaser.color = new Color(1f, 0.08f, 0.12f, parpadeo);
                if (etiquetaEstado != null)
                    etiquetaEstado.text = "<color=#FF1744>¡ALARMA LÁSER!</color>";

                AlertarGuardiasCercanos(jugador.position);
            }
            else
            {
                if (renderConoLaser != null)
                    renderConoLaser.color = new Color(1f, 0.65f, 0.12f, 0.36f);
                if (etiquetaEstado != null)
                    etiquetaEstado.text = "<color=#FFD54F>¡ESCANEO!</color>";
            }
        }
        else
        {
            progresoDeteccion = Mathf.MoveTowards(progresoDeteccion, 0f, Time.deltaTime * 1.4f);
            if (progresoDeteccion < 0.45f)
                DetectandoIntruso = false;

            if (renderConoLaser != null)
            {
                float pulsoLaser = 0.24f + 0.04f * Mathf.Sin(Time.time * 6f + desfaseTiempo);
                renderConoLaser.color = new Color(1f, 0.14f, 0.20f, pulsoLaser);
            }
            if (etiquetaEstado != null && !DetectandoIntruso)
                etiquetaEstado.text = "";
        }
    }

    private void ActualizarOrientacion(float anguloGrados)
    {
        if (cabezalRotatorio != null)
            cabezalRotatorio.rotation = Quaternion.Euler(0f, 0f, anguloGrados);

        float rad = (anguloGrados + 90f) * Mathf.Deg2Rad;
        direccionMirada = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;
    }

    private bool ComprobarJugadorEnHazLaser(float distancia)
    {
        if (jugador == null || distancia > alcanceLaser || distancia < 0.2f)
            return false;

        Vector2 dirAlJugador = ((Vector2)jugador.position - (Vector2)transform.position).normalized;
        float angulo = Vector2.Angle(direccionMirada, dirAlJugador);
        if (angulo > aperturaConoGrados * 0.5f)
            return false;

        // Comprobar obstáculos sólidos (tabiques de quirófano, muros, taquillas de morgue cubren del láser)
        RaycastHit2D[] hits = Physics2D.LinecastAll(transform.position, jugador.position);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || hit.collider.isTrigger)
                continue;
            if (hit.collider.gameObject == gameObject || hit.collider.transform == jugador)
                continue;
            if (hit.collider.GetComponent<EnemySimple>() != null || hit.collider.GetComponent<DialogueNPC>() != null)
                continue;
            return false;
        }
        return true;
    }

    private void AlertarGuardiasCercanos(Vector2 posicionIntruso)
    {
        if (enfriamientoSonidoAlarma <= 0f)
        {
            enfriamientoSonidoAlarma = 1.85f;
            ProceduralAudioManager.AsegurarInstancia().ReproducirAlarmaCamara();
        }

        EnemySimple[] guardias = FindObjectsByType<EnemySimple>();
        foreach (EnemySimple g in guardias)
        {
            if (g == null)
                continue;
            if (Vector2.Distance(transform.position, g.transform.position) <= radioAlertaGuardias)
            {
                g.AlertarPorCamara(posicionIntruso);
            }
        }
    }

    public void CortarEnergia()
    {
        energiaActiva = false;
        DetectandoIntruso = false;
        progresoDeteccion = 0f;

        if (renderConoLaser != null)
            renderConoLaser.enabled = false;
        if (renderCabezal != null && spriteCabezalApagadoCache != null)
            renderCabezal.sprite = spriteCabezalApagadoCache;
        if (etiquetaEstado != null)
        {
            etiquetaEstado.text = "<color=#80CBC4>CÁMARA APAGADA</color>";
            temporizadorEtiquetaOff = 2.6f;
        }
    }

    // =========================================================================
    // SPRITES PIXEL-ART PROCEDURALES DE LA CÁMARA Y EL HAZ LÁSER
    // =========================================================================
    private static Sprite GenerarSpriteSoportePared()
    {
        const int res = 24;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
        Vector2 c = new Vector2(11.5f, 11.5f);
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c);
                tex.SetPixel(x, y, d <= 6.5f ? new Color(0.14f, 0.17f, 0.21f, 1f) : Color.clear);
            }
        }
        tex.Apply();
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), 28f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sp;
    }

    private static Sprite GenerarSpriteCabezalCamara(bool activa)
    {
        const int res = 32;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

        Color carcasa = activa ? new Color(0.76f, 0.80f, 0.85f, 1f) : new Color(0.35f, 0.38f, 0.42f, 1f);
        Color borde = new Color(0.12f, 0.15f, 0.19f, 1f);
        Color lente = activa ? new Color(0.95f, 0.16f, 0.20f, 1f) : new Color(0.16f, 0.18f, 0.22f, 1f);
        Color led = activa ? new Color(1f, 0.12f, 0.16f, 1f) : new Color(0.22f, 0.25f, 0.28f, 1f);

        int cx = res / 2;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                tex.SetPixel(x, y, Color.clear);

                // Cuerpo rectangular de cámara CCTV apuntando hacia +Y local (y = 8..25, x = cx-6..cx+6)
                if (y >= 8 && y <= 25 && Mathf.Abs(x - cx) <= 6)
                {
                    bool esBorde = (y == 8 || y == 25 || Mathf.Abs(x - cx) == 6);
                    if (esBorde)
                        tex.SetPixel(x, y, borde);
                    else if (y >= 22)
                        tex.SetPixel(x, y, Mathf.Abs(x - cx) <= 3 ? lente : borde); // Visera y óptica frontal
                    else if (y >= 13 && y <= 15 && Mathf.Abs(x - cx) <= 1)
                        tex.SetPixel(x, y, led); // Piloto LED superior
                    else
                        tex.SetPixel(x, y, x < cx ? carcasa : new Color(carcasa.r * 0.8f, carcasa.g * 0.82f, carcasa.b * 0.85f, 1f));
                }
            }
        }
        tex.Apply();
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.35f), 28f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sp;
    }

    private static Sprite GenerarSpriteConoLaser()
    {
        const int w = 96;
        const int h = 128;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

        float cx = (w - 1) * 0.5f;
        for (int y = 0; y < h; y++)
        {
            float progresoY = y / (float)(h - 1); // 0 en la lente -> 1 en el extremo del haz
            float semiAncho = Mathf.Lerp(1.5f, cx - 2f, progresoY);

            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Abs(x - cx);
                if (dx > semiAncho || progresoY < 0.02f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float atenDist = 1f - Mathf.Pow(progresoY, 1.35f);
                float normBorde = dx / Mathf.Max(1f, semiAncho);

                // Haz láser central fino + bordes láser marcados + abanico de escaneo translúcido
                float intensidad = 0.42f;
                if (dx <= 1.4f)
                    intensidad = 1.0f; // Rayo láser central intenso
                else if (normBorde >= 0.88f)
                    intensidad = 0.88f; // Líneas láser exteriores del cono
                else if (y % 6 == 0)
                    intensidad = 0.56f; // Líneas de barrido

                float alfa = Mathf.Clamp01(intensidad * atenDist);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }
        tex.Apply();
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), 128f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sp;
    }
}
