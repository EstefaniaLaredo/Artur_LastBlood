using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sistema automático de Puntos de Control (Checkpoints) y recuperación al caer en combate o evadir enemigos.
// Guarda la posición y límites de cámara cada vez que Artur entra en un nuevo escenario (Calle, Oficina, Almacén, Club, Bóveda).
public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instancia { get; private set; }

    private Vector3 posicionCheckpoint = new Vector3(-20f, -27f, 0f);
    private Vector2 camaraMinCheckpoint = new Vector2(-36f, -38f);
    private Vector2 camaraMaxCheckpoint = new Vector2(36f, -10f);
    private string nombreZonaCheckpoint = "Calle Central";

    private CanvasGroup bannerCanvasGroup;
    private TMP_Text textoBanner;
    private GameObject panelCaidoMapa;
    private Health saludArtur;
    private Coroutine corrutinaBanner;

    public string NombreUltimoCheckpoint => nombreZonaCheckpoint;

    public static CheckpointManager AsegurarInstancia()
    {
        if (Instancia != null)
            return Instancia;

        CheckpointManager existente = FindAnyObjectByType<CheckpointManager>();
        if (existente != null)
        {
            Instancia = existente;
            return Instancia;
        }

        GameObject go = new GameObject("Checkpoint_Manager");
        Instancia = go.AddComponent<CheckpointManager>();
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
    }

    private void Start()
    {
        PlayerMovement artur = FindAnyObjectByType<PlayerMovement>();
        if (artur != null)
        {
            posicionCheckpoint = artur.transform.position;
            saludArtur = artur.GetComponent<Health>();
            if (saludArtur != null)
            {
                saludArtur.OnMuerte -= AlMorirArturEnMapa;
                saludArtur.OnMuerte += AlMorirArturEnMapa;
            }
        }
        ConstruirUI();
    }

    private void OnDestroy()
    {
        if (saludArtur != null)
            saludArtur.OnMuerte -= AlMorirArturEnMapa;
    }

    private void ConstruirUI()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return;

        // 1. Banner discreto de "Punto de Control Guardado" arriba al centro
        GameObject bannerObj = new GameObject("Banner_Checkpoint", typeof(RectTransform));
        bannerObj.transform.SetParent(canvas.transform, false);
        RectTransform rBan = bannerObj.GetComponent<RectTransform>();
        rBan.anchorMin = new Vector2(0.5f, 1f);
        rBan.anchorMax = new Vector2(0.5f, 1f);
        rBan.pivot = new Vector2(0.5f, 1f);
        rBan.anchoredPosition = new Vector2(0f, -28f);
        rBan.sizeDelta = new Vector2(720f, 44f);

        Image imgBan = bannerObj.AddComponent<Image>();
        imgBan.color = new Color(0.04f, 0.06f, 0.10f, 0.90f);
        imgBan.raycastTarget = false;

        bannerCanvasGroup = bannerObj.AddComponent<CanvasGroup>();
        bannerCanvasGroup.alpha = 0f;

        GameObject txtObj = new GameObject("Texto_Banner", typeof(RectTransform));
        txtObj.transform.SetParent(bannerObj.transform, false);
        RectTransform rTxt = txtObj.GetComponent<RectTransform>();
        rTxt.anchorMin = Vector2.zero;
        rTxt.anchorMax = Vector2.one;
        rTxt.offsetMin = Vector2.zero;
        rTxt.offsetMax = Vector2.zero;

        textoBanner = txtObj.AddComponent<TextMeshProUGUI>();
        textoBanner.fontSize = 17f;
        textoBanner.color = new Color(0.55f, 0.95f, 0.68f, 1f);
        textoBanner.alignment = TextAlignmentOptions.Center;
        textoBanner.raycastTarget = false;

        // 2. Panel por si Artur cae a 0 de vida en el mapa exterior (fuera de la arena 1vs1)
        panelCaidoMapa = new GameObject("Panel_Checkpoint_Mapa", typeof(RectTransform));
        panelCaidoMapa.transform.SetParent(canvas.transform, false);
        RectTransform rCaido = panelCaidoMapa.GetComponent<RectTransform>();
        rCaido.anchorMin = new Vector2(0.5f, 0.5f);
        rCaido.anchorMax = new Vector2(0.5f, 0.5f);
        rCaido.sizeDelta = new Vector2(680f, 230f);

        Image imgCaido = panelCaidoMapa.AddComponent<Image>();
        imgCaido.color = new Color(0.03f, 0.04f, 0.07f, 0.96f);

        GameObject t1 = new GameObject("Titulo_Caido", typeof(RectTransform));
        t1.transform.SetParent(panelCaidoMapa.transform, false);
        t1.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 48f);
        t1.GetComponent<RectTransform>().sizeDelta = new Vector2(620f, 48f);
        TMP_Text tmp1 = t1.AddComponent<TextMeshProUGUI>();
        tmp1.text = "ARTUR HA CAÍDO HERIDO";
        tmp1.fontSize = 30f;
        tmp1.fontStyle = FontStyles.Bold;
        tmp1.color = new Color(0.95f, 0.25f, 0.25f);
        tmp1.alignment = TextAlignmentOptions.Center;

        GameObject t2 = new GameObject("Sub_Caido", typeof(RectTransform));
        t2.transform.SetParent(panelCaidoMapa.transform, false);
        t2.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -26f);
        t2.GetComponent<RectTransform>().sizeDelta = new Vector2(620f, 70f);
        TMP_Text tmp2 = t2.AddComponent<TextMeshProUGUI>();
        tmp2.text = "Pulsa <b>[ENTER]</b> para reaparecer en el último Punto de Control\n<size=17><color=#90CAF9>(Usa Botiquines con [Q] cuando tu barra de vida baje)</color></size>";
        tmp2.fontSize = 20f;
        tmp2.color = Color.white;
        tmp2.alignment = TextAlignmentOptions.Center;

        panelCaidoMapa.SetActive(false);
    }

    private void Update()
    {
        if (panelCaidoMapa != null && panelCaidoMapa.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
            {
                panelCaidoMapa.SetActive(false);
                RestaurarUltimoCheckpoint(4);
            }
        }
    }

    private void AlMorirArturEnMapa()
    {
        if (TekkenFightManager.EstaEnPelea)
            return;

        if (panelCaidoMapa != null)
        {
            panelCaidoMapa.transform.SetAsLastSibling();
            panelCaidoMapa.SetActive(true);
        }
    }

    public void GuardarCheckpoint(Vector3 posicion, Vector2 camMin, Vector2 camMax, string nombreZona, bool mostrarAviso = true)
    {
        posicionCheckpoint = posicion;
        camaraMinCheckpoint = camMin;
        camaraMaxCheckpoint = camMax;
        nombreZonaCheckpoint = nombreZona;

        if (mostrarAviso && gameObject.activeInHierarchy)
        {
            if (corrutinaBanner != null)
                StopCoroutine(corrutinaBanner);
            corrutinaBanner = StartCoroutine(MostrarAvisoCheckpoint(nombreZona));
        }
    }

    public void RestaurarUltimoCheckpoint(int vidaRestaurada = 4)
    {
        PlayerMovement artur = FindAnyObjectByType<PlayerMovement>();
        if (artur == null)
            return;

        artur.transform.position = posicionCheckpoint;
        Rigidbody2D rb = artur.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = posicionCheckpoint;
            rb.linearVelocity = Vector2.zero;
        }

        Health salud = artur.GetComponent<Health>();
        if (salud != null)
        {
            int objetivoVida = (vidaRestaurada == 4 && salud.VidaMaxima > 5) ? (salud.VidaMaxima - 1) : vidaRestaurada;
            salud.RestaurarVidaEspecifica(Mathf.Clamp(objetivoVida, 1, salud.VidaMaxima));
            salud.ActivarInvulnerabilidadTemporal(1.5f);
        }

        CameraFollow cam = FindAnyObjectByType<CameraFollow>();
        if (cam != null)
        {
            cam.EstablecerLimites(camaraMinCheckpoint, camaraMaxCheckpoint);
            cam.SeguirInmediatamente();
        }
    }

    public void EvadirHaciaEntradaSegura(EnemySimple enemigoActual)
    {
        if (enemigoActual != null)
            enemigoActual.ReiniciarTrasEvasion();

        // Retroceder a Artur hacia el punto seguro de entrada de la sala actual con 1 de vida (herido, necesita botiquín [Q])
        RestaurarUltimoCheckpoint(1);
    }

    public void MostrarAvisoPersonalizado(string mensaje, Color colorTexto, float segundosVisible = 3.0f)
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (corrutinaBanner != null)
            StopCoroutine(corrutinaBanner);
        corrutinaBanner = StartCoroutine(CorrutinaBannerPersonalizado(mensaje, colorTexto, segundosVisible));
    }

    private IEnumerator MostrarAvisoCheckpoint(string zona)
    {
        yield return CorrutinaBannerPersonalizado(
            $"✓ PUNTO DE CONTROL GUARDADO — {zona.ToUpperInvariant()}",
            new Color(0.55f, 0.95f, 0.68f, 1f),
            2.0f
        );
    }

    private IEnumerator CorrutinaBannerPersonalizado(string mensaje, Color color, float segundosVisible)
    {
        if (bannerCanvasGroup == null || textoBanner == null)
            yield break;

        textoBanner.color = color;
        textoBanner.text = mensaje;
        float t = 0f;
        while (t < 0.22f)
        {
            t += Time.unscaledDeltaTime;
            bannerCanvasGroup.alpha = Mathf.Clamp01(t / 0.22f);
            yield return null;
        }
        yield return new WaitForSecondsRealtime(segundosVisible);
        t = 0f;
        while (t < 0.45f)
        {
            t += Time.unscaledDeltaTime;
            bannerCanvasGroup.alpha = 1f - Mathf.Clamp01(t / 0.45f);
            yield return null;
        }
        bannerCanvasGroup.alpha = 0f;
    }
}
