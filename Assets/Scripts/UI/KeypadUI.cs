using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Interfaz interactiva de Teclado Numérico de 4 Dígitos para puertas blindadas y cajas fuertes del Acto II y III.
// El jugador debe deducir el código leyendo las pistas reales del escenario o consultando su Diario [J] (sin ayudas directas).
// Funciona tanto haciendo clic en los botones en pantalla como tecleando números (0-9, Backspace, Enter, Esc).
public class KeypadUI : MonoBehaviour
{
    public static KeypadUI Instancia { get; private set; }
    public static bool EstaAbierto { get; private set; }

    private GameObject panelRaiz;
    private RectTransform marcoCaja;
    private TMP_Text textoTitulo;
    private TMP_Text textoSubtituloPista;
    private TMP_Text textoPantallaLED;
    private Image fondoPantallaLED;
    private Image luzEstado;

    private string codigoCorrecto = "0419";
    private string entradaActual = "";
    private Action accionAlDesbloquear;
    private bool bloqueadoPorAnimacion = false;

    public static KeypadUI AsegurarInstancia()
    {
        if (Instancia != null)
            return Instancia;

        KeypadUI existente = FindAnyObjectByType<KeypadUI>();
        if (existente != null)
        {
            Instancia = existente;
            return Instancia;
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return null;

        GameObject go = new GameObject("UI_TecladoNumerico_4Digitos", typeof(RectTransform));
        go.transform.SetParent(canvas.transform, false);
        Instancia = go.AddComponent<KeypadUI>();
        Instancia.ConstruirInterfaz();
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
        if (panelRaiz == null)
            ConstruirInterfaz();
    }

    private void ConstruirInterfaz()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        panelRaiz = gameObject;
        RectTransform rtRaiz = GetComponent<RectTransform>();
        if (rtRaiz == null)
            rtRaiz = gameObject.AddComponent<RectTransform>();
        rtRaiz.anchorMin = Vector2.zero;
        rtRaiz.anchorMax = Vector2.one;
        rtRaiz.offsetMin = Vector2.zero;
        rtRaiz.offsetMax = Vector2.zero;

        Image veloOscuro = gameObject.GetComponent<Image>();
        if (veloOscuro == null)
            veloOscuro = gameObject.AddComponent<Image>();
        veloOscuro.color = new Color(0.01f, 0.015f, 0.025f, 0.86f);

        // Carcasa metálica central del teclado de seguridad
        GameObject cajaObj = new GameObject("Carcasa_Teclado", typeof(RectTransform));
        cajaObj.transform.SetParent(transform, false);
        marcoCaja = cajaObj.GetComponent<RectTransform>();
        marcoCaja.anchorMin = new Vector2(0.5f, 0.5f);
        marcoCaja.anchorMax = new Vector2(0.5f, 0.5f);
        marcoCaja.sizeDelta = new Vector2(480f, 620f);

        Image imgCaja = cajaObj.AddComponent<Image>();
        imgCaja.color = new Color(0.07f, 0.09f, 0.13f, 0.99f);

        // Borde superior metálico/ámbar
        GameObject barraSup = new GameObject("Borde_Superior", typeof(RectTransform));
        barraSup.transform.SetParent(marcoCaja, false);
        RectTransform rBorde = barraSup.GetComponent<RectTransform>();
        rBorde.anchorMin = new Vector2(0f, 1f);
        rBorde.anchorMax = new Vector2(1f, 1f);
        rBorde.pivot = new Vector2(0.5f, 1f);
        rBorde.sizeDelta = new Vector2(0f, 6f);
        barraSup.AddComponent<Image>().color = new Color(0.92f, 0.72f, 0.22f, 1f);

        // LED circular de estado (rojo cerrado / verde abierto)
        GameObject ledObj = new GameObject("LED_Estado", typeof(RectTransform));
        ledObj.transform.SetParent(marcoCaja, false);
        RectTransform rLed = ledObj.GetComponent<RectTransform>();
        rLed.anchoredPosition = new Vector2(195f, 268f);
        rLed.sizeDelta = new Vector2(18f, 18f);
        luzEstado = ledObj.AddComponent<Image>();
        luzEstado.color = new Color(0.95f, 0.20f, 0.20f, 1f);

        textoTitulo = CrearTexto(marcoCaja, "Titulo_Keypad", "PANEL DE SEGURIDAD", new Vector2(-10f, 268f), new Vector2(390f, 34f), 20f, new Color(0.96f, 0.82f, 0.32f), FontStyles.Bold);
        textoSubtituloPista = CrearTexto(marcoCaja, "Subtitulo_Pista", "Introduce la clave de 4 dígitos (Revisa tus pistas con [J])", new Vector2(0f, 226f), new Vector2(420f, 44f), 14.5f, new Color(0.75f, 0.82f, 0.90f), FontStyles.Italic);

        // Visor digital LED
        GameObject visorObj = new GameObject("Visor_Digital_LED", typeof(RectTransform));
        visorObj.transform.SetParent(marcoCaja, false);
        RectTransform rVisor = visorObj.GetComponent<RectTransform>();
        rVisor.anchoredPosition = new Vector2(0f, 152f);
        rVisor.sizeDelta = new Vector2(380f, 76f);
        fondoPantallaLED = visorObj.AddComponent<Image>();
        fondoPantallaLED.color = new Color(0.02f, 0.04f, 0.05f, 1f);

        textoPantallaLED = CrearTexto(visorObj.transform, "Texto_LED", "_  _  _  _", Vector2.zero, new Vector2(360f, 68f), 38f, new Color(0.40f, 0.95f, 0.72f), FontStyles.Bold);

        // Matriz de botones 3x4: [1][2][3] / [4][5][6] / [7][8][9] / [DEL][0][OK]
        string[] etiquetas = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "BORRAR", "0", "OK" };
        float inicioX = -118f;
        float inicioY = 58f;
        float pasoX = 118f;
        float pasoY = -84f;

        for (int i = 0; i < 12; i++)
        {
            int col = i % 3;
            int fila = i / 3;
            string etq = etiquetas[i];
            Vector2 pos = new Vector2(inicioX + col * pasoX, inicioY + fila * pasoY);

            Color colorBtn = new Color(0.13f, 0.16f, 0.22f, 1f);
            float tamFuente = 26f;
            if (etq == "BORRAR")
            {
                colorBtn = new Color(0.42f, 0.14f, 0.16f, 1f);
                tamFuente = 16f;
            }
            else if (etq == "OK")
            {
                colorBtn = new Color(0.14f, 0.42f, 0.26f, 1f);
                tamFuente = 21f;
            }

            string captura = etq;
            CrearBotonTecla(marcoCaja, "Btn_" + etq, etq, pos, new Vector2(104f, 68f), colorBtn, tamFuente, () => ProcesarPulsacion(captura));
        }

        // Botón inferior para cerrar y volver a investigar las pistas
        CrearBotonTecla(
            marcoCaja,
            "Btn_Cerrar_Keypad",
            "SALIR PARA REVISAR PISTAS  [ESC]",
            new Vector2(0f, -268f),
            new Vector2(344f, 40f),
            new Color(0.18f, 0.20f, 0.26f, 1f),
            15f,
            Cerrar
        );

        EstaAbierto = false;
        panelRaiz.SetActive(false);
    }

    private TMP_Text CrearTexto(Transform padre, string nombre, string contenido, Vector2 pos, Vector2 tam, float fontSize, Color color, FontStyles estilo)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = tam;
        TMP_Text t = go.AddComponent<TextMeshProUGUI>();
        t.text = contenido;
        t.fontSize = fontSize;
        t.color = color;
        t.fontStyle = estilo;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.raycastTarget = false;
        return t;
    }

    private void CrearBotonTecla(Transform padre, string nombre, string etiqueta, Vector2 pos, Vector2 tam, Color colorFondo, float tamFuente, UnityEngine.Events.UnityAction accion)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = tam;

        Image img = go.AddComponent<Image>();
        img.color = colorFondo;

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(accion);

        CrearTexto(go.transform, "Txt", etiqueta, Vector2.zero, tam - new Vector2(8f, 6f), tamFuente, Color.white, FontStyles.Bold);
    }

    public void Abrir(string tituloPanel, string pistaContextualSinSpoiler, string claveEsperada, Action alAcertar)
    {
        codigoCorrecto = claveEsperada;
        accionAlDesbloquear = alAcertar;
        entradaActual = "";
        bloqueadoPorAnimacion = false;

        if (textoTitulo != null)
            textoTitulo.text = tituloPanel.ToUpperInvariant();
        if (textoSubtituloPista != null)
            textoSubtituloPista.text = pistaContextualSinSpoiler;
        if (luzEstado != null)
            luzEstado.color = new Color(0.95f, 0.20f, 0.20f, 1f);
        if (fondoPantallaLED != null)
            fondoPantallaLED.color = new Color(0.02f, 0.04f, 0.05f, 1f);

        RefrescarPantallaLED();

        transform.SetAsLastSibling();
        panelRaiz.SetActive(true);
        EstaAbierto = true;
    }

    public void Cerrar()
    {
        if (bloqueadoPorAnimacion)
            return;

        EstaAbierto = false;
        if (panelRaiz != null)
            panelRaiz.SetActive(false);
    }

    private void Update()
    {
        if (!EstaAbierto || bloqueadoPorAnimacion)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cerrar();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Delete))
        {
            ProcesarPulsacion("BORRAR");
            return;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            ProcesarPulsacion("OK");
            return;
        }

        // Soporte directo para teclas numéricas superiores (Alpha0..Alpha9) y teclado numérico (Keypad0..Keypad9)
        for (int d = 0; d <= 9; d++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + d) || Input.GetKeyDown(KeyCode.Keypad0 + d))
            {
                ProcesarPulsacion(d.ToString());
                return;
            }
        }
    }

    private void ProcesarPulsacion(string comando)
    {
        if (bloqueadoPorAnimacion)
            return;

        ProceduralAudioManager audio = ProceduralAudioManager.AsegurarInstancia();

        if (comando == "BORRAR")
        {
            if (entradaActual.Length > 0)
            {
                entradaActual = entradaActual.Substring(0, entradaActual.Length - 1);
                audio.ReproducirBeepKeypad(0);
                RefrescarPantallaLED();
            }
            return;
        }

        if (comando == "OK")
        {
            VerificarCodigo();
            return;
        }

        if (entradaActual.Length < 4 && comando.Length == 1 && char.IsDigit(comando[0]))
        {
            int dig = comando[0] - '0';
            entradaActual += comando;
            audio.ReproducirBeepKeypad(dig);
            RefrescarPantallaLED();

            // Al completar los 4 dígitos, validar automáticamente tras una micro-pausa visual
            if (entradaActual.Length == 4)
            {
                StartCoroutine(CorrutinaAutoValidar());
            }
        }
    }

    private IEnumerator CorrutinaAutoValidar()
    {
        bloqueadoPorAnimacion = true;
        yield return new WaitForSecondsRealtime(0.18f);
        bloqueadoPorAnimacion = false;
        VerificarCodigo();
    }

    private void RefrescarPantallaLED()
    {
        if (textoPantallaLED == null)
            return;

        string visual = "";
        for (int i = 0; i < 4; i++)
        {
            visual += (i < entradaActual.Length) ? entradaActual[i].ToString() : "_";
            if (i < 3)
                visual += "  ";
        }
        textoPantallaLED.color = new Color(0.40f, 0.95f, 0.72f);
        textoPantallaLED.text = visual;
    }

    private void VerificarCodigo()
    {
        if (entradaActual == codigoCorrecto)
        {
            StartCoroutine(CorrutinaExito());
        }
        else
        {
            StartCoroutine(CorrutinaError());
        }
    }

    private IEnumerator CorrutinaExito()
    {
        bloqueadoPorAnimacion = true;
        ProceduralAudioManager.AsegurarInstancia().ReproducirCodigoCorrecto();

        if (luzEstado != null)
            luzEstado.color = new Color(0.20f, 0.98f, 0.45f, 1f);
        if (fondoPantallaLED != null)
            fondoPantallaLED.color = new Color(0.04f, 0.18f, 0.09f, 1f);
        if (textoPantallaLED != null)
        {
            textoPantallaLED.fontSize = 24f;
            textoPantallaLED.color = new Color(0.45f, 1f, 0.62f);
            textoPantallaLED.text = "ACCESO CONCEDIDO";
        }

        yield return new WaitForSecondsRealtime(0.85f);

        if (textoPantallaLED != null)
            textoPantallaLED.fontSize = 38f;

        bloqueadoPorAnimacion = false;
        EstaAbierto = false;
        panelRaiz.SetActive(false);

        accionAlDesbloquear?.Invoke();
    }

    private IEnumerator CorrutinaError()
    {
        bloqueadoPorAnimacion = true;
        ProceduralAudioManager.AsegurarInstancia().ReproducirCodigoIncorrecto();

        if (fondoPantallaLED != null)
            fondoPantallaLED.color = new Color(0.22f, 0.04f, 0.05f, 1f);
        if (textoPantallaLED != null)
        {
            textoPantallaLED.fontSize = 24f;
            textoPantallaLED.color = new Color(1f, 0.32f, 0.32f);
            textoPantallaLED.text = "CÓDIGO INCORRECTO";
        }

        // Vibración horizontal de la carcasa al fallar la clave
        Vector2 basePos = Vector2.zero;
        float t = 0f;
        while (t < 0.36f)
        {
            t += Time.unscaledDeltaTime;
            if (marcoCaja != null)
                marcoCaja.anchoredPosition = basePos + new Vector2(Mathf.Sin(t * 55f) * 10f, 0f);
            yield return null;
        }
        if (marcoCaja != null)
            marcoCaja.anchoredPosition = basePos;

        yield return new WaitForSecondsRealtime(0.35f);

        if (textoPantallaLED != null)
            textoPantallaLED.fontSize = 38f;
        if (fondoPantallaLED != null)
            fondoPantallaLED.color = new Color(0.02f, 0.04f, 0.05f, 1f);

        entradaActual = "";
        RefrescarPantallaLED();
        bloqueadoPorAnimacion = false;
    }
}
