using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Interfaz cinematográfica Neo-Noir para conversaciones con soporte de retratos expresivos duales
// (Artur Jones a la izquierda e informantes clave como el Dr. Viktor Kael a la derecha, cambiando de expresión según la tensión).
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instancia { get; private set; }
    public static bool EstaEnDialogo { get; private set; }

    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private TMP_Text nombreText;
    [SerializeField] private TMP_Text contenidoText;
    [SerializeField] private TMP_Text ayudaText;

    private Image retratoArturImagen;
    private GameObject marcoRetratoNPC;
    private Image retratoNPCImagen;
    private string interlocutorActual = "";

    private static Sprite cacheKaelCalculador;
    private static Sprite cacheKaelAterrado;
    private static readonly Dictionary<string, Sprite> cacheRetratosExternos = new Dictionary<string, Sprite>();

    private readonly Queue<DialogueLine> colaLineas = new Queue<DialogueLine>();
    private Action onDialogoTerminado;

    public bool EstaActivo => EstaEnDialogo;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        if (panelDialogo != null)
            panelDialogo.SetActive(false);
        EstaEnDialogo = false;
    }

    public void Configurar(GameObject panel, TMP_Text nombre, TMP_Text contenido, TMP_Text ayuda)
    {
        panelDialogo = panel;
        nombreText = nombre;
        contenidoText = contenido;
        ayudaText = ayuda;

        if (panelDialogo != null)
            panelDialogo.SetActive(false);
    }

    public void IniciarDialogo(DialogueLine[] lineas, Action alTerminar = null)
    {
        if (lineas == null || lineas.Length == 0)
            return;

        colaLineas.Clear();
        interlocutorActual = "";
        foreach (DialogueLine linea in lineas)
        {
            colaLineas.Enqueue(linea);
            if (string.IsNullOrEmpty(interlocutorActual) && !string.IsNullOrEmpty(linea.personaje) && !linea.personaje.Contains("Artur"))
                interlocutorActual = linea.personaje;
        }

        onDialogoTerminado = alTerminar;
        EstaEnDialogo = true;

        if (panelDialogo != null)
            panelDialogo.SetActive(true);

        MostrarSiguienteLinea();
    }

    private void Update()
    {
        if (!EstaEnDialogo)
            return;

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            MostrarSiguienteLinea();
        }
    }

    private void MostrarSiguienteLinea()
    {
        if (colaLineas.Count == 0)
        {
            TerminarDialogo();
            return;
        }

        DialogueLine lineaActual = colaLineas.Dequeue();
        ProceduralAudioManager.AsegurarInstancia().ReproducirTecla();

        if (nombreText != null)
        {
            bool hablaArtur = lineaActual.personaje != null && lineaActual.personaje.Contains("Artur");
            nombreText.color = hablaArtur ? new Color(1f, 0.80f, 0.28f) : new Color(0.48f, 0.92f, 1f);
            nombreText.text = lineaActual.personaje;
        }

        if (contenidoText != null)
            contenidoText.text = lineaActual.texto;

        if (ayudaText != null)
            ayudaText.text = "[E / ESPACIO] Continuar";

        ActualizarRetratosDialogo(lineaActual);
    }

    private void ActualizarRetratosDialogo(DialogueLine linea)
    {
        if (panelDialogo == null)
            return;

        // 1. Retrato de Artur a la izquierda
        if (retratoArturImagen == null)
        {
            GameObject retObj = new GameObject("Retrato_Dialogo_Artur", typeof(RectTransform));
            retObj.transform.SetParent(panelDialogo.transform, false);
            RectTransform r = retObj.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0f, 0.5f);
            r.anchorMax = new Vector2(0f, 0.5f);
            r.pivot = new Vector2(0f, 0.5f);
            r.anchoredPosition = new Vector2(-175f, 15f);
            r.sizeDelta = new Vector2(165f, 205f);
            retratoArturImagen = retObj.AddComponent<Image>();
            retratoArturImagen.preserveAspect = true;
            retratoArturImagen.raycastTarget = false;
        }

        // 2. Marco y retrato expresivo del NPC interlocutor a la derecha
        if (marcoRetratoNPC == null)
        {
            marcoRetratoNPC = new GameObject("Marco_Retrato_NPC", typeof(RectTransform));
            marcoRetratoNPC.transform.SetParent(panelDialogo.transform, false);
            RectTransform rm = marcoRetratoNPC.GetComponent<RectTransform>();
            rm.anchorMin = new Vector2(1f, 0.5f);
            rm.anchorMax = new Vector2(1f, 0.5f);
            rm.pivot = new Vector2(1f, 0.5f);
            rm.anchoredPosition = new Vector2(178f, 12f);
            rm.sizeDelta = new Vector2(168f, 206f);
            Image fondoMarco = marcoRetratoNPC.AddComponent<Image>();
            fondoMarco.color = new Color(0.04f, 0.06f, 0.09f, 0.96f);
            fondoMarco.raycastTarget = false;

            GameObject imgObj = new GameObject("Retrato_NPC", typeof(RectTransform));
            imgObj.transform.SetParent(marcoRetratoNPC.transform, false);
            RectTransform ri = imgObj.GetComponent<RectTransform>();
            ri.anchorMin = Vector2.zero;
            ri.anchorMax = Vector2.one;
            ri.offsetMin = new Vector2(5f, 5f);
            ri.offsetMax = new Vector2(-5f, -5f);
            retratoNPCImagen = imgObj.AddComponent<Image>();
            retratoNPCImagen.preserveAspect = true;
            retratoNPCImagen.raycastTarget = false;
        }

        bool hablaArtur = linea.personaje != null && linea.personaje.Contains("Artur");
        bool mencionaMila = linea.texto != null && linea.texto.Contains("Mila");

        // Actualizar retrato de Artur (vulnerable al hablar de Mila, implacable al interrogar)
        Sprite spriteArtur = mencionaMila
            ? MilaMemoryCutsceneUI.RecortarDeHojaDiseno(0.42f, 0.26f, 0.19f, 0.31f)
            : MilaMemoryCutsceneUI.RecortarDeHojaDiseno(0.42f, 0.57f, 0.36f, 0.41f);

        if (spriteArtur != null)
        {
            retratoArturImagen.gameObject.SetActive(true);
            retratoArturImagen.sprite = spriteArtur;
            retratoArturImagen.color = hablaArtur ? Color.white : new Color(0.48f, 0.52f, 0.60f, 0.88f);
            retratoArturImagen.rectTransform.localScale = hablaArtur ? new Vector3(1.03f, 1.03f, 1f) : new Vector3(0.96f, 0.96f, 1f);
        }
        else
        {
            retratoArturImagen.gameObject.SetActive(false);
        }

        // Actualizar retrato real del NPC interlocutor (Cuervo, Valeria, Dr. Viktor Kael, Inspectora Elena Vega)
        Sprite spriteNPC = ObtenerRetratoNPCPorNombre(interlocutorActual, linea);

        if (spriteNPC != null)
        {
            marcoRetratoNPC.SetActive(true);
            retratoNPCImagen.sprite = spriteNPC;
            retratoNPCImagen.color = !hablaArtur ? Color.white : new Color(0.48f, 0.52f, 0.58f, 0.88f);
            marcoRetratoNPC.transform.localScale = !hablaArtur ? new Vector3(1.03f, 1.03f, 1f) : new Vector3(0.96f, 0.96f, 1f);
        }
        else
        {
            marcoRetratoNPC.SetActive(false);
        }
    }

    public static Sprite CargarRetratoArchivo(string nombreArchivoSinExt)
    {
        if (string.IsNullOrEmpty(nombreArchivoSinExt))
            return null;

        if (cacheRetratosExternos.TryGetValue(nombreArchivoSinExt, out Sprite existente) && existente != null)
            return existente;

        Texture2D tex = null;
        string rutaStream = Path.Combine(Application.streamingAssetsPath, "Portraits/" + nombreArchivoSinExt + ".png");
        if (File.Exists(rutaStream))
        {
            byte[] bytes = File.ReadAllBytes(rutaStream);
            tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!tex.LoadImage(bytes))
                tex = null;
        }
        if (tex == null)
        {
            string rutaRes = Path.Combine(Application.dataPath, "Resources/Portraits/" + nombreArchivoSinExt + ".png");
            if (File.Exists(rutaRes))
            {
                byte[] bytes = File.ReadAllBytes(rutaRes);
                tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!tex.LoadImage(bytes))
                    tex = null;
            }
        }
        if (tex == null)
            tex = Resources.Load<Texture2D>("Portraits/" + nombreArchivoSinExt);

        if (tex == null)
            return null;

        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        cacheRetratosExternos[nombreArchivoSinExt] = sp;
        return sp;
    }

    private static Sprite ObtenerRetratoNPCPorNombre(string interlocutor, DialogueLine linea)
    {
        string quien = (!string.IsNullOrEmpty(interlocutor) ? interlocutor : "") + " " + (linea.personaje ?? "");
        if (quien.Contains("Cuervo"))
            return CargarRetratoArchivo("Cuervo");
        if (quien.Contains("Valeria"))
            return CargarRetratoArchivo("Valeria");
        if (quien.Contains("Elena") || quien.Contains("Vega"))
            return CargarRetratoArchivo("ElenaVega");
        if (quien.Contains("Kael"))
        {
            Sprite real = CargarRetratoArchivo("DrKael");
            if (real != null)
                return real;
            string txt = linea.texto ?? "";
            bool kaelAcorralado = txt.Contains("Salazar") || txt.Contains("Víbora") || txt.Contains("Casino") ||
                                  txt.Contains("juro") || txt.Contains("piedad") || txt.Contains("Mila");
            return ObtenerRetratoDrKael(kaelAcorralado);
        }
        if (quien.Contains("Salazar") || quien.Contains("Víbora"))
            return CargarRetratoArchivo("Salazar");
        if (quien.Contains("Krov"))
            return CargarRetratoArchivo("Krov");
        return null;
    }

    // Retrato Neo-Noir ilustrado proceduralmente del Dr. Viktor Kael (cirujano forense clandestino):
    // - Frio/Calculador: lentes quirúrgicos redondos reflejando luz cian fría, ceño severo, bata blanca con manchas de sangre y estetoscopio.
    // - Acorralado/Aterrado: ojos abiertos detrás de los cristales, gota de sudor frío en la sien y expresión tensa ante Artur.
    private static Sprite ObtenerRetratoDrKael(bool expresionAcorralado)
    {
        if (!expresionAcorralado && cacheKaelCalculador != null)
            return cacheKaelCalculador;
        if (expresionAcorralado && cacheKaelAterrado != null)
            return cacheKaelAterrado;

        const int w = 112;
        const int h = 140;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

        Color fondoOsc = new Color(0.05f, 0.09f, 0.12f, 1f);
        Color luzQuirurgica = new Color(0.12f, 0.30f, 0.36f, 1f);
        Color bataClara = new Color(0.84f, 0.89f, 0.92f, 1f);
        Color bataSombra = new Color(0.56f, 0.64f, 0.70f, 1f);
        Color cuelloNegro = new Color(0.10f, 0.13f, 0.17f, 1f);
        Color sangre = new Color(0.66f, 0.10f, 0.13f, 1f);
        Color pielBase = new Color(0.82f, 0.75f, 0.70f, 1f);
        Color pielSombra = new Color(0.58f, 0.50f, 0.48f, 1f);
        Color pielLuzCian = new Color(0.76f, 0.88f, 0.92f, 1f);
        Color peloOsc = new Color(0.18f, 0.21f, 0.26f, 1f);
        Color canas = new Color(0.58f, 0.64f, 0.70f, 1f);
        Color monturaGafas = new Color(0.16f, 0.20f, 0.24f, 1f);
        Color lenteCian = new Color(0.52f, 0.94f, 0.98f, 1f);
        Color brilloBlanco = new Color(0.95f, 1f, 1f, 1f);

        int cx = w / 2;

        // 1. Fondo clínico Neo-Noir con halo frío de lámpara de quirófano
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float dLuz = Vector2.Distance(new Vector2(x, y), new Vector2(cx - 16, h - 22)) / 85f;
                Color cf = Color.Lerp(luzQuirurgica, fondoOsc, Mathf.Clamp01(dLuz));
                if (y % 18 == 0 || x % 22 == 0)
                    cf = Color.Lerp(cf, fondoOsc, 0.30f); // Azulejos tenues al fondo
                tex.SetPixel(x, y, cf);
            }
        }

        // 2. Hombros, bata quirúrgica blanca con salpicaduras de sangre, jersey de cuello alto y estetoscopio (y = 0..54)
        for (int y = 0; y <= 54; y++)
        {
            float anchoHombros = Mathf.Lerp(48f, 20f, y / 54f);
            for (int x = 0; x < w; x++)
            {
                float dx = x - cx;
                if (Mathf.Abs(dx) > anchoHombros)
                    continue;

                // Cuello alto oscuro en V en el centro
                float anchoCuello = Mathf.Lerp(7f, 14f, y / 54f);
                if (Mathf.Abs(dx) <= anchoCuello)
                {
                    tex.SetPixel(x, y, (y % 4 == 0) ? new Color(0.07f, 0.09f, 0.12f, 1f) : cuelloNegro);
                    continue;
                }

                // Solapas y pliegues de la bata médica
                bool solapa = Mathf.Abs(Mathf.Abs(dx) - anchoCuello) <= 4f;
                Color cb = (dx > 8f || solapa) ? bataSombra : bataClara;

                // Tubo metálico del estetoscopio colgando del cuello
                if (Mathf.Abs(Mathf.Abs(dx) - (anchoCuello + 6f)) <= 1.4f && y >= 14 && y <= 48)
                    cb = new Color(0.24f, 0.28f, 0.34f, 1f);
                else if (Mathf.Abs(dx + 20f) <= 3.5f && Mathf.Abs(y - 14f) <= 3.5f)
                    cb = new Color(0.68f, 0.74f, 0.80f, 1f); // Campana del estetoscopio

                // Salpicaduras forenses de sangre en el hombro derecho
                if ((dx > 14f && dx < 28f && y > 10 && y < 26) && (((x * 13 + y * 7) % 17) < 4))
                    cb = sangre;

                tex.SetPixel(x, y, cb);
            }
        }

        // 3. Cuello y mandíbula angulosa de cirujano (y = 46..116)
        for (int y = 46; y <= 116; y++)
        {
            for (int x = cx - 26; x <= cx + 26; x++)
            {
                if (y < 58)
                {
                    if (Mathf.Abs(x - cx) <= 11)
                        tex.SetPixel(x, y, (x > cx + 2) ? pielSombra : pielBase);
                    continue;
                }

                // Contorno facial afilado (pómulos marcados y mentón estrecho)
                float ny = (y - 86f) / 29f;
                float anchoCara = y < 78 ? Mathf.Lerp(11f, 22f, (y - 58f) / 20f) : 22f * Mathf.Sqrt(Mathf.Max(0f, 1f - ny * ny * 0.78f));
                float dx = x - cx;
                if (Mathf.Abs(dx) > anchoCara)
                    continue;

                Color cp = dx < -13f ? pielLuzCian : (dx > 7f ? pielSombra : pielBase);
                // Ojeras hundidas y surcos de los pómulos
                if ((y >= 68 && y <= 76 && Mathf.Abs(Mathf.Abs(dx) - 13f) <= 1.5f) || (y == 81 && Mathf.Abs(dx) >= 5 && Mathf.Abs(dx) <= 14))
                    cp = pielSombra;

                tex.SetPixel(x, y, cp);
            }
        }

        // 4. Cabello oscuro peinado hacia atrás con mechones grises en las sienes (y = 92..126)
        for (int y = 90; y <= 126; y++)
        {
            for (int x = cx - 25; x <= cx + 25; x++)
            {
                float dx = (x - cx) / 24f;
                float dy = (y - 104f) / 21f;
                if (dx * dx + dy * dy > 1f)
                    continue;

                bool soloSienes = (y < 107 && Mathf.Abs(x - cx) < 18);
                if (soloSienes)
                    continue;

                bool esCana = (Mathf.Abs(x - cx) >= 16 && y < 112) || ((x + y) % 9 == 0 && y > 112);
                tex.SetPixel(x, y, esCana ? canas : peloOsc);
            }
        }

        // Cicatriz fina en la ceja izquierda y cejas expresivas
        int yCeja = expresionAcorralado ? 96 : 94;
        for (int dx = -17; dx <= -5; dx++)
        {
            int dy = expresionAcorralado ? ((dx + 17) / 4) : (-(dx + 17) / 6);
            tex.SetPixel(cx + dx, yCeja + dy, peloOsc);
            tex.SetPixel(cx - dx, yCeja + dy, peloOsc);
        }
        // Cicatriz diagonal
        for (int s = 0; s < 7; s++)
            tex.SetPixel(cx - 15 + s / 2, 92 + s, pielSombra);

        // 5. Gafas quirúrgicas redondas con reflejo cian (u ojos abiertos detrás del cristal si está aterrado)
        Vector2 ojoIzq = new Vector2(cx - 10.5f, 86f);
        Vector2 ojoDer = new Vector2(cx + 10.5f, 86f);
        float radioLente = 7.6f;

        for (int y = 76; y <= 96; y++)
        {
            for (int x = cx - 22; x <= cx + 22; x++)
            {
                // Puente nasal y patillas de las gafas
                if (y == 87 && (Mathf.Abs(x - cx) <= 3 || (Mathf.Abs(x - cx) >= 18 && Mathf.Abs(x - cx) <= 21)))
                {
                    tex.SetPixel(x, y, monturaGafas);
                    continue;
                }

                float dI = Vector2.Distance(new Vector2(x, y), ojoIzq);
                float dD = Vector2.Distance(new Vector2(x, y), ojoDer);
                float d = Mathf.Min(dI, dD);
                Vector2 cOjo = dI < dD ? ojoIzq : ojoDer;

                if (d <= radioLente)
                {
                    if (d >= radioLente - 1.3f)
                    {
                        tex.SetPixel(x, y, monturaGafas);
                    }
                    else if (expresionAcorralado)
                    {
                        // Se ven sus ojos abiertos con pupila contraída detrás del cristal azulado
                        Color fondoLente = new Color(0.68f, 0.88f, 0.92f, 1f);
                        float dPupila = Vector2.Distance(new Vector2(x, y), cOjo + new Vector2(-1f, 0f));
                        if (dPupila <= 1.8f)
                            tex.SetPixel(x, y, new Color(0.08f, 0.10f, 0.14f, 1f));
                        else if (dPupila <= 3.6f)
                            tex.SetPixel(x, y, brilloBlanco);
                        else
                            tex.SetPixel(x, y, fondoLente);
                    }
                    else
                    {
                        // Lentes totalmente velados por el reflejo frío de la lámpara de quirófano
                        bool franjaReflejo = ((x - (int)cOjo.x) + (y - (int)cOjo.y) >= 1 && (x - (int)cOjo.x) + (y - (int)cOjo.y) <= 4);
                        tex.SetPixel(x, y, franjaReflejo ? brilloBlanco : lenteCian);
                    }
                }
            }
        }

        // Nariz afilada y boca (apretada fría vs entreabierta temblando + gota de sudor frío)
        for (int ny = 74; ny <= 85; ny++)
            tex.SetPixel(cx + 1, ny, pielSombra);
        tex.SetPixel(cx - 1, 74, pielSombra);

        if (expresionAcorralado)
        {
            // Boca entreabierta de pánico y gota de sudor frío en la sien
            for (int bx = cx - 6; bx <= cx + 6; bx++)
            {
                for (int by = 64; by <= 67; by++)
                {
                    bool bordeBoca = (by == 64 || by == 67 || Mathf.Abs(bx - cx) == 6);
                    tex.SetPixel(bx, by, bordeBoca ? new Color(0.42f, 0.28f, 0.28f, 1f) : new Color(0.16f, 0.08f, 0.10f, 1f));
                }
            }
            // Gota de sudor brillante
            tex.SetPixel(cx - 17, 99, brilloBlanco);
            tex.SetPixel(cx - 17, 98, lenteCian);
            tex.SetPixel(cx - 18, 98, lenteCian);
            tex.SetPixel(cx - 17, 97, lenteCian);
        }
        else
        {
            // Línea severa y fría
            for (int bx = cx - 7; bx <= cx + 7; bx++)
                tex.SetPixel(bx, 66, new Color(0.42f, 0.30f, 0.30f, 1f));
        }

        tex.Apply();
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;

        if (expresionAcorralado)
            cacheKaelAterrado = sp;
        else
            cacheKaelCalculador = sp;

        return sp;
    }

    private void TerminarDialogo()
    {
        EstaEnDialogo = false;
        if (panelDialogo != null)
            panelDialogo.SetActive(false);

        Action callback = onDialogoTerminado;
        onDialogoTerminado = null;
        callback?.Invoke();
    }
}
