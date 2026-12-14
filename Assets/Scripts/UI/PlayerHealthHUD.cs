using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Barra de Vida visual y contador de salud de Artur en la esquina superior izquierda.
// Se actualiza dinámicamente al recibir daño en peleas 1vs1 o disparos, y al curarse con Botiquines [Q].
public class PlayerHealthHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text textoSalud;
    private Health saludJugador;
    private GameObject contenedorBarraVisual;
    private Image rellenoBarraVida;
    private Image iconoCorazon;

    public void Configurar(TMP_Text nuevoTexto)
    {
        textoSalud = nuevoTexto;
        AsegurarBarraGrafica();
        ConectarConJugador();
    }

    private void Start()
    {
        AsegurarBarraGrafica();
        ConectarConJugador();
    }

    private void Update()
    {
        bool ocultar = StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || MilaMemoryCutsceneUI.EstaEnRecuerdo;
        if (contenedorBarraVisual != null && contenedorBarraVisual.activeSelf == ocultar)
            contenedorBarraVisual.SetActive(!ocultar);
        if (textoSalud != null && textoSalud.gameObject.activeSelf == ocultar)
            textoSalud.gameObject.SetActive(!ocultar);
    }

    private void AsegurarBarraGrafica()
    {
        if (contenedorBarraVisual != null || textoSalud == null)
            return;

        Transform padreHud = textoSalud.transform.parent;
        if (padreHud == null)
            return;

        contenedorBarraVisual = new GameObject("Barra_Grafica_Vida_Artur", typeof(RectTransform));
        contenedorBarraVisual.transform.SetParent(padreHud, false);
        RectTransform rt = contenedorBarraVisual.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(0f, -2f);
        rt.sizeDelta = new Vector2(360f, 32f);

        // Marco oscuro
        Image fondo = contenedorBarraVisual.AddComponent<Image>();
        fondo.color = new Color(0.05f, 0.06f, 0.09f, 0.94f);
        fondo.raycastTarget = false;

        // Icono pixel-art de corazón carmesí
        GameObject objCor = new GameObject("Icono_Corazon", typeof(RectTransform));
        objCor.transform.SetParent(contenedorBarraVisual.transform, false);
        RectTransform rCor = objCor.GetComponent<RectTransform>();
        rCor.anchorMin = new Vector2(0f, 0.5f);
        rCor.anchorMax = new Vector2(0f, 0.5f);
        rCor.pivot = new Vector2(0f, 0.5f);
        rCor.anchoredPosition = new Vector2(8f, 0f);
        rCor.sizeDelta = new Vector2(22f, 22f);
        iconoCorazon = objCor.AddComponent<Image>();
        iconoCorazon.sprite = GenerarSpriteCorazon();
        iconoCorazon.raycastTarget = false;

        // Fondo interior de la barra
        GameObject carrilObj = new GameObject("Carril_Vida", typeof(RectTransform));
        carrilObj.transform.SetParent(contenedorBarraVisual.transform, false);
        RectTransform rCarril = carrilObj.GetComponent<RectTransform>();
        rCarril.anchorMin = new Vector2(0f, 0.5f);
        rCarril.anchorMax = new Vector2(0f, 0.5f);
        rCarril.pivot = new Vector2(0f, 0.5f);
        rCarril.anchoredPosition = new Vector2(36f, 0f);
        rCarril.sizeDelta = new Vector2(210f, 16f);
        Image imgCarril = carrilObj.AddComponent<Image>();
        imgCarril.color = new Color(0.18f, 0.06f, 0.07f, 1f);
        imgCarril.raycastTarget = false;

        // Relleno rojo vivo proporcional
        GameObject relObj = new GameObject("Relleno_Vida", typeof(RectTransform));
        relObj.transform.SetParent(carrilObj.transform, false);
        RectTransform rRel = relObj.GetComponent<RectTransform>();
        rRel.anchorMin = Vector2.zero;
        rRel.anchorMax = Vector2.one;
        rRel.offsetMin = Vector2.zero;
        rRel.offsetMax = Vector2.zero;
        rellenoBarraVida = relObj.AddComponent<Image>();

        Texture2D texBlanca = new Texture2D(4, 4);
        for (int i = 0; i < 16; i++)
            texBlanca.SetPixel(i % 4, i / 4, Color.white);
        texBlanca.Apply();
        rellenoBarraVida.sprite = Sprite.Create(texBlanca, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        rellenoBarraVida.type = Image.Type.Filled;
        rellenoBarraVida.fillMethod = Image.FillMethod.Horizontal;
        rellenoBarraVida.fillOrigin = (int)Image.OriginHorizontal.Left;
        rellenoBarraVida.color = new Color(0.88f, 0.16f, 0.18f, 1f);
        rellenoBarraVida.raycastTarget = false;

        // Colocar el texto numérico justo a la derecha de la barra
        RectTransform rtTexto = textoSalud.GetComponent<RectTransform>();
        if (rtTexto != null)
        {
            rtTexto.anchorMin = new Vector2(0f, 1f);
            rtTexto.anchorMax = new Vector2(0f, 1f);
            rtTexto.pivot = new Vector2(0f, 1f);
            rtTexto.anchoredPosition = new Vector2(256f, -4f);
            rtTexto.sizeDelta = new Vector2(240f, 28f);
        }
        textoSalud.fontSize = 18f;
    }

    private static Sprite GenerarSpriteCorazon()
    {
        string[] mapa = {
            "..XXX..XXX..",
            ".XXXXXXXXXX.",
            "XXXXXXXXXXXX",
            "XXXXXXXXXXXX",
            "XXXXXXXXXXXX",
            ".XXXXXXXXXX.",
            "..XXXXXXXX..",
            "...XXXXXX...",
            "....XXXX....",
            ".....XX....."
        };
        int w = 12;
        int h = 10;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color rojo = new Color(0.95f, 0.18f, 0.22f, 1f);
        Color brillo = new Color(1f, 0.65f, 0.68f, 1f);

        for (int y = 0; y < h; y++)
        {
            string fila = mapa[h - 1 - y];
            for (int x = 0; x < w; x++)
            {
                if (fila[x] == 'X')
                    tex.SetPixel(x, y, (x >= 2 && x <= 3 && y >= 6 && y <= 7) ? brillo : rojo);
                else
                    tex.SetPixel(x, y, Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 12f);
    }

    private void ConectarConJugador()
    {
        if (saludJugador != null)
            return;

        PlayerMovement jugador = FindAnyObjectByType<PlayerMovement>();
        if (jugador != null)
        {
            saludJugador = jugador.GetComponent<Health>();
            if (saludJugador != null)
            {
                if (saludJugador.VidaMaxima < 5)
                    saludJugador.Configurar(5);

                saludJugador.OnVidaCambiada -= ActualizarTexto;
                saludJugador.OnVidaCambiada += ActualizarTexto;
                ActualizarTexto(saludJugador.VidaActual, saludJugador.VidaMaxima);
            }
        }
    }

    private void OnDestroy()
    {
        if (saludJugador != null)
            saludJugador.OnVidaCambiada -= ActualizarTexto;
    }

    private void ActualizarTexto(int actual, int maximo)
    {
        float ratio = maximo > 0 ? Mathf.Clamp01((float)actual / maximo) : 0f;
        if (rellenoBarraVida != null)
        {
            rellenoBarraVida.fillAmount = ratio;
            rellenoBarraVida.color = actual <= 1
                ? new Color(1f, 0.28f, 0.12f, 1f)
                : new Color(0.88f, 0.16f, 0.18f, 1f);
        }

        if (textoSalud != null)
        {
            string badgeKevlar = maximo > 5 ? " <size=13><color=#4FC3F7>[KEVLAR]</color></size>" : "";
            string avisoHerido = actual <= 2 ? " <size=14><color=#FFD54F>[Q Curar]</color></size>" : "";
            textoSalud.text = $"<b>VIDA {actual}/{maximo}</b>{badgeKevlar}{avisoHerido}";
        }
    }
}
