using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Tablero de Detective visual con DOS PÁGINAS / PESTAÑAS intercambiables ([1] y [2], flechas Izq/Der, A/D o clic):
// - PÁGINA 1: ACTO I — CASO MILA JONES (Distrito Central)
// - PÁGINA 2: ACTO II — EL CONSEJO DE SANGRE (Metro, Clínica Forense, Casino, Comisaría y Patriarca)
// Se auto-reconstruye dinámicamente en caliente aunque Main.unity tuviera una versión vieja guardada en la escena.
public class DetectiveBoardUI : MonoBehaviour
{
    private class NodoTarjeta
    {
        public string id;
        public string subtituloReal;
        public RectTransform rect;
        public Image fondo;
        public TMP_Text textoEstado;
        public Vector2 posicionChincheta;
    }

    private class ConexionHilo
    {
        public string nodoOrigen;
        public string nodoDestino;
        public Image lineaImg;
        public bool desbloqueada;
    }

    private readonly Dictionary<string, NodoTarjeta> nodos = new Dictionary<string, NodoTarjeta>();
    private readonly List<ConexionHilo> hilos = new List<ConexionHilo>();

    private bool construido = false;
    private GameObject paginaActo1;
    private GameObject paginaActo2;
    private Image imgBtnTab1;
    private Image imgBtnTab2;
    private TMP_Text tituloTablero;
    private int paginaActual = 1;

    public static DetectiveBoardUI CrearEnPanel(Transform panelPadre)
    {
        GameObject boardObj = new GameObject("Vista_TableroDetective", typeof(RectTransform));
        boardObj.transform.SetParent(panelPadre, false);

        DetectiveBoardUI board = boardObj.AddComponent<DetectiveBoardUI>();
        board.AsegurarConstruido();
        return board;
    }

    private void Awake()
    {
        AsegurarConstruido();
    }

    private void OnEnable()
    {
        AsegurarConstruido();
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    public void AsegurarConstruido()
    {
        if (construido && paginaActo1 != null && paginaActo2 != null && imgBtnTab1 != null && imgBtnTab2 != null)
            return;

        ConstruirTablero();
    }

    private void Update()
    {
        if (!gameObject.activeInHierarchy)
            return;

        AsegurarConstruido();

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            if (paginaActual != 1)
            {
                CambiarPagina(1);
                ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            if (paginaActual != 2)
            {
                CambiarPagina(2);
                ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D) ||
                 Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            CambiarPagina(paginaActual == 1 ? 2 : 1);
            ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
        }
    }

    private void ConstruirTablero()
    {
        // Limpiar cualquier hijo antiguo serializado en Main.unity para que siempre existan las 2 páginas del tablero
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform hijo = transform.GetChild(i);
            hijo.SetParent(null);
            if (Application.isPlaying)
                Destroy(hijo.gameObject);
            else
                DestroyImmediate(hijo.gameObject);
        }

        nodos.Clear();
        hilos.Clear();

        RectTransform rect = GetComponent<RectTransform>();
        if (rect == null)
            rect = gameObject.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(24f, 22f);
        rect.offsetMax = new Vector2(-24f, -22f);

        Image corcho = gameObject.GetComponent<Image>();
        if (corcho == null)
            corcho = gameObject.AddComponent<Image>();
        corcho.color = new Color(0.22f, 0.15f, 0.10f, 0.98f);

        // Título superior dinámico
        GameObject titObj = new GameObject("Titulo_Tablero", typeof(RectTransform));
        titObj.transform.SetParent(transform, false);
        RectTransform rTit = titObj.GetComponent<RectTransform>();
        rTit.anchorMin = new Vector2(0f, 1f);
        rTit.anchorMax = new Vector2(1f, 1f);
        rTit.pivot = new Vector2(0.5f, 1f);
        rTit.anchoredPosition = new Vector2(-95f, -10f);
        rTit.sizeDelta = new Vector2(-220f, 34f);

        tituloTablero = titObj.AddComponent<TextMeshProUGUI>();
        tituloTablero.fontSize = 20f;
        tituloTablero.fontStyle = FontStyles.Bold;
        tituloTablero.color = new Color(1f, 0.82f, 0.32f, 1f);
        tituloTablero.alignment = TextAlignmentOptions.MidlineLeft;

        // Botón superior derecho para volver al Diario [J]
        CrearBotonVolverDiario();

        // Barra de Pestañas (Acto I vs Acto II) — funciona con clic y con teclas [1] / [2] / Flechas
        imgBtnTab1 = CrearBotonPestana("Btn_Tab_Acto1", "[1] ACTO I: CASO MILA JONES", new Vector2(-235f, -50f), () =>
        {
            CambiarPagina(1);
            ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
        });
        imgBtnTab2 = CrearBotonPestana("Btn_Tab_Acto2", "[2] ACTO II: EL CONSEJO DE SANGRE", new Vector2(235f, -50f), () =>
        {
            CambiarPagina(2);
            ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
        });

        // =====================================================================
        // PÁGINA 1: ACTO I — DISTRITO CENTRAL
        // =====================================================================
        paginaActo1 = CrearContenedorPagina("Pagina_Acto1", out RectTransform hilos1, out RectTransform tarjetas1);

        CrearNodo(tarjetas1, "MILA", "MILA JONES", "Hija de Artur · Víctima", new Vector2(0f, 185f), true);
        CrearNodo(tarjetas1, "OFICINA", "OFICINA DE ARTUR", "Informe confidencial", new Vector2(-380f, 125f), true);
        CrearNodo(tarjetas1, "ALMACEN", "ALMACÉN INDUSTRIAL", "Muelle y Jefe Marcus", new Vector2(-380f, -165f), false);
        CrearNodo(tarjetas1, "CUERVO", "EL CUERVO", "Informante portuario", new Vector2(0f, -205f), false);
        CrearNodo(tarjetas1, "CLUB", "CLUB VORTEX", "Pases VIP y sobornos", new Vector2(380f, -165f), false);
        CrearNodo(tarjetas1, "VALERIA", "VALERIA", "Antiguo contacto · Grabación", new Vector2(380f, 125f), false);
        CrearNodo(tarjetas1, "ORGANIZACION", "LA ORGANIZACIÓN", "Buscaban los archivos de Artur", new Vector2(0f, -10f), false);

        CrearHilo(hilos1, "MILA", "OFICINA");
        CrearHilo(hilos1, "OFICINA", "ALMACEN");
        CrearHilo(hilos1, "ALMACEN", "CUERVO");
        CrearHilo(hilos1, "CUERVO", "CLUB");
        CrearHilo(hilos1, "CLUB", "VALERIA");
        CrearHilo(hilos1, "VALERIA", "ORGANIZACION");
        CrearHilo(hilos1, "ORGANIZACION", "MILA");
        CrearHilo(hilos1, "ORGANIZACION", "OFICINA");

        DesbloquearNodo("MILA");
        DesbloquearNodo("OFICINA");
        DesbloquearHilo("MILA", "OFICINA");

        // =====================================================================
        // PÁGINA 2: ACTO II — EL CONSEJO DE SANGRE (DISTRITO ROJO)
        // =====================================================================
        paginaActo2 = CrearContenedorPagina("Pagina_Acto2", out RectTransform hilos2, out RectTransform tarjetas2);

        CrearNodo(tarjetas2, "A2_PATRIARCA", "¿EL PATRIARCA?", "Líder Supremo · Nombre tachado", new Vector2(0f, 185f), false);
        CrearNodo(tarjetas2, "A2_METRO", "METRO LÍNEA 04", "Hub subterráneo al Distrito Rojo", new Vector2(-380f, 125f), false);
        CrearNodo(tarjetas2, "A2_KAEL", "DR. VIKTOR KAEL", "Sector 19 · Clínica Forense", new Vector2(-380f, -165f), false);
        CrearNodo(tarjetas2, "A2_SALAZAR", "SALAZAR 'LA VÍBORA'", "Capitán · Casino Sangre Real", new Vector2(0f, -205f), false);
        CrearNodo(tarjetas2, "A2_VEGA", "INSP. ELENA VEGA", "Expedientes policiales borrados", new Vector2(380f, -165f), false);
        CrearNodo(tarjetas2, "A2_KROV", "COMISARIO KROV", "Capitán corrupto · El Matadero", new Vector2(380f, 125f), false);
        CrearNodo(tarjetas2, "A2_CONSEJO", "CONSEJO DE SANGRE", "Cúpula que ordenó limpiar cabos", new Vector2(0f, -10f), false);

        CrearHilo(hilos2, "A2_METRO", "A2_CONSEJO");
        CrearHilo(hilos2, "A2_METRO", "A2_KAEL");
        CrearHilo(hilos2, "A2_CONSEJO", "A2_SALAZAR");
        CrearHilo(hilos2, "A2_CONSEJO", "A2_KROV");
        CrearHilo(hilos2, "A2_KAEL", "A2_SALAZAR");
        CrearHilo(hilos2, "A2_VEGA", "A2_KROV");
        CrearHilo(hilos2, "A2_SALAZAR", "A2_PATRIARCA");
        CrearHilo(hilos2, "A2_KROV", "A2_PATRIARCA");
        CrearHilo(hilos2, "A2_CONSEJO", "A2_PATRIARCA");

        construido = true;
        CambiarPagina(paginaActual);
    }

    private void CrearBotonVolverDiario()
    {
        GameObject btnObj = new GameObject("Btn_VolverDiario", typeof(RectTransform));
        btnObj.transform.SetParent(transform, false);
        RectTransform r = btnObj.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(1f, 1f);
        r.anchorMax = new Vector2(1f, 1f);
        r.pivot = new Vector2(1f, 1f);
        r.anchoredPosition = new Vector2(-12f, -10f);
        r.sizeDelta = new Vector2(200f, 32f);

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.14f, 0.18f, 0.25f, 0.96f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(() =>
        {
            EvidenceJournal ej = FindAnyObjectByType<EvidenceJournal>();
            if (ej != null)
            {
                ej.EstablecerModoTablero(false);
                ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            }
        });

        GameObject txtObj = new GameObject("Txt", typeof(RectTransform));
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform rt = txtObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        TMP_Text t = txtObj.AddComponent<TextMeshProUGUI>();
        t.text = "[TAB / J] VER PISTAS";
        t.fontSize = 13.5f;
        t.fontStyle = FontStyles.Bold;
        t.color = Color.white;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
    }

    private GameObject CrearContenedorPagina(string nombre, out RectTransform contHilos, out RectTransform contTarjetas)
    {
        GameObject pag = new GameObject(nombre, typeof(RectTransform));
        pag.transform.SetParent(transform, false);
        RectTransform rPag = pag.GetComponent<RectTransform>();
        rPag.anchorMin = Vector2.zero;
        rPag.anchorMax = Vector2.one;
        rPag.offsetMin = new Vector2(0f, 0f);
        rPag.offsetMax = new Vector2(0f, -92f);

        GameObject hilosObj = new GameObject("Contenedor_HilosRojos", typeof(RectTransform));
        hilosObj.transform.SetParent(pag.transform, false);
        contHilos = hilosObj.GetComponent<RectTransform>();
        contHilos.anchorMin = new Vector2(0.5f, 0.5f);
        contHilos.anchorMax = new Vector2(0.5f, 0.5f);
        contHilos.sizeDelta = Vector2.zero;

        GameObject tarjetasObj = new GameObject("Contenedor_Tarjetas", typeof(RectTransform));
        tarjetasObj.transform.SetParent(pag.transform, false);
        contTarjetas = tarjetasObj.GetComponent<RectTransform>();
        contTarjetas.anchorMin = new Vector2(0.5f, 0.5f);
        contTarjetas.anchorMax = new Vector2(0.5f, 0.5f);
        contTarjetas.sizeDelta = Vector2.zero;

        return pag;
    }

    private Image CrearBotonPestana(string nombre, string etiqueta, Vector2 posDesdeArriba, UnityEngine.Events.UnityAction accion)
    {
        GameObject btnObj = new GameObject(nombre, typeof(RectTransform));
        btnObj.transform.SetParent(transform, false);
        RectTransform r = btnObj.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 1f);
        r.anchorMax = new Vector2(0.5f, 1f);
        r.pivot = new Vector2(0.5f, 1f);
        r.anchoredPosition = posDesdeArriba;
        r.sizeDelta = new Vector2(445f, 34f);

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.14f, 0.10f, 0.08f, 0.95f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(accion);

        GameObject txtObj = new GameObject("Txt", typeof(RectTransform));
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform rt = txtObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        TMP_Text t = txtObj.AddComponent<TextMeshProUGUI>();
        t.text = etiqueta;
        t.fontSize = 15f;
        t.fontStyle = FontStyles.Bold;
        t.color = Color.white;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;

        return img;
    }

    public void CambiarPagina(int numPagina)
    {
        AsegurarConstruido();
        paginaActual = (numPagina == 2) ? 2 : 1;

        if (paginaActo1 != null)
            paginaActo1.SetActive(paginaActual == 1);
        if (paginaActo2 != null)
            paginaActo2.SetActive(paginaActual == 2);

        if (imgBtnTab1 != null)
            imgBtnTab1.color = (paginaActual == 1) ? new Color(0.76f, 0.14f, 0.16f, 1f) : new Color(0.13f, 0.10f, 0.08f, 0.94f);
        if (imgBtnTab2 != null)
            imgBtnTab2.color = (paginaActual == 2) ? new Color(0.76f, 0.14f, 0.16f, 1f) : new Color(0.13f, 0.10f, 0.08f, 0.94f);

        if (tituloTablero != null)
        {
            tituloTablero.text = (paginaActual == 1)
                ? "  TABLERO DE HILOS ROJOS — ACTO I  <size=14.5><color=#CFD8DC>(Pulsa [2] o clic abajo para Acto II)</color></size>"
                : "  TABLERO DE HILOS ROJOS — ACTO II: EL CONSEJO DE SANGRE  <size=14.5><color=#CFD8DC>(Pulsa [1] para Acto I)</color></size>";
        }
    }

    private void CrearNodo(RectTransform contenedor, string id, string titulo, string subtitulo, Vector2 pos, bool activoInicial)
    {
        GameObject card = new GameObject("Nodo_" + id, typeof(RectTransform));
        card.transform.SetParent(contenedor, false);

        RectTransform r = card.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(228f, 108f);

        Image img = card.AddComponent<Image>();
        img.color = activoInicial ? new Color(0.93f, 0.89f, 0.78f, 1f) : new Color(0.32f, 0.28f, 0.25f, 0.90f);

        GameObject pin = new GameObject("Chincheta", typeof(RectTransform));
        pin.transform.SetParent(card.transform, false);
        RectTransform rPin = pin.GetComponent<RectTransform>();
        rPin.anchoredPosition = new Vector2(0f, 42f);
        rPin.sizeDelta = new Vector2(16f, 16f);
        Image imgPin = pin.AddComponent<Image>();
        imgPin.color = new Color(0.88f, 0.14f, 0.14f, 1f);

        GameObject tit = new GameObject("Titulo", typeof(RectTransform));
        tit.transform.SetParent(card.transform, false);
        RectTransform rTit = tit.GetComponent<RectTransform>();
        rTit.anchoredPosition = new Vector2(0f, 12f);
        rTit.sizeDelta = new Vector2(208f, 30f);
        TMP_Text txtTit = tit.AddComponent<TextMeshProUGUI>();
        txtTit.text = titulo;
        txtTit.fontSize = 15f;
        txtTit.fontStyle = FontStyles.Bold;
        txtTit.color = new Color(0.10f, 0.10f, 0.12f, 1f);
        txtTit.alignment = TextAlignmentOptions.Center;

        GameObject sub = new GameObject("Detalle", typeof(RectTransform));
        sub.transform.SetParent(card.transform, false);
        RectTransform rSub = sub.GetComponent<RectTransform>();
        rSub.anchoredPosition = new Vector2(0f, -19f);
        rSub.sizeDelta = new Vector2(206f, 44f);
        TMP_Text txtSub = sub.AddComponent<TextMeshProUGUI>();
        txtSub.text = activoInicial ? subtitulo : "[Pista pendiente]";
        txtSub.fontSize = 12.5f;
        txtSub.color = activoInicial ? new Color(0.22f, 0.18f, 0.15f, 1f) : new Color(0.78f, 0.74f, 0.70f, 0.85f);
        txtSub.alignment = TextAlignmentOptions.Center;
        txtSub.textWrappingMode = TextWrappingModes.Normal;

        nodos[id] = new NodoTarjeta
        {
            id = id,
            subtituloReal = subtitulo,
            rect = r,
            fondo = img,
            textoEstado = txtSub,
            posicionChincheta = pos + new Vector2(0f, 42f)
        };
    }

    private void CrearHilo(RectTransform contenedor, string origen, string destino)
    {
        if (!nodos.ContainsKey(origen) || !nodos.ContainsKey(destino))
            return;

        Vector2 p1 = nodos[origen].posicionChincheta;
        Vector2 p2 = nodos[destino].posicionChincheta;
        Vector2 diff = p2 - p1;
        float distancia = diff.magnitude;
        float angulo = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

        GameObject lineaObj = new GameObject($"Hilo_{origen}_{destino}", typeof(RectTransform));
        lineaObj.transform.SetParent(contenedor, false);

        RectTransform r = lineaObj.GetComponent<RectTransform>();
        r.anchoredPosition = (p1 + p2) * 0.5f;
        r.sizeDelta = new Vector2(distancia, 4.5f);
        r.localRotation = Quaternion.Euler(0f, 0f, angulo);

        Image img = lineaObj.AddComponent<Image>();
        img.color = new Color(0.38f, 0.27f, 0.24f, 0.34f);

        hilos.Add(new ConexionHilo
        {
            nodoOrigen = origen,
            nodoDestino = destino,
            lineaImg = img,
            desbloqueada = false
        });
    }

    public void ActualizarSegunPistaOContacto(string textoClave, bool cambiarPestanaAutomatico = true)
    {
        if (string.IsNullOrEmpty(textoClave))
            return;

        AsegurarConstruido();

        // --- ACTO I ---
        if (textoClave.Contains("Informe") || textoClave.Contains("Almacén"))
        {
            DesbloquearNodo("ALMACEN");
            DesbloquearHilo("OFICINA", "ALMACEN");
        }
        if (textoClave.Contains("Cuervo") || textoClave.Contains("embarque"))
        {
            DesbloquearNodo("ALMACEN");
            DesbloquearNodo("CUERVO");
            DesbloquearHilo("OFICINA", "ALMACEN");
            DesbloquearHilo("ALMACEN", "CUERVO");
        }
        if (textoClave.Contains("Pase VIP") || textoClave.Contains("Manifiesto") || textoClave.Contains("sobornos") || textoClave.Contains("Marcus") || textoClave.Contains("Ejecución"))
        {
            DesbloquearNodo("CUERVO");
            DesbloquearNodo("CLUB");
            DesbloquearHilo("ALMACEN", "CUERVO");
            DesbloquearHilo("CUERVO", "CLUB");
        }
        if (textoClave.Contains("Valeria") || textoClave.Contains("Grabación"))
        {
            DesbloquearNodo("CLUB");
            DesbloquearNodo("VALERIA");
            DesbloquearNodo("ORGANIZACION");
            DesbloquearHilo("CUERVO", "CLUB");
            DesbloquearHilo("CLUB", "VALERIA");
            DesbloquearHilo("VALERIA", "ORGANIZACION");
            DesbloquearHilo("ORGANIZACION", "MILA");
        }
        if (textoClave.Contains("carta de Mila"))
        {
            DesbloquearNodo("ORGANIZACION");
            DesbloquearHilo("ORGANIZACION", "OFICINA");
            DesbloquearHilo("ORGANIZACION", "MILA");
            DesbloquearNodo("A2_METRO");
        }

        // --- ACTO II: EL CONSEJO DE SANGRE ---
        if (textoClave.Contains("Organigrama") || textoClave.Contains("Consejo de Sangre"))
        {
            DesbloquearNodo("A2_METRO");
            DesbloquearNodo("A2_CONSEJO");
            DesbloquearNodo("A2_SALAZAR");
            DesbloquearNodo("A2_KROV");
            DesbloquearNodo("A2_PATRIARCA");
            DesbloquearHilo("A2_METRO", "A2_CONSEJO");
            DesbloquearHilo("A2_CONSEJO", "A2_SALAZAR");
            DesbloquearHilo("A2_CONSEJO", "A2_KROV");
            DesbloquearHilo("A2_CONSEJO", "A2_PATRIARCA");
            if (cambiarPestanaAutomatico)
                CambiarPagina(2);
        }
        if (textoClave.Contains("Kael") || textoClave.Contains("Sector 19") || textoClave.Contains("Clínica"))
        {
            DesbloquearNodo("A2_METRO");
            DesbloquearNodo("A2_KAEL");
            DesbloquearHilo("A2_METRO", "A2_KAEL");
            if (cambiarPestanaAutomatico)
                CambiarPagina(2);
        }
        if (textoClave.Contains("Salazar") || textoClave.Contains("Casino") || textoClave.Contains("Sangre Real") || textoClave.Contains("Autopsia"))
        {
            DesbloquearNodo("A2_KAEL");
            DesbloquearNodo("A2_SALAZAR");
            DesbloquearHilo("A2_METRO", "A2_KAEL");
            DesbloquearHilo("A2_KAEL", "A2_SALAZAR");
            DesbloquearHilo("A2_SALAZAR", "A2_PATRIARCA");
            if (cambiarPestanaAutomatico)
                CambiarPagina(2);
        }
        if (textoClave.Contains("Elena Vega") || textoClave.Contains("Comisaría") || textoClave.Contains("Libros Contables") || textoClave.Contains("Credencial Policial"))
        {
            DesbloquearNodo("A2_SALAZAR");
            DesbloquearNodo("A2_VEGA");
            DesbloquearNodo("A2_KROV");
            DesbloquearHilo("A2_CONSEJO", "A2_KROV");
            DesbloquearHilo("A2_VEGA", "A2_KROV");
            if (cambiarPestanaAutomatico)
                CambiarPagina(2);
        }
        if (textoClave.Contains("Viktor Vane") || textoClave.Contains("Matadero"))
        {
            DesbloquearNodo("A2_KROV");
            DesbloquearNodo("A2_PATRIARCA");
            DesbloquearHilo("A2_KROV", "A2_PATRIARCA");
            if (cambiarPestanaAutomatico)
                CambiarPagina(2);
        }
    }

    private void DesbloquearNodo(string id)
    {
        if (!nodos.TryGetValue(id, out NodoTarjeta n))
            return;

        n.fondo.color = new Color(0.95f, 0.90f, 0.78f, 1f);
        n.textoEstado.text = n.subtituloReal;
        n.textoEstado.color = new Color(0.18f, 0.14f, 0.12f, 1f);
    }

    private void DesbloquearHilo(string origen, string destino)
    {
        foreach (ConexionHilo h in hilos)
        {
            if ((h.nodoOrigen == origen && h.nodoDestino == destino) ||
                (h.nodoOrigen == destino && h.nodoDestino == origen))
            {
                h.desbloqueada = true;
                h.lineaImg.color = new Color(0.88f, 0.12f, 0.14f, 0.95f);
            }
        }
    }
}
