using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sistema de Nivel de Alarma y Refuerzos (Comisaría del Distrito Rojo):
// - Un DISPARO dentro de la zona, o un guardia que detecta a Artur durante más de ~2 segundos (da la voz de alarma
//   pulsando el panel), activa una sirena roja durante 20 segundos y entran 2 guardias de refuerzo por la puerta.
// - Se evita con sigilo: derribos por la espalda [E], sabotear los paneles de alarma [E] o cortar la Caja Eléctrica.
public class AlarmSystemManager : MonoBehaviour
{
    public static AlarmSystemManager Instancia { get; private set; }
    public static bool AlarmaActiva { get; private set; }

    private Rect zona;
    private bool zonaDefinida;
    private bool desarmada;
    private float tiempoRestante;
    private float tiempoDetectado;
    private float proximaSirena;
    private float cooldown;
    private int activaciones;
    private int refuerzosGenerados;
    private const int MaxActivaciones = 3;
    private const int MaxRefuerzos = 6;
    private const float DuracionAlarma = 20f;

    private Vector2[] puntosRefuerzo;
    private Transform padreRefuerzos;
    private readonly List<AlarmPanelInteractable> paneles = new List<AlarmPanelInteractable>();
    private Transform jugador;

    private GameObject overlayRaiz;
    private Image overlayRojo;
    private TMP_Text textoAlarma;

    public bool EstaDesarmada => desarmada;

    public static AlarmSystemManager AsegurarInstancia()
    {
        if (Instancia != null) return Instancia;
        AlarmSystemManager ex = FindAnyObjectByType<AlarmSystemManager>();
        if (ex != null) { Instancia = ex; return ex; }
        GameObject go = new GameObject("Sistema_Alarma_Comisaria");
        Instancia = go.AddComponent<AlarmSystemManager>();
        return Instancia;
    }

    public void ConfigurarZona(Rect area, Vector2[] spawnsRefuerzo, Transform padre)
    {
        zona = area;
        zonaDefinida = true;
        puntosRefuerzo = spawnsRefuerzo;
        padreRefuerzos = padre;
        desarmada = false;
        AlarmaActiva = false;
        activaciones = 0;
        refuerzosGenerados = 0;
        paneles.Clear();
    }

    public void RegistrarPanel(AlarmPanelInteractable p)
    {
        if (p != null && !paneles.Contains(p)) paneles.Add(p);
    }

    public static void NotificarDisparo(Vector2 posicion)
    {
        if (Instancia == null || !Instancia.zonaDefinida) return;
        if (Instancia.zona.Contains(posicion))
            Instancia.Activar("¡EL DISPARO RESONÓ EN LA COMISARÍA!");
    }

    public void Desarmar()
    {
        if (desarmada) return;
        desarmada = true;
        if (AlarmaActiva) TerminarAlarma();
        CheckpointManager.AsegurarInstancia().MostrarAvisoPersonalizado(
            "✓ SISTEMA DE ALARMA SABOTEADO — YA NO SONARÁ LA SIRENA", new Color(0.55f, 1f, 0.70f), 3.2f);
        foreach (AlarmPanelInteractable p in paneles) if (p != null) p.MarcarSaboteado();
    }

    private void Update()
    {
        if (!zonaDefinida) return;
        if (jugador == null)
        {
            PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
            if (pm != null) jugador = pm.transform;
            return;
        }

        bool dentro = zona.Contains(jugador.position);
        if (!dentro)
        {
            tiempoDetectado = 0f;
            if (AlarmaActiva) TerminarAlarma();
            return;
        }
        if (TekkenFightManager.EstaEnPelea || DialogueUI.EstaEnDialogo) return;

        if (cooldown > 0f) cooldown -= Time.deltaTime;

        if (AlarmaActiva)
        {
            tiempoRestante -= Time.deltaTime;
            if (Time.time >= proximaSirena)
            {
                proximaSirena = Time.time + 1.6f;
                ProceduralAudioManager.AsegurarInstancia().ReproducirSirenaAlarma();
            }
            if (overlayRojo != null)
                overlayRojo.color = new Color(0.9f, 0.02f, 0.05f, 0.10f + 0.12f * Mathf.Abs(Mathf.Sin(Time.time * 4.5f)));
            if (textoAlarma != null)
                textoAlarma.text = "🚨 ALARMA ACTIVADA — REFUERZOS EN CAMINO (" + Mathf.CeilToInt(Mathf.Max(0f, tiempoRestante)) + "s)";
            if (tiempoRestante <= 0f) TerminarAlarma();
            return;
        }

        if (desarmada || cooldown > 0f || activaciones >= MaxActivaciones) return;

        // Detección: un guardia que ve a Artur más de 2.2 s llega al panel y da la voz de alarma
        bool hayDetectando = false;
        EnemySimple[] enemigos = FindObjectsByType<EnemySimple>();
        foreach (EnemySimple e in enemigos)
        {
            if (e == null || !zona.Contains(e.transform.position)) continue;
            if (e.Estado == EnemySimple.EstadoEnemigo.Detectar || e.Estado == EnemySimple.EstadoEnemigo.Perseguir || e.Estado == EnemySimple.EstadoEnemigo.Atacar)
            {
                hayDetectando = true;
                break;
            }
        }
        tiempoDetectado = hayDetectando ? tiempoDetectado + Time.deltaTime : Mathf.Max(0f, tiempoDetectado - Time.deltaTime * 0.5f);
        if (tiempoDetectado >= 2.2f)
        {
            tiempoDetectado = 0f;
            Activar("UN GUARDIA ACTIVÓ EL PANEL DE ALARMA");
        }
    }

    private void Activar(string motivo)
    {
        if (desarmada || AlarmaActiva || cooldown > 0f || activaciones >= MaxActivaciones) return;
        activaciones++;
        AlarmaActiva = true;
        tiempoRestante = DuracionAlarma;
        proximaSirena = 0f;
        ConstruirOverlay();
        if (overlayRaiz != null) overlayRaiz.SetActive(true);

        CheckpointManager.AsegurarInstancia().MostrarAvisoPersonalizado(
            "🚨 " + motivo + " — ENTRAN 2 GUARDIAS DE REFUERZO", new Color(1f, 0.30f, 0.30f), 3.4f);

        foreach (AlarmPanelInteractable p in paneles) if (p != null) p.ParpadearAlarma();
        GenerarRefuerzos();
    }

    private void TerminarAlarma()
    {
        AlarmaActiva = false;
        cooldown = 14f;
        tiempoDetectado = 0f;
        if (overlayRaiz != null) overlayRaiz.SetActive(false);
        if (jugador != null && zona.Contains(jugador.position))
            CheckpointManager.AsegurarInstancia().MostrarAvisoPersonalizado("La sirena se apagó. Los guardias siguen buscándote.", new Color(1f, 0.85f, 0.4f), 2.6f);
    }

    private void GenerarRefuerzos()
    {
        if (puntosRefuerzo == null || puntosRefuerzo.Length == 0 || padreRefuerzos == null) return;
        for (int i = 0; i < 2 && refuerzosGenerados < MaxRefuerzos; i++)
        {
            Vector2 p = puntosRefuerzo[(refuerzosGenerados) % puntosRefuerzo.Length];
            refuerzosGenerados++;
            EnemySimple e = Act2BuildHelpers.Enemigo(padreRefuerzos, "Perseguidor_Refuerzo_" + refuerzosGenerados, p, 4, 2.7f, 1);
            if (jugador != null) e.AlertarPorCamara(jugador.position);
        }
    }

    private void ConstruirOverlay()
    {
        if (overlayRaiz != null) return;
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        overlayRaiz = new GameObject("Overlay_Alarma_Roja", typeof(RectTransform));
        overlayRaiz.transform.SetParent(canvas.transform, false);
        RectTransform r = overlayRaiz.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        overlayRojo = overlayRaiz.AddComponent<Image>();
        overlayRojo.color = new Color(0.9f, 0.02f, 0.05f, 0.12f);
        overlayRojo.raycastTarget = false;

        GameObject t = new GameObject("Texto_Alarma", typeof(RectTransform));
        t.transform.SetParent(overlayRaiz.transform, false);
        RectTransform rt = t.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -86f); rt.sizeDelta = new Vector2(1100f, 48f);
        textoAlarma = t.AddComponent<TextMeshProUGUI>();
        textoAlarma.fontSize = 26f; textoAlarma.fontStyle = FontStyles.Bold;
        textoAlarma.color = new Color(1f, 0.85f, 0.85f);
        textoAlarma.alignment = TextAlignmentOptions.Center;
        textoAlarma.raycastTarget = false;
        overlayRaiz.SetActive(false);
    }
}

// Panel de alarma de pared: Artur puede sabotearlo con [E] para desactivar el sistema completo.
public class AlarmPanelInteractable : MonoBehaviour, IInteractable
{
    private bool saboteado;
    private float parpadeoHasta;
    private SpriteRenderer sr;

    private void Awake() { sr = GetComponent<SpriteRenderer>(); }

    public string ObtenerTextoInteraccion()
    {
        return saboteado ? "✓ Panel de alarma sabotado" : "[E] Sabotear panel de alarma (evita sirena y refuerzos)";
    }

    public bool PuedeInteractuar() { return !saboteado && gameObject.activeInHierarchy; }

    public void Interactuar()
    {
        if (saboteado) return;
        ProceduralAudioManager.AsegurarInstancia().ReproducirCorteElectrico();
        AlarmSystemManager.AsegurarInstancia().Desarmar();
    }

    public void MarcarSaboteado()
    {
        saboteado = true;
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = new Color(0.35f, 0.35f, 0.38f, 1f);
    }

    public void ParpadearAlarma() { parpadeoHasta = Time.time + 20f; }

    private void Update()
    {
        if (saboteado) return;
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;
        sr.color = Time.time < parpadeoHasta
            ? Color.Lerp(Color.white, new Color(1f, 0.25f, 0.25f), 0.5f + 0.5f * Mathf.Sin(Time.time * 10f))
            : Color.white;
    }
}
