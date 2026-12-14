using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Transición cinematográfica Fade In / Fade Out al cruzar puertas, mostrando el nombre del escenario y la hora.
public class ScreenTransitionUI : MonoBehaviour
{
    public static ScreenTransitionUI Instancia { get; private set; }

    private CanvasGroup grupoFade;
    private TMP_Text textoTitulo;
    private TMP_Text textoSubtitulo;
    private bool enTransicion;
    // Reloj narrativo progresivo: empieza a las 22:00 PM (10:00 de la noche) y avanza en cada traslado
    private int minutosReloj = 22 * 60;

    public static ScreenTransitionUI AsegurarInstancia()
    {
        if (Instancia != null)
            return Instancia;

        ScreenTransitionUI existente = FindAnyObjectByType<ScreenTransitionUI>();
        if (existente != null)
        {
            Instancia = existente;
            return Instancia;
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return null;

        GameObject go = new GameObject("Transicion_Cinematica", typeof(RectTransform));
        go.transform.SetParent(canvas.transform, false);
        Instancia = go.AddComponent<ScreenTransitionUI>();
        Instancia.ConstruirUI();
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
        if (grupoFade == null)
            ConstruirUI();
    }

    private void ConstruirUI()
    {
        RectTransform rect = GetComponent<RectTransform>();
        if (rect == null)
            rect = gameObject.AddComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image fondo = gameObject.GetComponent<Image>();
        if (fondo == null)
            fondo = gameObject.AddComponent<Image>();
        fondo.color = new Color(0.02f, 0.025f, 0.04f, 1f);

        grupoFade = gameObject.GetComponent<CanvasGroup>();
        if (grupoFade == null)
            grupoFade = gameObject.AddComponent<CanvasGroup>();
        grupoFade.alpha = 0f;
        grupoFade.blocksRaycasts = false;
        grupoFade.interactable = false;

        GameObject tituloObj = new GameObject("TituloLugar", typeof(RectTransform));
        tituloObj.transform.SetParent(transform, false);
        RectTransform rTit = tituloObj.GetComponent<RectTransform>();
        rTit.anchorMin = new Vector2(0.5f, 0.5f);
        rTit.anchorMax = new Vector2(0.5f, 0.5f);
        rTit.sizeDelta = new Vector2(1100f, 70f);
        rTit.anchoredPosition = new Vector2(0f, 18f);

        textoTitulo = tituloObj.AddComponent<TextMeshProUGUI>();
        textoTitulo.fontSize = 38f;
        textoTitulo.fontStyle = FontStyles.Bold;
        textoTitulo.color = new Color(0.96f, 0.80f, 0.28f, 1f);
        textoTitulo.alignment = TextAlignmentOptions.Center;

        GameObject subObj = new GameObject("SubtituloHora", typeof(RectTransform));
        subObj.transform.SetParent(transform, false);
        RectTransform rSub = subObj.GetComponent<RectTransform>();
        rSub.anchorMin = new Vector2(0.5f, 0.5f);
        rSub.anchorMax = new Vector2(0.5f, 0.5f);
        rSub.sizeDelta = new Vector2(900f, 45f);
        rSub.anchoredPosition = new Vector2(0f, -32f);

        textoSubtitulo = subObj.AddComponent<TextMeshProUGUI>();
        textoSubtitulo.fontSize = 20f;
        textoSubtitulo.color = new Color(0.72f, 0.80f, 0.90f, 0.9f);
        textoSubtitulo.alignment = TextAlignmentOptions.Center;
    }

    public void EjecutarTransicion(string nombreDestino, LocationID lugar, Action alCambiarEscenario)
    {
        if (enTransicion)
        {
            alCambiarEscenario?.Invoke();
            return;
        }

        transform.SetAsLastSibling();
        StartCoroutine(CorrutinaTransicion(nombreDestino, lugar, alCambiarEscenario));
    }

    private IEnumerator CorrutinaTransicion(string nombreDestino, LocationID lugar, Action alCambiarEscenario)
    {
        enTransicion = true;
        grupoFade.blocksRaycasts = true;

        string titulo = nombreDestino.ToUpperInvariant();
        string hora = ObtenerSubtituloLugar(lugar);

        if (textoTitulo != null)
            textoTitulo.text = $"{titulo} — {hora}";
        if (textoSubtitulo != null)
            textoSubtitulo.text = ObtenerDescripcionAmbiente(lugar);

        // Fade Out (0.28 s)
        float t = 0f;
        while (t < 0.28f)
        {
            t += Time.unscaledDeltaTime;
            grupoFade.alpha = Mathf.Clamp01(t / 0.28f);
            yield return null;
        }
        grupoFade.alpha = 1f;

        // Ejecutar el cambio de escenario y actualizar el clima exterior/interior
        alCambiarEscenario?.Invoke();
        if (StreetWeatherSystem.Instancia != null)
            StreetWeatherSystem.Instancia.EstablecerExterior(lugar == LocationID.Calle);

        yield return new WaitForSecondsRealtime(0.42f);

        // Fade In (0.32 s)
        t = 0f;
        while (t < 0.32f)
        {
            t += Time.unscaledDeltaTime;
            grupoFade.alpha = 1f - Mathf.Clamp01(t / 0.32f);
            yield return null;
        }

        grupoFade.alpha = 0f;
        grupoFade.blocksRaycasts = false;
        enTransicion = false;
    }

    private string ObtenerSubtituloLugar(LocationID lugar)
    {
        minutosReloj += (lugar == LocationID.Calle) ? 12 : 20;
        int horas = (minutosReloj / 60) % 24;
        int mins = minutosReloj % 60;
        string sufijo = (horas >= 12) ? "PM" : "AM";
        return $"{horas:00}:{mins:00} {sufijo}";
    }

    private string ObtenerDescripcionAmbiente(LocationID lugar)
    {
        switch (lugar)
        {
            case LocationID.Oficina:
                return "Base de investigación de Artur Jones";
            case LocationID.Almacen:
                return "Sector portuario controlado por la Organización";
            case LocationID.ClubNocturno:
                return "Distrito de neón · Punto de reunión clandestino";
            default:
                return "Avenida Central bajo la lluvia";
        }
    }
}

