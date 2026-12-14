using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Diario de Investigación rediseñado estilo Expediente Policial Neo-Noir (tecla J / TAB / B):
// - Muestra SIEMPRE las pistas más nuevas arriba del todo con etiqueta [NUEVA] y autoselección inmediata.
// - Diseño en 2 columnas (Lista desplazable con rueda del ratón / flechas / clic a la izquierda + Ficha completa legible a la derecha)
//   para que NUNCA se corte ninguna pista en pantalla aunque tengas más de 25 evidencias.
// - Sub-pestañas limpias para Pistas, Estado de Zonas y Contactos, más acceso directo al Tablero de Hilos Rojos [B].
public class EvidenceJournal : MonoBehaviour
{
    [SerializeField] private GameObject journalPanel;
    [SerializeField] private TMP_Text journalText;

    private enum SeccionDiario
    {
        Pistas = 0,
        Zonas = 1,
        Contactos = 2
    }

    [System.Serializable]
    private class Pista
    {
        public int numeroOrden;
        public string titulo;
        public string descripcion;
        public string lugar;
        public string fecha;

        public Pista(int numeroOrden, string titulo, string descripcion, string lugar, string fecha)
        {
            this.numeroOrden = numeroOrden;
            this.titulo = titulo;
            this.descripcion = descripcion;
            this.lugar = lugar;
            this.fecha = fecha;
        }
    }

    private readonly List<Pista> pistas = new List<Pista>();
    private readonly List<string> contactos = new List<string>();
    private string objetivoActual = "Investiga tu oficina y busca respuestas.";

    public int CantidadPistas => pistas.Count;

    private DetectiveBoardUI tableroDetective;
    private bool mostrandoTablero = false;
    private SeccionDiario seccionActual = SeccionDiario.Pistas;
    private int indicePistaSeleccionada = -1;

    // Referencias UI generadas por código para el Expediente
    private bool uiConstruida = false;
    private GameObject vistaExpediente;
    private TMP_Text txtObjetivoActual;
    private Image imgBtnSecPistas;
    private Image imgBtnSecZonas;
    private Image imgBtnSecContactos;
    private TMP_Text txtBtnSecPistas;
    private TMP_Text txtBtnSecZonas;
    private TMP_Text txtBtnSecContactos;

    private GameObject contenedorSplitPistas;
    private ScrollRect scrollListaPistas;
    private RectTransform contenidoListaPistas;
    private readonly List<Image> fondosFilasPista = new List<Image>();
    private readonly List<int> indicesRealesFilas = new List<int>();

    private TMP_Text txtFichaBadge;
    private TMP_Text txtFichaTitulo;
    private TMP_Text txtFichaMeta;
    private TMP_Text txtFichaCuerpo;
    private ScrollRect scrollFichaCuerpo;

    private GameObject contenedorPanelSecundario;
    private TMP_Text txtPanelSecundario;

    public void Configurar(GameObject panel, TMP_Text texto)
    {
        journalPanel = panel;
        journalText = texto;
    }

    private void Awake()
    {
        AsegurarEventSystem();
    }

    private void Start()
    {
        AsegurarEventSystem();
        AsegurarInterfazConstruida();

        if (journalPanel != null)
            journalPanel.SetActive(false);

        ActualizarDiario();
    }

    private static void AsegurarEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    private void AsegurarInterfazConstruida()
    {
        if (journalPanel == null)
            return;

        // Ampliar el panel principal para que tanto el Diario en 2 columnas como el Tablero de Hilos Rojos respiren con holgura
        RectTransform panelRect = journalPanel.GetComponent<RectTransform>();
        if (panelRect != null)
        {
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(1260f, 800f);
        }

        // Ocultar el antiguo texto plano que se desbordaba y cortaba las pistas
        if (journalText != null)
            journalText.gameObject.SetActive(false);

        // Asegurar que el Tablero de Detective esté reconstruido con su versión de 2 páginas (Acto I y Acto II)
        if (tableroDetective == null)
        {
            tableroDetective = journalPanel.GetComponentInChildren<DetectiveBoardUI>(true);
            if (tableroDetective == null)
                tableroDetective = DetectiveBoardUI.CrearEnPanel(journalPanel.transform);
        }

        if (tableroDetective != null)
        {
            tableroDetective.AsegurarConstruido();
            ReaplicarProgresoAlTablero();
            tableroDetective.gameObject.SetActive(mostrandoTablero);
        }

        if (uiConstruida && vistaExpediente != null)
            return;

        Transform viejo = journalPanel.transform.Find("Vista_ExpedienteDiario");
        if (viejo != null)
        {
            viejo.SetParent(null);
            Destroy(viejo.gameObject);
        }

        ConstruirVistaExpediente();
        uiConstruida = true;
    }

    private void ConstruirVistaExpediente()
    {
        TMP_FontAsset fuente = ObtenerFuente();

        vistaExpediente = new GameObject("Vista_ExpedienteDiario", typeof(RectTransform));
        vistaExpediente.transform.SetParent(journalPanel.transform, false);
        RectTransform rRoot = vistaExpediente.GetComponent<RectTransform>();
        rRoot.anchorMin = Vector2.zero;
        rRoot.anchorMax = Vector2.one;
        rRoot.offsetMin = new Vector2(26f, 22f);
        rRoot.offsetMax = new Vector2(-26f, -22f);

        // 1. CABECERA SUPERIOR
        TMP_Text titulo = CrearTexto(vistaExpediente.transform, "Titulo_Diario", fuente,
            "DIARIO DE INVESTIGACIÓN — ARTUR JONES", 23f, FontStyles.Bold, new Color(1f, 0.78f, 0.22f), TextAlignmentOptions.MidlineLeft);
        PosicionarArriba(titulo.rectTransform, 0f, -2f, 680f, 38f, true);

        CrearBotonAccion(vistaExpediente.transform, "Btn_IrTablero", fuente,
            "[B / TAB] TABLERO DE HILOS ROJOS", new Vector2(-135f, -4f), new Vector2(310f, 34f),
            new Color(0.62f, 0.12f, 0.15f, 0.96f), () =>
            {
                EstablecerModoTablero(true);
                ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            });

        CrearBotonAccion(vistaExpediente.transform, "Btn_CerrarDiario", fuente,
            "[J] CERRAR", new Vector2(0f, -4f), new Vector2(118f, 34f),
            new Color(0.16f, 0.19f, 0.25f, 0.96f), () =>
            {
                if (journalPanel != null)
                    journalPanel.SetActive(false);
                ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            }, true);

        // 2. FRANJA DE OBJETIVO ACTUAL
        GameObject cajaObj = CrearPanel(vistaExpediente.transform, "Caja_Objetivo", new Color(0.06f, 0.09f, 0.14f, 0.96f));
        RectTransform rObj = cajaObj.GetComponent<RectTransform>();
        rObj.anchorMin = new Vector2(0f, 1f);
        rObj.anchorMax = new Vector2(1f, 1f);
        rObj.pivot = new Vector2(0.5f, 1f);
        rObj.anchoredPosition = new Vector2(0f, -46f);
        rObj.sizeDelta = new Vector2(0f, 58f);

        GameObject acentoObj = CrearPanel(cajaObj.transform, "Acento_Azul", new Color(0.31f, 0.76f, 0.97f, 1f));
        RectTransform rAc = acentoObj.GetComponent<RectTransform>();
        rAc.anchorMin = new Vector2(0f, 0f);
        rAc.anchorMax = new Vector2(0f, 1f);
        rAc.pivot = new Vector2(0f, 0.5f);
        rAc.anchoredPosition = Vector2.zero;
        rAc.sizeDelta = new Vector2(5f, 0f);

        txtObjetivoActual = CrearTexto(cajaObj.transform, "Txt_Objetivo", fuente, "", 17.5f, FontStyles.Normal, Color.white, TextAlignmentOptions.MidlineLeft);
        RectTransform rTxtObj = txtObjetivoActual.rectTransform;
        rTxtObj.anchorMin = Vector2.zero;
        rTxtObj.anchorMax = Vector2.one;
        rTxtObj.offsetMin = new Vector2(18f, 6f);
        rTxtObj.offsetMax = new Vector2(-16f, -6f);

        // 3. SUB-PESTAÑAS DEL DIARIO (Pistas / Zonas / Contactos)
        imgBtnSecPistas = CrearBotonSeccion(vistaExpediente.transform, "Tab_Pistas", fuente, "PISTAS Y EVIDENCIAS", new Vector2(0f, -114f), 310f, out txtBtnSecPistas, () => CambiarSeccion(SeccionDiario.Pistas));
        imgBtnSecZonas = CrearBotonSeccion(vistaExpediente.transform, "Tab_Zonas", fuente, "ESTADO DE ESCENARIOS", new Vector2(320f, -114f), 290f, out txtBtnSecZonas, () => CambiarSeccion(SeccionDiario.Zonas));
        imgBtnSecContactos = CrearBotonSeccion(vistaExpediente.transform, "Tab_Contactos", fuente, "CONTACTOS E INFORMANTES", new Vector2(620f, -114f), 310f, out txtBtnSecContactos, () => CambiarSeccion(SeccionDiario.Contactos));

        TMP_Text ayudaNav = CrearTexto(vistaExpediente.transform, "Txt_AyudaNav", fuente,
            "Rueda ratón o [↑ / ↓] para recorrer pistas", 14.5f, FontStyles.Italic, new Color(0.68f, 0.76f, 0.84f), TextAlignmentOptions.MidlineRight);
        RectTransform rAyuda = ayudaNav.rectTransform;
        rAyuda.anchorMin = new Vector2(1f, 1f);
        rAyuda.anchorMax = new Vector2(1f, 1f);
        rAyuda.pivot = new Vector2(1f, 1f);
        rAyuda.anchoredPosition = new Vector2(0f, -118f);
        rAyuda.sizeDelta = new Vector2(270f, 28f);

        // 4. CONTENEDOR PRINCIPAL DIVIDIDO (LISTA IZQUIERDA + FICHA COMPLETA DERECHA)
        contenedorSplitPistas = new GameObject("Split_Pistas", typeof(RectTransform));
        contenedorSplitPistas.transform.SetParent(vistaExpediente.transform, false);
        RectTransform rSplit = contenedorSplitPistas.GetComponent<RectTransform>();
        rSplit.anchorMin = Vector2.zero;
        rSplit.anchorMax = Vector2.one;
        rSplit.offsetMin = new Vector2(0f, 0f);
        rSplit.offsetMax = new Vector2(0f, -156f);

        ConstruirColumnaIzquierdaLista(contenedorSplitPistas.transform, fuente);
        ConstruirColumnaDerechaFicha(contenedorSplitPistas.transform, fuente);

        // 5. PANEL SECUNDARIO (Para Estado de Escenarios o Contactos, sin amontonar con las pistas)
        contenedorPanelSecundario = CrearPanel(vistaExpediente.transform, "Panel_Secundario", new Color(0.05f, 0.07f, 0.11f, 0.98f));
        RectTransform rSec = contenedorPanelSecundario.GetComponent<RectTransform>();
        rSec.anchorMin = Vector2.zero;
        rSec.anchorMax = Vector2.one;
        rSec.offsetMin = new Vector2(0f, 0f);
        rSec.offsetMax = new Vector2(0f, -156f);
        contenedorPanelSecundario.AddComponent<RectMask2D>();

        txtPanelSecundario = CrearTexto(contenedorPanelSecundario.transform, "Txt_Secundario", fuente, "", 19f, FontStyles.Normal, Color.white, TextAlignmentOptions.TopLeft);
        txtPanelSecundario.lineSpacing = 8f;
        RectTransform rTxtSec = txtPanelSecundario.rectTransform;
        rTxtSec.anchorMin = Vector2.zero;
        rTxtSec.anchorMax = Vector2.one;
        rTxtSec.offsetMin = new Vector2(28f, 24f);
        rTxtSec.offsetMax = new Vector2(-28f, -24f);

        CambiarSeccion(SeccionDiario.Pistas);
    }

    private void ConstruirColumnaIzquierdaLista(Transform padre, TMP_FontAsset fuente)
    {
        GameObject colIzq = CrearPanel(padre, "Columna_ListaPistas", new Color(0.045f, 0.06f, 0.095f, 0.98f));
        RectTransform rIzq = colIzq.GetComponent<RectTransform>();
        rIzq.anchorMin = new Vector2(0f, 0f);
        rIzq.anchorMax = new Vector2(0f, 1f);
        rIzq.pivot = new Vector2(0f, 0.5f);
        rIzq.anchoredPosition = Vector2.zero;
        rIzq.sizeDelta = new Vector2(455f, 0f);

        TMP_Text subIzq = CrearTexto(colIzq.transform, "Cabecera_Lista", fuente,
            "REGISTRO DE EVIDENCIAS (MÁS RECIENTES ARRIBA)", 13.5f, FontStyles.Bold, new Color(0.95f, 0.78f, 0.28f), TextAlignmentOptions.MidlineLeft);
        RectTransform rCab = subIzq.rectTransform;
        rCab.anchorMin = new Vector2(0f, 1f);
        rCab.anchorMax = new Vector2(1f, 1f);
        rCab.pivot = new Vector2(0.5f, 1f);
        rCab.anchoredPosition = new Vector2(0f, -8f);
        rCab.sizeDelta = new Vector2(-24f, 24f);

        // Viewport con RectMask2D + ScrollRect
        GameObject viewport = new GameObject("Viewport_Lista", typeof(RectTransform));
        viewport.transform.SetParent(colIzq.transform, false);
        RectTransform rVp = viewport.GetComponent<RectTransform>();
        rVp.anchorMin = Vector2.zero;
        rVp.anchorMax = Vector2.one;
        rVp.offsetMin = new Vector2(10f, 10f);
        rVp.offsetMax = new Vector2(-10f, -38f);
        Image imgVp = viewport.AddComponent<Image>();
        imgVp.color = new Color(0f, 0f, 0f, 0.01f);
        viewport.AddComponent<RectMask2D>();

        GameObject content = new GameObject("Content_Lista", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        contenidoListaPistas = content.GetComponent<RectTransform>();
        contenidoListaPistas.anchorMin = new Vector2(0f, 1f);
        contenidoListaPistas.anchorMax = new Vector2(1f, 1f);
        contenidoListaPistas.pivot = new Vector2(0.5f, 1f);
        contenidoListaPistas.anchoredPosition = Vector2.zero;
        contenidoListaPistas.sizeDelta = new Vector2(0f, 0f);

        VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 7f;
        vlg.padding = new RectOffset(2, 6, 2, 8);
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollListaPistas = colIzq.AddComponent<ScrollRect>();
        scrollListaPistas.viewport = rVp;
        scrollListaPistas.content = contenidoListaPistas;
        scrollListaPistas.horizontal = false;
        scrollListaPistas.vertical = true;
        scrollListaPistas.movementType = ScrollRect.MovementType.Clamped;
        scrollListaPistas.scrollSensitivity = 36f;
    }

    private void ConstruirColumnaDerechaFicha(Transform padre, TMP_FontAsset fuente)
    {
        GameObject colDer = CrearPanel(padre, "Columna_FichaDetalle", new Color(0.065f, 0.085f, 0.13f, 0.98f));
        RectTransform rDer = colDer.GetComponent<RectTransform>();
        rDer.anchorMin = Vector2.zero;
        rDer.anchorMax = Vector2.one;
        rDer.offsetMin = new Vector2(472f, 0f);
        rDer.offsetMax = Vector2.zero;

        // Borde superior decorativo del dossier
        GameObject lineaSup = CrearPanel(colDer.transform, "Borde_Dossier", new Color(0.92f, 0.72f, 0.22f, 0.90f));
        RectTransform rLin = lineaSup.GetComponent<RectTransform>();
        rLin.anchorMin = new Vector2(0f, 1f);
        rLin.anchorMax = new Vector2(1f, 1f);
        rLin.pivot = new Vector2(0.5f, 1f);
        rLin.anchoredPosition = Vector2.zero;
        rLin.sizeDelta = new Vector2(0f, 4f);

        txtFichaBadge = CrearTexto(colDer.transform, "Txt_Badge", fuente, "EXPEDIENTE DE PISTA", 14.5f, FontStyles.Bold, new Color(0.45f, 0.86f, 1f), TextAlignmentOptions.MidlineLeft);
        RectTransform rBadge = txtFichaBadge.rectTransform;
        rBadge.anchorMin = new Vector2(0f, 1f);
        rBadge.anchorMax = new Vector2(1f, 1f);
        rBadge.pivot = new Vector2(0.5f, 1f);
        rBadge.anchoredPosition = new Vector2(0f, -16f);
        rBadge.sizeDelta = new Vector2(-56f, 24f);

        txtFichaTitulo = CrearTexto(colDer.transform, "Txt_TituloPista", fuente, "Selecciona una evidencia", 25f, FontStyles.Bold, new Color(1f, 0.84f, 0.30f), TextAlignmentOptions.TopLeft);
        RectTransform rTit = txtFichaTitulo.rectTransform;
        rTit.anchorMin = new Vector2(0f, 1f);
        rTit.anchorMax = new Vector2(1f, 1f);
        rTit.pivot = new Vector2(0.5f, 1f);
        rTit.anchoredPosition = new Vector2(0f, -44f);
        rTit.sizeDelta = new Vector2(-56f, 64f);

        txtFichaMeta = CrearTexto(colDer.transform, "Txt_MetaPista", fuente, "", 15.5f, FontStyles.Italic, new Color(0.68f, 0.78f, 0.86f), TextAlignmentOptions.MidlineLeft);
        RectTransform rMeta = txtFichaMeta.rectTransform;
        rMeta.anchorMin = new Vector2(0f, 1f);
        rMeta.anchorMax = new Vector2(1f, 1f);
        rMeta.pivot = new Vector2(0.5f, 1f);
        rMeta.anchoredPosition = new Vector2(0f, -110f);
        rMeta.sizeDelta = new Vector2(-56f, 28f);

        GameObject sep = CrearPanel(colDer.transform, "Separador", new Color(1f, 1f, 1f, 0.12f));
        RectTransform rSep = sep.GetComponent<RectTransform>();
        rSep.anchorMin = new Vector2(0f, 1f);
        rSep.anchorMax = new Vector2(1f, 1f);
        rSep.pivot = new Vector2(0.5f, 1f);
        rSep.anchoredPosition = new Vector2(0f, -144f);
        rSep.sizeDelta = new Vector2(-56f, 2f);

        // Área desplazable para la descripción completa de la pista
        GameObject vpDoc = new GameObject("Viewport_Documento", typeof(RectTransform));
        vpDoc.transform.SetParent(colDer.transform, false);
        RectTransform rVpDoc = vpDoc.GetComponent<RectTransform>();
        rVpDoc.anchorMin = Vector2.zero;
        rVpDoc.anchorMax = Vector2.one;
        rVpDoc.offsetMin = new Vector2(28f, 24f);
        rVpDoc.offsetMax = new Vector2(-28f, -158f);
        Image imgVpDoc = vpDoc.AddComponent<Image>();
        imgVpDoc.color = new Color(0f, 0f, 0f, 0.01f);
        vpDoc.AddComponent<RectMask2D>();

        GameObject contDoc = new GameObject("Content_Documento", typeof(RectTransform));
        contDoc.transform.SetParent(vpDoc.transform, false);
        RectTransform rContDoc = contDoc.GetComponent<RectTransform>();
        rContDoc.anchorMin = new Vector2(0f, 1f);
        rContDoc.anchorMax = new Vector2(1f, 1f);
        rContDoc.pivot = new Vector2(0.5f, 1f);
        rContDoc.anchoredPosition = Vector2.zero;
        rContDoc.sizeDelta = Vector2.zero;

        VerticalLayoutGroup vlgDoc = contDoc.AddComponent<VerticalLayoutGroup>();
        vlgDoc.childControlWidth = true;
        vlgDoc.childControlHeight = true;
        vlgDoc.childForceExpandWidth = true;
        vlgDoc.childForceExpandHeight = false;

        ContentSizeFitter csfDoc = contDoc.AddComponent<ContentSizeFitter>();
        csfDoc.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        txtFichaCuerpo = CrearTexto(contDoc.transform, "Txt_CuerpoPista", fuente, "", 20.5f, FontStyles.Normal, new Color(0.95f, 0.94f, 0.90f), TextAlignmentOptions.TopLeft);
        txtFichaCuerpo.lineSpacing = 10f;

        scrollFichaCuerpo = colDer.AddComponent<ScrollRect>();
        scrollFichaCuerpo.viewport = rVpDoc;
        scrollFichaCuerpo.content = rContDoc;
        scrollFichaCuerpo.horizontal = false;
        scrollFichaCuerpo.vertical = true;
        scrollFichaCuerpo.movementType = ScrollRect.MovementType.Clamped;
        scrollFichaCuerpo.scrollSensitivity = 32f;
    }

    private void Update()
    {
        if (DialogueUI.EstaEnDialogo || MilaMemoryCutsceneUI.EstaEnRecuerdo || StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || KeypadUI.EstaAbierto)
            return;

        if (Input.GetKeyDown(KeyCode.J))
        {
            if (journalPanel != null)
            {
                AsegurarInterfazConstruida();
                bool abrir = !journalPanel.activeSelf || mostrandoTablero;
                journalPanel.SetActive(abrir);
                if (abrir)
                    EstablecerModoTablero(false);
                ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            if (journalPanel != null)
            {
                AsegurarInterfazConstruida();
                bool abrir = !journalPanel.activeSelf || !mostrandoTablero;
                journalPanel.SetActive(abrir);
                if (abrir)
                    EstablecerModoTablero(true);
                ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            }
            return;
        }

        if (journalPanel == null || !journalPanel.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            journalPanel.SetActive(false);
            ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            EstablecerModoTablero(!mostrandoTablero);
            ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            return;
        }

        // Navegación cómoda por teclado dentro del Diario [J]
        if (!mostrandoTablero && seccionActual == SeccionDiario.Pistas && pistas.Count > 0)
        {
            // Como la lista muestra la más reciente arriba (índice mayor arriba), Arriba sube hacia pistas.Count - 1
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                int nuevo = Mathf.Min(pistas.Count - 1, indicePistaSeleccionada + 1);
                if (nuevo != indicePistaSeleccionada)
                {
                    SeleccionarPista(nuevo, true);
                    ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
                }
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                int nuevo = Mathf.Max(0, indicePistaSeleccionada - 1);
                if (nuevo != indicePistaSeleccionada)
                {
                    SeleccionarPista(nuevo, true);
                    ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
                }
            }
        }
    }

    public void EstablecerModoTablero(bool verTablero)
    {
        AsegurarInterfazConstruida();
        mostrandoTablero = verTablero;

        if (journalText != null)
            journalText.gameObject.SetActive(false);
        if (vistaExpediente != null)
            vistaExpediente.SetActive(!verTablero);
        if (tableroDetective != null)
        {
            tableroDetective.AsegurarConstruido();
            ReaplicarProgresoAlTablero();
            tableroDetective.gameObject.SetActive(verTablero);
        }

        if (!verTablero)
            ActualizarDiario();
    }

    private void ReaplicarProgresoAlTablero()
    {
        if (tableroDetective == null)
            return;

        foreach (Pista p in pistas)
            tableroDetective.ActualizarSegunPistaOContacto(p.titulo, false);
        foreach (string c in contactos)
            tableroDetective.ActualizarSegunPistaOContacto(c, false);
    }

    public void AgregarPista(string titulo, string descripcion)
    {
        AgregarPista(titulo, descripcion, "Oficina de Artur", "Noche del 14 de octubre");
    }

    public void AgregarPista(string titulo, string descripcion, string lugar, string fecha)
    {
        if (pistas.Exists(p => p.titulo == titulo))
            return;

        pistas.Add(new Pista(pistas.Count + 1, titulo, descripcion, lugar, fecha));
        indicePistaSeleccionada = pistas.Count - 1; // Seleccionar automáticamente la pista recién recogida

        if (tableroDetective != null)
        {
            tableroDetective.AsegurarConstruido();
            tableroDetective.ActualizarSegunPistaOContacto(titulo, true);
        }

        ActualizarDiario();
        if (scrollListaPistas != null)
            scrollListaPistas.verticalNormalizedPosition = 1f; // Subir al tope donde está la pista nueva

        Debug.Log($"[DIARIO] Pista agregada: {titulo}");
    }

    public void AgregarContacto(string nombreYDetalle)
    {
        if (!contactos.Contains(nombreYDetalle))
        {
            contactos.Add(nombreYDetalle);
            if (tableroDetective != null)
            {
                tableroDetective.AsegurarConstruido();
                tableroDetective.ActualizarSegunPistaOContacto(nombreYDetalle, true);
            }
            ActualizarDiario();
        }
    }

    public void EstablecerObjetivo(string nuevoObjetivo)
    {
        objetivoActual = nuevoObjetivo;
        ActualizarDiario();
    }

    public void RefrescarVista()
    {
        ActualizarDiario();
    }

    private void CambiarSeccion(SeccionDiario nuevaSeccion)
    {
        seccionActual = nuevaSeccion;
        ActualizarDiario();
    }

    private void SeleccionarPista(int indiceReal, bool ajustarScroll = false)
    {
        if (pistas.Count == 0)
        {
            indicePistaSeleccionada = -1;
            MostrarFichaVacia();
            return;
        }

        indicePistaSeleccionada = Mathf.Clamp(indiceReal, 0, pistas.Count - 1);
        Pista p = pistas[indicePistaSeleccionada];

        bool esActo2 = p.lugar.Contains("Metro") || p.lugar.Contains("Clínica") || p.lugar.Contains("Casino") ||
                       p.lugar.Contains("Comisaría") || p.lugar.Contains("Matadero") || p.titulo.Contains("Consejo") || p.titulo.Contains("Kael");
        string etiquetaActo = esActo2 ? "ACTO II — EL CONSEJO DE SANGRE" : "ACTO I — CASO MILA JONES";
        string etiquetaNueva = (indicePistaSeleccionada == pistas.Count - 1) ? "   <color=#69F0AE>[ÚLTIMA PISTA RECOGIDA]</color>" : "";

        if (txtFichaBadge != null)
            txtFichaBadge.text = $"EVIDENCIA #{p.numeroOrden:00} DE {pistas.Count:00}  ·  {etiquetaActo}{etiquetaNueva}";
        if (txtFichaTitulo != null)
            txtFichaTitulo.text = p.titulo;
        if (txtFichaMeta != null)
            txtFichaMeta.text = $"<color=#4FC3F7>Lugar:</color> {p.lugar}     <color=#4FC3F7>Fecha / Hora:</color> {p.fecha}";
        if (txtFichaCuerpo != null)
            txtFichaCuerpo.text = p.descripcion;
        if (scrollFichaCuerpo != null)
            scrollFichaCuerpo.verticalNormalizedPosition = 1f;

        ActualizarColoresFilas();

        if (ajustarScroll && scrollListaPistas != null && pistas.Count > 1)
        {
            // posición 0 en la lista visual = pistas.Count - 1 (arriba -> 1f), última fila = 0 (abajo -> 0f)
            int ordenVisual = (pistas.Count - 1) - indicePistaSeleccionada;
            float norm = 1f - ((float)ordenVisual / (pistas.Count - 1));
            scrollListaPistas.verticalNormalizedPosition = Mathf.Clamp01(norm);
        }
    }

    private void MostrarFichaVacia()
    {
        if (txtFichaBadge != null)
            txtFichaBadge.text = "SIN EVIDENCIAS REGISTRADAS";
        if (txtFichaTitulo != null)
            txtFichaTitulo.text = "Todavía no has recogido pistas";
        if (txtFichaMeta != null)
            txtFichaMeta.text = "Explora los escenarios y pulsa [E] sobre documentos, grabaciones o pruebas.";
        if (txtFichaCuerpo != null)
            txtFichaCuerpo.text = "Cada pista que recojas aparecerá inmediatamente en la parte superior de la lista izquierda y podrás leer aquí su contenido íntegro sin recortes.";
    }

    private void ActualizarDiario()
    {
        if (!uiConstruida || vistaExpediente == null)
            return;

        if (txtObjetivoActual != null)
            txtObjetivoActual.text = $"<b><color=#4FC3F7>OBJETIVO ACTUAL:</color></b>  {objetivoActual}";

        if (txtBtnSecPistas != null)
            txtBtnSecPistas.text = $"PISTAS Y EVIDENCIAS ({pistas.Count})";
        if (txtBtnSecZonas != null)
            txtBtnSecZonas.text = "ESTADO DE ESCENARIOS";
        if (txtBtnSecContactos != null)
            txtBtnSecContactos.text = $"CONTACTOS ({contactos.Count})";

        Color activo = new Color(0.78f, 0.56f, 0.14f, 1f);
        Color inactivo = new Color(0.11f, 0.14f, 0.20f, 0.95f);
        if (imgBtnSecPistas != null) imgBtnSecPistas.color = (seccionActual == SeccionDiario.Pistas) ? activo : inactivo;
        if (imgBtnSecZonas != null) imgBtnSecZonas.color = (seccionActual == SeccionDiario.Zonas) ? activo : inactivo;
        if (imgBtnSecContactos != null) imgBtnSecContactos.color = (seccionActual == SeccionDiario.Contactos) ? activo : inactivo;

        bool verPistas = (seccionActual == SeccionDiario.Pistas);
        if (contenedorSplitPistas != null)
            contenedorSplitPistas.SetActive(verPistas);
        if (contenedorPanelSecundario != null)
            contenedorPanelSecundario.SetActive(!verPistas);

        if (verPistas)
        {
            ReconstruirListaVisualPistas();
            if (indicePistaSeleccionada < 0 || indicePistaSeleccionada >= pistas.Count)
                indicePistaSeleccionada = pistas.Count - 1;
            SeleccionarPista(indicePistaSeleccionada, false);
        }
        else if (seccionActual == SeccionDiario.Zonas && txtPanelSecundario != null)
        {
            if (LocationStateManager.Instancia != null)
                txtPanelSecundario.text = LocationStateManager.Instancia.GenerarTextoResumenLugares();
            else
                txtPanelSecundario.text = "<i>No hay datos de escenarios todavía.</i>";
        }
        else if (seccionActual == SeccionDiario.Contactos && txtPanelSecundario != null)
        {
            if (contactos.Count == 0)
            {
                txtPanelSecundario.text = "<b><color=#BA68C8>PERSONAJES E INFORMANTES</color></b>\n\n<i>Todavía no has interrogado a ningún contacto clave.</i>";
            }
            else
            {
                string c = "<b><color=#BA68C8>PERSONAJES E INFORMANTES REGISTRADOS</color></b>\n\n";
                for (int i = contactos.Count - 1; i >= 0; i--)
                    c += $"• {contactos[i]}\n\n";
                txtPanelSecundario.text = c;
            }
        }
    }

    private void ReconstruirListaVisualPistas()
    {
        if (contenidoListaPistas == null)
            return;

        for (int i = contenidoListaPistas.childCount - 1; i >= 0; i--)
        {
            Transform h = contenidoListaPistas.GetChild(i);
            h.SetParent(null);
            Destroy(h.gameObject);
        }
        fondosFilasPista.Clear();
        indicesRealesFilas.Clear();

        TMP_FontAsset fuente = ObtenerFuente();

        if (pistas.Count == 0)
        {
            GameObject vacio = CrearPanel(contenidoListaPistas, "Fila_Vacia", new Color(0.08f, 0.10f, 0.15f, 0.8f));
            LayoutElement le = vacio.AddComponent<LayoutElement>();
            le.preferredHeight = 70f;
            TMP_Text t = CrearTexto(vacio.transform, "Txt", fuente, "<i>Ninguna pista recogida aún.</i>", 15.5f, FontStyles.Normal, new Color(0.65f, 0.72f, 0.80f), TextAlignmentOptions.Center);
            EstirarCompleto(t.rectTransform, 10f, 6f);
            return;
        }

        // Orden inverso: LA MÁS NUEVA SIEMPRE ARRIBA DEL TODO
        for (int idx = pistas.Count - 1; idx >= 0; idx--)
        {
            int idxCapturado = idx;
            Pista p = pistas[idx];
            bool esMasNueva = (idx == pistas.Count - 1);

            GameObject fila = CrearPanel(contenidoListaPistas, "Fila_Pista_" + p.numeroOrden, new Color(0.09f, 0.12f, 0.18f, 0.95f));
            LayoutElement le = fila.AddComponent<LayoutElement>();
            le.minHeight = 68f;
            le.preferredHeight = 68f;

            Image imgFila = fila.GetComponent<Image>();
            Button btn = fila.AddComponent<Button>();
            btn.targetGraphic = imgFila;
            btn.onClick.AddListener(() =>
            {
                SeleccionarPista(idxCapturado, false);
                ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
            });

            string badgeNueva = esMasNueva ? " <color=#69F0AE><b>[NUEVA]</b></color>" : "";
            string etiquetaFila = $"<b><color=#FFD54F>#{p.numeroOrden:00}</color>  {p.titulo}</b>{badgeNueva}\n<size=13><color=#90A4AE>{p.lugar}</color></size>";

            TMP_Text txtFila = CrearTexto(fila.transform, "Txt_Fila", fuente, etiquetaFila, 15.5f, FontStyles.Normal, Color.white, TextAlignmentOptions.MidlineLeft);
            txtFila.raycastTarget = false;
            EstirarCompleto(txtFila.rectTransform, 14f, 6f);

            fondosFilasPista.Add(imgFila);
            indicesRealesFilas.Add(idxCapturado);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(contenidoListaPistas);
        ActualizarColoresFilas();
    }

    private void ActualizarColoresFilas()
    {
        for (int i = 0; i < fondosFilasPista.Count; i++)
        {
            if (fondosFilasPista[i] == null)
                continue;
            bool seleccionada = (indicesRealesFilas[i] == indicePistaSeleccionada);
            fondosFilasPista[i].color = seleccionada
                ? new Color(0.26f, 0.20f, 0.08f, 1f)
                : new Color(0.085f, 0.11f, 0.165f, 0.95f);
        }
    }

    // =========================================================================
    // UTILIDADES UI
    // =========================================================================
    private static TMP_FontAsset ObtenerFuente()
    {
        if (TMP_Settings.defaultFontAsset != null)
            return TMP_Settings.defaultFontAsset;
        TMP_FontAsset[] fuentes = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
        return fuentes.Length > 0 ? fuentes[0] : null;
    }

    private static GameObject CrearPanel(Transform padre, string nombre, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        return go;
    }

    private static TMP_Text CrearTexto(Transform padre, string nombre, TMP_FontAsset fuente, string contenido, float tam, FontStyles estilo, Color color, TextAlignmentOptions alineacion)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        TMP_Text t = go.AddComponent<TextMeshProUGUI>();
        if (fuente != null)
            t.font = fuente;
        t.text = contenido;
        t.fontSize = tam;
        t.fontStyle = estilo;
        t.color = color;
        t.alignment = alineacion;
        t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }

    private static void PosicionarArriba(RectTransform r, float x, float y, float w, float h, bool anclarIzquierda)
    {
        float ax = anclarIzquierda ? 0f : 1f;
        r.anchorMin = new Vector2(ax, 1f);
        r.anchorMax = new Vector2(ax, 1f);
        r.pivot = new Vector2(ax, 1f);
        r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(w, h);
    }

    private static void EstirarCompleto(RectTransform r, float padX, float padY)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = new Vector2(padX, padY);
        r.offsetMax = new Vector2(-padX, -padY);
    }

    private static Image CrearBotonSeccion(Transform padre, string nombre, TMP_FontAsset fuente, string texto, Vector2 pos, float ancho, out TMP_Text labelOut, UnityEngine.Events.UnityAction accion)
    {
        GameObject go = CrearPanel(padre, nombre, new Color(0.11f, 0.14f, 0.20f, 0.95f));
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0f, 1f);
        r.anchorMax = new Vector2(0f, 1f);
        r.pivot = new Vector2(0f, 1f);
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(ancho, 34f);

        Image img = go.GetComponent<Image>();
        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(() =>
        {
            accion?.Invoke();
            ProceduralAudioManager.AsegurarInstancia().ReproducirDiario();
        });

        labelOut = CrearTexto(go.transform, "Txt", fuente, texto, 14.5f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
        labelOut.raycastTarget = false;
        EstirarCompleto(labelOut.rectTransform, 6f, 2f);
        return img;
    }

    private static void CrearBotonAccion(Transform padre, string nombre, TMP_FontAsset fuente, string texto, Vector2 posDer, Vector2 tam, Color colorFondo, UnityEngine.Events.UnityAction accion, bool pegadoDerecha = false)
    {
        GameObject go = CrearPanel(padre, nombre, colorFondo);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(1f, 1f);
        r.anchorMax = new Vector2(1f, 1f);
        r.pivot = new Vector2(1f, 1f);
        r.anchoredPosition = pegadoDerecha ? posDer : posDer;
        r.sizeDelta = tam;

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = go.GetComponent<Image>();
        btn.onClick.AddListener(accion);

        TMP_Text t = CrearTexto(go.transform, "Txt", fuente, texto, 14f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
        t.raycastTarget = false;
        EstirarCompleto(t.rectTransform, 6f, 2f);
    }
}
