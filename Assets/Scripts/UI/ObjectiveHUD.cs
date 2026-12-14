using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Muestra el Objetivo actual arriba a la izquierda y la barra permanente de controles abajo al centro,
// anclada al borde inferior real de la pantalla para que nunca se corte en ninguna resolución de ventana.
public class ObjectiveHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text objetivoText;
    [SerializeField] private TMP_Text ayudaText;
    private GameObject fondoAyudaInferior;

    public void Configurar(TMP_Text objetivo, TMP_Text ayuda)
    {
        objetivoText = objetivo;
        ayudaText = ayuda;
        AsegurarAnclajeInferiorAyuda();
        EstablecerObjetivo("Regresa a tu oficina y busca una respuesta.");
    }

    private void Start()
    {
        AsegurarAnclajeInferiorAyuda();
        if (ayudaText != null && string.IsNullOrEmpty(ayudaText.text))
            ActualizarTextoControlesMapa();
    }

    private void Update()
    {
        bool ocultar = StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || MilaMemoryCutsceneUI.EstaEnRecuerdo;
        if (objetivoText != null && objetivoText.gameObject.activeSelf == ocultar)
            objetivoText.gameObject.SetActive(!ocultar);
        if (ayudaText != null && ayudaText.gameObject.activeSelf == ocultar)
            ayudaText.gameObject.SetActive(!ocultar);
        if (fondoAyudaInferior != null && fondoAyudaInferior.activeSelf == ocultar)
            fondoAyudaInferior.SetActive(!ocultar);
    }

    private void AsegurarAnclajeInferiorAyuda()
    {
        if (ayudaText == null)
            return;

        RectTransform rt = ayudaText.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 12f);
            rt.sizeDelta = new Vector2(1480f, 36f);
        }

        ayudaText.fontSize = 17f;
        ayudaText.alignment = TextAlignmentOptions.Center;
        ayudaText.raycastTarget = false;

        if (fondoAyudaInferior == null && ayudaText.transform.parent != null)
        {
            Transform existente = ayudaText.transform.parent.Find("Fondo_Barra_AyudaHUD");
            if (existente != null)
            {
                fondoAyudaInferior = existente.gameObject;
            }
            else
            {
                fondoAyudaInferior = new GameObject("Fondo_Barra_AyudaHUD", typeof(RectTransform));
                fondoAyudaInferior.transform.SetParent(ayudaText.transform.parent, false);
                RectTransform rf = fondoAyudaInferior.GetComponent<RectTransform>();
                rf.anchorMin = new Vector2(0.5f, 0f);
                rf.anchorMax = new Vector2(0.5f, 0f);
                rf.pivot = new Vector2(0.5f, 0f);
                rf.anchoredPosition = new Vector2(0f, 10f);
                rf.sizeDelta = new Vector2(1490f, 40f);

                Image img = fondoAyudaInferior.AddComponent<Image>();
                img.color = new Color(0.03f, 0.04f, 0.07f, 0.88f);
                img.raycastTarget = false;

                fondoAyudaInferior.transform.SetSiblingIndex(ayudaText.transform.GetSiblingIndex());
            }
        }
    }

    private void ActualizarTextoControlesMapa()
    {
        if (ayudaText != null)
        {
            ayudaText.text = "<b><color=#FFD54F>[WASD]</color></b> Mover  |  <b><color=#81D4FA>[SHIFT]</color></b> Esquivar  |  <b><color=#FF8A65>[F]</color></b> Disparar <b><color=#CFD8DC>([R] Recargar)</color></b>  |  <b><color=#A5D6A7>[Q]</color></b> Botiquín  |  <b><color=#FFD54F>[E]</color></b> Interactuar  |  <b><color=#BA68C8>[J / B]</color></b> Diario y Hilos Rojos";
        }
    }

    public void EstablecerObjetivo(string objetivo)
    {
        AsegurarAnclajeInferiorAyuda();
        if (objetivoText != null)
            objetivoText.text = "<b><color=#4FC3F7>OBJETIVO</color></b>\n" + objetivo;
        ActualizarTextoControlesMapa();
    }
}
