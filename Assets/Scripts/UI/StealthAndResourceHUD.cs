using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD táctico de la Fase 3 en la esquina superior derecha con ICONOS PIXEL-ART reales:
// 1. Estado de Sigilo (OCULTO / SOSPECHA ? / ¡ALERTA !)
// 2. Icono de Balas 9mm + Contador (Cargador / Reserva) y [F] Disparar / [R] Recargar
// 3. Icono de Botiquín Médico + Contador y [Q] Curar + [Shift] Esquivar
public class StealthAndResourceHUD : MonoBehaviour
{
    public static StealthAndResourceHUD Instancia { get; private set; }

    private TMP_Text textoSigilo;
    private TMP_Text textoMunicion;
    private TMP_Text textoBotiquines;
    private Image barraFondoSigilo;
    private Image iconoBalasUI;
    private Image iconoBotiquinUI;

    public static StealthAndResourceHUD AsegurarEnCanvas()
    {
        if (Instancia != null)
            return Instancia;

        StealthAndResourceHUD existente = FindAnyObjectByType<StealthAndResourceHUD>();
        if (existente != null)
        {
            Instancia = existente;
            return Instancia;
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return null;

        GameObject panelObj = new GameObject("HUD_Tactico_Fase3", typeof(RectTransform));
        panelObj.transform.SetParent(canvas.transform, false);

        RectTransform rt = panelObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-28f, -26f);
        rt.sizeDelta = new Vector2(510f, 134f);

        Image fondo = panelObj.AddComponent<Image>();
        fondo.color = new Color(0.03f, 0.04f, 0.07f, 0.90f);
        fondo.raycastTarget = false;

        Instancia = panelObj.AddComponent<StealthAndResourceHUD>();
        Instancia.ConstruirTextosEIconos();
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
        if (textoSigilo == null)
            ConstruirTextosEIconos();
    }

    private void ConstruirTextosEIconos()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        GameObject barraSup = new GameObject("Borde_Sigilo", typeof(RectTransform));
        barraSup.transform.SetParent(transform, false);
        RectTransform rBarra = barraSup.GetComponent<RectTransform>();
        rBarra.anchorMin = new Vector2(0f, 1f);
        rBarra.anchorMax = new Vector2(1f, 1f);
        rBarra.pivot = new Vector2(0.5f, 1f);
        rBarra.anchoredPosition = Vector2.zero;
        rBarra.sizeDelta = new Vector2(0f, 4f);
        barraFondoSigilo = barraSup.AddComponent<Image>();
        barraFondoSigilo.color = new Color(0.28f, 0.82f, 0.95f, 0.95f);

        textoSigilo = CrearLinea("Txt_Sigilo", new Vector2(-14f, -14f), 18.5f, new Color(0.45f, 0.88f, 1f));
        textoMunicion = CrearLinea("Txt_Municion", new Vector2(-46f, -52f), 17.5f, new Color(1f, 0.85f, 0.32f));
        textoBotiquines = CrearLinea("Txt_Botiquines", new Vector2(-46f, -92f), 17f, new Color(0.65f, 0.95f, 0.70f));

        // Icono visual de Balas 9mm a la derecha de la fila de munición
        Texture2D texBalas = new Texture2D(48, 48, TextureFormat.RGBA32, false);
        texBalas.filterMode = FilterMode.Point;
        SolidSprite.PintarCajaMunicion9mm(texBalas, 48);
        texBalas.Apply();
        iconoBalasUI = CrearIconoUI("Icono_Balas_HUD", Sprite.Create(texBalas, new Rect(0, 0, 48, 48), new Vector2(0.5f, 0.5f), 48f), new Vector2(-12f, -66f));

        // Icono visual de Botiquín Médico a la derecha de la fila de botiquines
        Texture2D texBot = new Texture2D(48, 48, TextureFormat.RGBA32, false);
        texBot.filterMode = FilterMode.Point;
        SolidSprite.PintarBotiquinMedico(texBot, 48);
        texBot.Apply();
        iconoBotiquinUI = CrearIconoUI("Icono_Botiquin_HUD", Sprite.Create(texBot, new Rect(0, 0, 48, 48), new Vector2(0.5f, 0.5f), 48f), new Vector2(-12f, -106f));
    }

    private Image CrearIconoUI(string nombre, Sprite sp, Vector2 posDesdeArribaDer)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(1f, 1f);
        r.anchorMax = new Vector2(1f, 1f);
        r.pivot = new Vector2(1f, 0.5f);
        r.anchoredPosition = posDesdeArribaDer;
        r.sizeDelta = new Vector2(30f, 30f);

        Image img = go.AddComponent<Image>();
        img.sprite = sp;
        img.raycastTarget = false;
        return img;
    }

    private TMP_Text CrearLinea(string nombre, Vector2 pos, float tamFuente, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0f, 1f);
        r.anchorMax = new Vector2(1f, 1f);
        r.pivot = new Vector2(1f, 1f);
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(-24f, 32f);

        TMP_Text t = go.AddComponent<TextMeshProUGUI>();
        t.fontSize = tamFuente;
        t.color = color;
        t.alignment = TextAlignmentOptions.Right;
        t.raycastTarget = false;
        return t;
    }

    private void Update()
    {
        bool ocultar = StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || MilaMemoryCutsceneUI.EstaEnRecuerdo;
        if (textoSigilo != null && textoSigilo.gameObject.activeSelf == ocultar)
        {
            foreach (Transform hijo in transform)
                hijo.gameObject.SetActive(!ocultar);
            Image imgFondo = GetComponent<Image>();
            if (imgFondo != null)
                imgFondo.enabled = !ocultar;
        }
        if (ocultar)
            return;

        ActualizarEstadoSigilo();
        ActualizarRecursos();
    }

    private void ActualizarEstadoSigilo()
    {
        EnemySimple[] enemigos = FindObjectsByType<EnemySimple>();
        bool enAlerta = false;
        bool enSospecha = false;
        bool alertaPorCamara = false;

        SecurityCameraLaser[] camaras = FindObjectsByType<SecurityCameraLaser>();
        foreach (SecurityCameraLaser cam in camaras)
        {
            if (cam != null && cam.EnergiaActiva && cam.DetectandoIntruso)
            {
                enAlerta = true;
                alertaPorCamara = true;
                break;
            }
            if (cam != null && cam.EnergiaActiva && cam.SospechandoIntruso)
            {
                enSospecha = true;
            }
        }

        foreach (EnemySimple e in enemigos)
        {
            if (e == null || e.Estado == EnemySimple.EstadoEnemigo.Muerto)
                continue;

            if (e.Estado == EnemySimple.EstadoEnemigo.Detectar ||
                e.Estado == EnemySimple.EstadoEnemigo.Perseguir ||
                e.Estado == EnemySimple.EstadoEnemigo.Atacar)
            {
                enAlerta = true;
                break;
            }
            if (e.Estado == EnemySimple.EstadoEnemigo.Sospechar ||
                e.Estado == EnemySimple.EstadoEnemigo.Buscar)
            {
                enSospecha = true;
            }
        }

        if (enAlerta)
        {
            textoSigilo.text = alertaPorCamara
                ? "<b>SIGILO:</b> <color=#FF1744>¡CÁMARA LÁSER — GUARDIAS ALERTADOS (!)</color>"
                : "<b>SIGILO:</b> <color=#FF5252>¡ALERTA — DETECTADO (!)</color>";
            if (barraFondoSigilo != null)
                barraFondoSigilo.color = new Color(0.95f, 0.20f, 0.20f, 0.95f);
        }
        else if (enSospecha)
        {
            textoSigilo.text = "<b>SIGILO:</b> <color=#FFD54F>SOSPECHA / BUSCANDO (?)</color>";
            if (barraFondoSigilo != null)
                barraFondoSigilo.color = new Color(1f, 0.80f, 0.20f, 0.95f);
        }
        else
        {
            textoSigilo.text = "<b>SIGILO:</b> <color=#4FC3F7>OCULTO</color>";
            if (barraFondoSigilo != null)
                barraFondoSigilo.color = new Color(0.28f, 0.82f, 0.95f, 0.95f);
        }
    }

    private void ActualizarRecursos()
    {
        PlayerResources rec = PlayerResources.Instancia;
        if (rec == null)
            rec = FindAnyObjectByType<PlayerResources>();

        if (rec != null)
        {
            textoMunicion.text = $"<b>BALAS 9MM: {rec.BalasEnCargador}/{rec.BalasReserva}</b>  <size=13.5><color=#CFD8DC>[F] Disparar [R] Recargar</color></size>";
            textoBotiquines.text = $"<b>BOTIQUINES: {rec.Botiquines}</b>  <size=13.5><color=#CFD8DC>[Q] Curar (+2♥) [Shift] Esquivar</color></size>";
        }
    }
}
