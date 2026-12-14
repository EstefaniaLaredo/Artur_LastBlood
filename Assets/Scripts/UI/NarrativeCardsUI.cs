using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

// Contadores simples de la partida para la pantalla de estadísticas.
public static class GameStats
{
    public static int EnemigosDerrotados;
    public static int DerribosSigilo;
    public static int JefesDerrotados;

    public static void Reiniciar() { EnemigosDerrotados = 0; DerribosSigilo = 0; JefesDerrotados = 0; }
}

// Secuencia narrativa cinematográfica reutilizable (cierre de acto, final del juego, intros):
// - Opcionalmente reproduce un video .mp4 desde StreamingAssets (si el archivo existe; [TAB] para saltarlo).
// - Luego muestra tarjetas de texto con efecto máquina de escribir ([ENTER]/[ESPACIO]/clic para avanzar).
// - Opcionalmente cierra con pantalla de estadísticas y botón para volver al menú principal.
public class NarrativeCardsUI : MonoBehaviour
{
    public static bool EstaActiva { get; private set; }

    private GameObject raiz;
    private TMP_Text texto;
    private TMP_Text aviso;
    private RawImage pantallaVideo;
    private VideoPlayer reproductor;
    private AudioSource audioVideo;
    private RenderTexture rt;
    private bool avanzar;
    private bool saltarVideo;
    private float escalaPrevia = 1f;

    public static void Mostrar(string[] tarjetas, string videoStreaming, bool conEstadisticas, Action alTerminar)
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null || EstaActiva) { alTerminar?.Invoke(); return; }
        GameObject go = new GameObject("Narrativa_Cinematica", typeof(RectTransform));
        go.transform.SetParent(canvas.transform, false);
        NarrativeCardsUI ui = go.AddComponent<NarrativeCardsUI>();
        ui.StartCoroutine(ui.Secuencia(tarjetas, videoStreaming, conEstadisticas, alTerminar));
    }

    private void Update()
    {
        if (!EstaActiva) return;
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            avanzar = true;
        if (Input.GetKeyDown(KeyCode.Tab))
            saltarVideo = true;
    }

    private void Construir()
    {
        raiz = gameObject;
        RectTransform r = GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        Image fondo = gameObject.AddComponent<Image>();
        fondo.color = Color.black;

        GameObject v = new GameObject("Video", typeof(RectTransform));
        v.transform.SetParent(transform, false);
        RectTransform rv = v.GetComponent<RectTransform>();
        rv.anchorMin = new Vector2(0.05f, 0.09f); rv.anchorMax = new Vector2(0.95f, 0.93f);
        rv.offsetMin = Vector2.zero; rv.offsetMax = Vector2.zero;
        pantallaVideo = v.AddComponent<RawImage>();
        pantallaVideo.color = new Color(1, 1, 1, 0);
        pantallaVideo.raycastTarget = false;

        GameObject t = new GameObject("Texto", typeof(RectTransform));
        t.transform.SetParent(transform, false);
        RectTransform rt2 = t.GetComponent<RectTransform>();
        rt2.anchorMin = new Vector2(0.5f, 0.5f); rt2.anchorMax = new Vector2(0.5f, 0.5f);
        rt2.sizeDelta = new Vector2(1200f, 600f);
        texto = t.AddComponent<TextMeshProUGUI>();
        texto.fontSize = 34f; texto.color = new Color(0.92f, 0.90f, 0.84f);
        texto.alignment = TextAlignmentOptions.Center;
        texto.textWrappingMode = TextWrappingModes.Normal;
        texto.raycastTarget = false;

        GameObject a = new GameObject("Aviso", typeof(RectTransform));
        a.transform.SetParent(transform, false);
        RectTransform ra = a.GetComponent<RectTransform>();
        ra.anchorMin = new Vector2(0.5f, 0f); ra.anchorMax = new Vector2(0.5f, 0f); ra.pivot = new Vector2(0.5f, 0f);
        ra.anchoredPosition = new Vector2(0f, 36f); ra.sizeDelta = new Vector2(900f, 40f);
        aviso = a.AddComponent<TextMeshProUGUI>();
        aviso.fontSize = 20f; aviso.color = new Color(0.8f, 0.8f, 0.8f, 0.8f);
        aviso.alignment = TextAlignmentOptions.Center;
        aviso.text = "";
        aviso.raycastTarget = false;
    }

    private IEnumerator Secuencia(string[] tarjetas, string video, bool estadisticas, Action alTerminar)
    {
        Construir();
        EstaActiva = true;
        escalaPrevia = Time.timeScale;
        Time.timeScale = 0f;
        transform.SetAsLastSibling();

        // 1. Video opcional
        string ruta = string.IsNullOrEmpty(video) ? null : Path.Combine(Application.streamingAssetsPath, video);
        if (!string.IsNullOrEmpty(ruta) && File.Exists(ruta))
            yield return StartCoroutine(ReproducirVideo(ruta));

        // 2. Tarjetas de texto
        if (tarjetas != null)
        {
            foreach (string tarjeta in tarjetas)
            {
                avanzar = false;
                aviso.text = "";
                texto.text = tarjeta;
                texto.maxVisibleCharacters = 0;
                texto.ForceMeshUpdate();
                int total = texto.textInfo.characterCount;
                int visibles = 0;
                float acum = 0f;
                while (visibles < total && !avanzar)
                {
                    acum += Time.unscaledDeltaTime * 48f;
                    int nuevo = Mathf.Min(total, Mathf.FloorToInt(acum));
                    if (nuevo != visibles)
                    {
                        visibles = nuevo;
                        texto.maxVisibleCharacters = visibles;
                        if (visibles % 3 == 0) ProceduralAudioManager.AsegurarInstancia().ReproducirTecla();
                    }
                    yield return null;
                }
                texto.maxVisibleCharacters = 99999;
                avanzar = false;
                aviso.text = "► [ENTER / CLIC] continuar ◄";
                while (!avanzar) { aviso.alpha = 0.5f + 0.5f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 3f)); yield return null; }
                avanzar = false;
            }
        }

        // 3. Estadísticas opcionales + volver al menú
        bool volverAlMenu = false;
        if (estadisticas)
        {
            EvidenceJournal diario = FindAnyObjectByType<EvidenceJournal>();
            int pistas = diario != null ? diario.CantidadPistas : 0;
            texto.maxVisibleCharacters = 99999;
            texto.text =
                "<size=46><color=#FFD54F><b>ESTADÍSTICAS DE TU PARTIDA</b></color></size>\n\n" +
                "Pistas descubiertas: <b><color=#81D4FA>" + pistas + "</color></b>\n" +
                "Enemigos derrotados: <b><color=#FF8A65>" + GameStats.EnemigosDerrotados + "</color></b>\n" +
                "Jefes derrotados: <b><color=#E53935>" + GameStats.JefesDerrotados + "</color></b>";
            aviso.text = "► [ENTER] Volver al menú principal ◄";
            avanzar = false;
            while (!avanzar) yield return null;
            volverAlMenu = true;
        }

        EstaActiva = false;
        Time.timeScale = escalaPrevia <= 0f ? 1f : escalaPrevia;
        if (rt != null) { rt.Release(); }
        Action cb = alTerminar;
        Destroy(gameObject);
        cb?.Invoke();

        if (volverAlMenu)
        {
            GameStats.Reiniciar();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private IEnumerator ReproducirVideo(string ruta)
    {
        audioVideo = gameObject.AddComponent<AudioSource>();
        audioVideo.playOnAwake = false;
        reproductor = gameObject.AddComponent<VideoPlayer>();
        reproductor.playOnAwake = false;
        reproductor.isLooping = false;
        reproductor.source = VideoSource.Url;
        reproductor.url = Path.GetFullPath(ruta).Replace("\\", "/");
        reproductor.renderMode = VideoRenderMode.RenderTexture;
        reproductor.audioOutputMode = VideoAudioOutputMode.AudioSource;
        reproductor.EnableAudioTrack(0, true);
        reproductor.SetTargetAudioSource(0, audioVideo);
        rt = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32);
        rt.Create();
        reproductor.targetTexture = rt;
        pantallaVideo.texture = rt;

        bool terminado = false;
        bool error = false;
        reproductor.loopPointReached += _ => terminado = true;
        reproductor.errorReceived += (_, __) => error = true;
        reproductor.Prepare();

        float espera = 0f;
        while (!reproductor.isPrepared && !error && espera < 6f) { espera += Time.unscaledDeltaTime; yield return null; }
        if (!reproductor.isPrepared || error) yield break;

        ProceduralAudioManager.AsegurarInstancia().PausarMusicaPorVideo(true);
        texto.text = "";
        pantallaVideo.color = Color.white;
        aviso.text = "[TAB] Saltar cinemática";
        saltarVideo = false;
        reproductor.Play();
        yield return null;
        while (!terminado && !error && !saltarVideo) yield return null;
        reproductor.Stop();
        pantallaVideo.color = new Color(1, 1, 1, 0);
        ProceduralAudioManager.AsegurarInstancia().PausarMusicaPorVideo(false);
    }
}
