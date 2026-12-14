using System.IO;
using UnityEngine;

// Renderizador y animador completo de gestos 2D en la calle y edificios usando la hoja de exploración:
// - Artur: Quieto de calle, Caminar fluido de 4 pasos, Correr/Sprint (Shift), Agacharse a recoger pistas/objetos, y Caminar llevando maletín/pista.
// - Enemigos: Quieto vigilando, Patrullar caminando, Inspeccionar suelo, Caminar armado y Sprint de persecución.
public class WorldCharacterVisual : MonoBehaviour
{
    public enum TipoVisualMundo
    {
        Artur,
        EnemigoLigero,
        EnemigoPesado
    }

    public enum ModoAnimacionEnemigo
    {
        Normal,
        Inspeccionando,
        AlertaArmado,
        PersiguiendoSprint
    }

    private class BancoExploracion
    {
        public Texture2D texturaViva;
        public Sprite[] caminar;               // Fila 0: [0..3]
        public Sprite[] correr;                // Fila 0: [4..6]
        public Sprite[] idle;                  // Fila 0: [7..8]
        public Sprite[] recoger;               // Fila 0: [9..11]
        public Sprite[] sprint;                // Fila 1: primeros frames
        public Sprite[] correrConItem;         // Fila 1: Artur [4..5]
        public Sprite[] caminarArmadoOConItem; // Fila 1: últimos frames
        public Sprite frontIdle, backIdle, leftIdle, rightIdle;
        public Sprite[] frontWalk, backWalk, leftWalk, rightWalk;
    }

    public enum DireccionVista
    {
        Abajo,
        Arriba,
        Derecha,
        Izquierda
    }

    private class Banco4Dir
    {
        public Sprite idleAbajo, idleArriba, idleLado;
        public Sprite[] caminarAbajo;
        public Sprite[] caminarArriba;
        public Sprite[] caminarLado;
    }

    private static BancoExploracion bancoArtur;
    private static BancoExploracion bancoEnemigo1;
    private static BancoExploracion bancoEnemigo2;
    private static Banco4Dir bancoArtur4Dir;
    private static Sprite sombraOvaloCache;

    // Secuencia ping-pong (0->1->2->3->2->1) para que las piernas nunca den un salto brusco al volver del paso 3 al paso 0
    private static readonly int[] CicloSuave4Frames = { 0, 1, 2, 3, 2, 1 };

    [SerializeField] private TipoVisualMundo tipo = TipoVisualMundo.Artur;
    private ModoAnimacionEnemigo modoEnemigo = ModoAnimacionEnemigo.Normal;
    private Transform contenedorSpriteAnimado;
    private SpriteRenderer spritePrincipal;
    private SpriteRenderer spriteSombra;
    private Sprite spriteUnicoJefeNPC;
    private Sprite[] salazarWalk;
    private Sprite salazarIdle;

    private Vector3 ultimaPosicion;
    private float temporizadorAnim;
    private DireccionVista direccionVista = DireccionVista.Abajo;
    private bool mirandoIzquierda;
    private bool enMovimiento;
    private bool controlDirectoMovimiento;
    private bool haciendoSprint;

    private float tiempoRestanteRecoger = 0f;
    private float duracionTotalRecoger = 0.62f;
    private float tiempoRestanteLlevandoPista = 0f;

    public bool EstaRecogiendoObjeto => tiempoRestanteRecoger > 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimpiarCachesAlIniciar()
    {
        bancoArtur = null;
        bancoEnemigo1 = null;
        bancoEnemigo2 = null;
        bancoArtur4Dir = null;
        sombraOvaloCache = null;
    }

    private void Awake()
    {
        // Inicializar automáticamente aunque el componente ya estuviera guardado en la escena Main.unity
        string n = gameObject.name;
        if (n == "Artur")
            tipo = TipoVisualMundo.Artur;
        else if (n.Contains("Elite") || n.Contains("Seguridad") || n.Contains("Defensivo") || n.Contains("Jefe"))
            tipo = TipoVisualMundo.EnemigoPesado;
        else
            tipo = TipoVisualMundo.EnemigoLigero;

        Configurar(tipo, n == "Artur" ? 12 : 11);
    }

    public void Configurar(TipoVisualMundo tipoPersonaje, int ordenBase = 11)
    {
        tipo = tipoPersonaje;
        AsegurarBancosCargados();

        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        // Ocultar cualquier SpriteRenderer viejo en la raíz y usar un hijo dedicado para aplicar cadencia suave de paso (bobbing/inclinación)
        SpriteRenderer srRaiz = GetComponent<SpriteRenderer>();
        if (srRaiz != null)
        {
            srRaiz.sprite = null;
            srRaiz.enabled = false;
        }

        Transform hijoVis = transform.Find("Cuerpo_Animado_2D");
        if (hijoVis == null)
        {
            GameObject goVis = new GameObject("Cuerpo_Animado_2D");
            goVis.transform.SetParent(transform, false);
            hijoVis = goVis.transform;
        }
        contenedorSpriteAnimado = hijoVis;
        contenedorSpriteAnimado.localPosition = Vector3.zero;
        contenedorSpriteAnimado.localRotation = Quaternion.identity;
        contenedorSpriteAnimado.localScale = Vector3.one;

        spritePrincipal = contenedorSpriteAnimado.GetComponent<SpriteRenderer>();
        if (spritePrincipal == null)
            spritePrincipal = contenedorSpriteAnimado.gameObject.AddComponent<SpriteRenderer>();

        spritePrincipal.enabled = true;
        spritePrincipal.sortingOrder = ordenBase;
        spritePrincipal.color = Color.white;

        Transform sombraExistente = transform.Find("Sombra_Suelo_2D");
        if (sombraExistente == null)
        {
            GameObject objSombra = new GameObject("Sombra_Suelo_2D");
            objSombra.transform.SetParent(transform, false);
            objSombra.transform.localPosition = new Vector3(0f, -0.26f, 0f);
            objSombra.transform.localScale = new Vector3(1.15f, 0.42f, 1f);
            spriteSombra = objSombra.AddComponent<SpriteRenderer>();
            spriteSombra.sprite = ObtenerSpriteSombra();
            spriteSombra.color = new Color(0f, 0f, 0f, 0.50f);
            spriteSombra.sortingOrder = ordenBase - 2;
        }
        else
        {
            spriteSombra = sombraExistente.GetComponent<SpriteRenderer>();
        }

        ultimaPosicion = transform.position;
        ActualizarFotograma(0f);
    }

    // Recibe directamente el estado de movimiento desde WASD o la IA del enemigo (evita tirones entre ticks de FixedUpdate)
    public void ActualizarMovimientoDirecto(bool moviendose, float dirX, float dirY = 0f)
    {
        controlDirectoMovimiento = true;
        enMovimiento = moviendose;
        if (tiempoRestanteRecoger <= 0f && moviendose)
            OrientarDireccion(dirX, dirY);
    }

    public void ReproducirGestoRecoger(Vector3? posicionObjeto = null, float duracionSegundos = 0.62f, bool llevarMaletinDespues = true)
    {
        if (posicionObjeto.HasValue)
        {
            float dx = posicionObjeto.Value.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.05f)
                OrientarHorizontal(dx);
        }

        duracionTotalRecoger = Mathf.Max(0.25f, duracionSegundos);
        tiempoRestanteRecoger = duracionTotalRecoger;
        if (llevarMaletinDespues)
            tiempoRestanteLlevandoPista = duracionTotalRecoger + 4.5f;
    }

    public void EstablecerSprint(bool activo)
    {
        haciendoSprint = activo;
    }

    public void EstablecerModoEnemigo(ModoAnimacionEnemigo nuevoModo)
    {
        modoEnemigo = nuevoModo;
    }

    public static string ObtenerNombreHoja6x2ParaObjeto(string nombreObj)
    {
        if (string.IsNullOrEmpty(nombreObj)) return null;
        if (nombreObj.Contains("Salazar") || nombreObj.Contains("Vibora")) return "Salazar_Grid";
        if (nombreObj.Contains("Krov")) return "Krov_Grid";
        if (nombreObj.StartsWith("Encapuchado")) return "Maton_Capucha_Grid";
        if (nombreObj.StartsWith("Perseguidor") || nombreObj.StartsWith("Maton")) return "Maton_Cuero_Grid";
        if (nombreObj.StartsWith("Guardia"))
        {
            int mod = Mathf.Abs(nombreObj.GetHashCode()) % 3;
            if (mod == 0) return "Maton_Cuero_Grid";
            if (mod == 1) return "Maton_Capucha_Grid";
        }
        return null;
    }

    public void OrientarDireccion(float dirX, float dirY)
    {
        if (dirX < -0.04f)
            mirandoIzquierda = true;
        else if (dirX > 0.04f)
            mirandoIzquierda = false;

        direccionVista = mirandoIzquierda ? DireccionVista.Izquierda : DireccionVista.Derecha;

        if (spritePrincipal != null)
            spritePrincipal.flipX = mirandoIzquierda;
    }

    public void OrientarHorizontal(float dirX)
    {
        OrientarDireccion(dirX, 0f);
    }

    private void LateUpdate()
    {
        if (transform.rotation != Quaternion.identity)
            transform.rotation = Quaternion.identity;

        float dt = Time.deltaTime;

        if (!controlDirectoMovimiento)
        {
            Vector3 delta = transform.position - ultimaPosicion;
            float velocidadEstimada = dt > 0.0001f ? (delta.magnitude / dt) : 0f;
            enMovimiento = velocidadEstimada > 0.12f;
            if (tiempoRestanteRecoger <= 0f && enMovimiento)
                OrientarDireccion(delta.x, delta.y);
        }
        ultimaPosicion = transform.position;

        if (tiempoRestanteRecoger > 0f)
            tiempoRestanteRecoger = Mathf.Max(0f, tiempoRestanteRecoger - dt);

        if (tiempoRestanteLlevandoPista > 0f)
            tiempoRestanteLlevandoPista = Mathf.Max(0f, tiempoRestanteLlevandoPista - dt);

        if (spritePrincipal == null && contenedorSpriteAnimado != null)
            spritePrincipal = contenedorSpriteAnimado.GetComponent<SpriteRenderer>();

        if (spritePrincipal != null)
        {
            spritePrincipal.enabled = true;
            spritePrincipal.flipX = (direccionVista == DireccionVista.Izquierda);
        }

        ActualizarFotograma(dt);
        AplicarCadenciaNaturalDePaso(dt);
    }

    // Cadencia limpia sin bamboleo ni inclinación artificial (los pies de la hoja de sprites ya animan la zancada)
    private void AplicarCadenciaNaturalDePaso(float dt)
    {
        if (contenedorSpriteAnimado == null)
            return;

        contenedorSpriteAnimado.localRotation = Quaternion.identity;
        if (tiempoRestanteRecoger > 0f || !enMovimiento)
        {
            contenedorSpriteAnimado.localPosition = Vector3.Lerp(contenedorSpriteAnimado.localPosition, Vector3.zero, 1f - Mathf.Exp(-14f * dt));
            return;
        }

        float frecPaso = haciendoSprint ? 13f : 9f;
        float reboteY = Mathf.Abs(Mathf.Sin(Time.time * frecPaso)) * (haciendoSprint ? 0.022f : 0.012f);
        contenedorSpriteAnimado.localPosition = new Vector3(0f, reboteY, 0f);
    }

    private static bool BancoEsValido(BancoExploracion b)
    {
        return b != null &&
               b.texturaViva != null &&
               b.idle != null && b.idle.Length > 0 && b.idle[0] != null && b.idle[0].texture != null &&
               b.caminar != null && b.caminar.Length > 0 && b.caminar[0] != null && b.caminar[0].texture != null &&
               b.recoger != null && b.recoger.Length > 0 && b.recoger[0] != null && b.recoger[0].texture != null;
    }

    private void ActualizarFotograma(float dt)
    {
        if (spritePrincipal == null)
            return;

        BancoExploracion b = ObtenerBancoActual();
        if (!BancoEsValido(b))
        {
            bancoArtur = null;
            bancoEnemigo1 = null;
            bancoEnemigo2 = null;
            AsegurarBancosCargados();
            b = ObtenerBancoActual();
            if (!BancoEsValido(b) && tipo != TipoVisualMundo.Artur)
                return;
        }

        // 1. Gesto de agacharse a recoger pista / objeto ([9] -> [10] -> [11])
        if (tiempoRestanteRecoger > 0f && b != null && b.recoger != null && b.recoger.Length > 0)
        {
            float progreso = Mathf.Clamp01(1f - (tiempoRestanteRecoger / duracionTotalRecoger));
            int idxRecoger = Mathf.Clamp(Mathf.FloorToInt(progreso * b.recoger.Length), 0, b.recoger.Length - 1);
            Sprite spRec = b.recoger[idxRecoger];
            if (spRec != null && spRec.texture != null)
                spritePrincipal.sprite = spRec;
            else if (b.idle[0] != null)
                spritePrincipal.sprite = b.idle[0];
            return;
        }

        // Artur usa su hoja lateral original Calle_Artur_Grid (izquierda / derecha con flipX)

        if (b == null)
            return;

        Sprite[] listaActiva = b.idle;
        float fps = 2.6f;

        if (tipo == TipoVisualMundo.Artur)
        {
            bool llevaPista = tiempoRestanteLlevandoPista > 0f;
            if (haciendoSprint && b.sprint != null && b.sprint.Length > 0)
            {
                listaActiva = b.sprint;
                fps = 11.5f;
            }
            else if (enMovimiento)
            {
                if (llevaPista && b.caminarArmadoOConItem != null && b.caminarArmadoOConItem.Length > 0 && b.caminarArmadoOConItem[0] != null)
                {
                    listaActiva = b.caminarArmadoOConItem;
                    fps = 7.6f;
                }
                else
                {
                    listaActiva = b.caminar;
                    fps = 7.6f;
                }
            }
            else
            {
                if (llevaPista && tiempoRestanteLlevandoPista > 3.2f && b.recoger != null && b.recoger.Length >= 3 && b.recoger[b.recoger.Length - 1] != null)
                {
                    spritePrincipal.sprite = b.recoger[b.recoger.Length - 1];
                    return;
                }
                listaActiva = b.idle;
                fps = 2.4f;
            }
        }
        else
        {
            switch (modoEnemigo)
            {
                case ModoAnimacionEnemigo.Inspeccionando:
                    if (!enMovimiento && b.recoger != null && b.recoger.Length > 0)
                    {
                        listaActiva = b.recoger;
                        fps = 3.2f;
                    }
                    else
                    {
                        listaActiva = (b.caminarArmadoOConItem != null && b.caminarArmadoOConItem.Length > 0) ? b.caminarArmadoOConItem : b.caminar;
                        fps = 8.0f;
                    }
                    break;

                case ModoAnimacionEnemigo.AlertaArmado:
                    listaActiva = enMovimiento
                        ? ((b.caminarArmadoOConItem != null && b.caminarArmadoOConItem.Length > 0) ? b.caminarArmadoOConItem : b.correr)
                        : b.idle;
                    fps = enMovimiento ? 9.0f : 3.0f;
                    break;

                case ModoAnimacionEnemigo.PersiguiendoSprint:
                    listaActiva = enMovimiento
                        ? ((b.sprint != null && b.sprint.Length > 0) ? b.sprint : b.correr)
                        : b.idle;
                    fps = enMovimiento ? 12.5f : 3.5f;
                    break;

                default:
                    listaActiva = enMovimiento ? b.caminar : b.idle;
                    fps = enMovimiento ? 8.2f : 2.2f;
                    break;
            }
        }

        if (listaActiva == null || listaActiva.Length == 0)
            return;

        bool usarPingPongSuave = enMovimiento && listaActiva.Length == 4;
        temporizadorAnim += dt * fps;
        int len = usarPingPongSuave ? CicloSuave4Frames.Length : listaActiva.Length;
        int idx = Mathf.FloorToInt(temporizadorAnim) % len;
        if (usarPingPongSuave) { idx = CicloSuave4Frames[idx]; }

        Sprite sp = listaActiva[Mathf.Clamp(idx, 0, listaActiva.Length - 1)];
        if (sp != null && sp.texture != null)
            spritePrincipal.sprite = sp;
    }

    private BancoExploracion ObtenerBancoActual()
    {
        switch (tipo)
        {
            case TipoVisualMundo.Artur: return bancoArtur;
            case TipoVisualMundo.EnemigoPesado: return bancoEnemigo2;
            default: return bancoEnemigo1;
        }
    }

    private static void AsegurarBancosCargados()
    {
        if (!BancoEsValido(bancoArtur))
        {
            Texture2D tex = CargarTexturaCalle("Calle_Artur_Grid", "Calle_Artur_Grid.png");
            if (tex != null)
            {
                bancoArtur = new BancoExploracion
                {
                    texturaViva           = tex,
                    caminar               = RecortarRango(tex, 0, 2, 12, 0, 4, 76f),
                    correr                = RecortarRango(tex, 0, 2, 12, 4, 3, 76f),
                    idle                  = RecortarRango(tex, 0, 2, 12, 7, 2, 76f),
                    recoger               = RecortarRango(tex, 0, 2, 12, 9, 3, 76f),
                    sprint                = RecortarRango(tex, 1, 2, 12, 0, 4, 76f),
                    correrConItem         = RecortarRango(tex, 1, 2, 12, 4, 2, 76f),
                    caminarArmadoOConItem = RecortarRango(tex, 1, 2, 12, 6, 4, 76f)
                };

                Texture2D texUD = CargarTexturaCalle("Artur_UD_Grid", "Artur_UD_Grid.png");
                if (texUD != null)
                {
                    Sprite[] ud0 = RecortarRango(texUD, 0, 2, 7, 0, 7, 155f, 0.035f);
                    Sprite[] ud1 = RecortarRango(texUD, 1, 2, 7, 0, 7, 155f, 0.035f);
                    if (ud0 != null && ud0.Length >= 7 && ud1 != null && ud1.Length >= 7)
                    {
                        bancoArtur.frontIdle = ud0[0];
                        bancoArtur.frontWalk = new Sprite[] { ud0[1], ud0[2], ud0[3], ud0[4], ud0[5], ud0[6] };
                        bancoArtur.backIdle  = ud1[0];
                        bancoArtur.backWalk  = new Sprite[] { ud1[1], ud1[2], ud1[3], ud1[4], ud1[5], ud1[6] };
                    }
                }

                Texture2D texLR = CargarTexturaCalle("Artur_LR_Grid", "Artur_LR_Grid.png");
                if (texLR != null)
                {
                    Sprite[] lr0 = RecortarRango(texLR, 0, 2, 7, 0, 7, 155f, 0.035f);
                    Sprite[] lr1 = RecortarRango(texLR, 1, 2, 7, 0, 7, 155f, 0.035f);
                    if (lr0 != null && lr0.Length >= 7 && lr1 != null && lr1.Length >= 7)
                    {
                        bancoArtur.leftIdle  = lr0[0];
                        bancoArtur.leftWalk  = new Sprite[] { lr0[1], lr0[2], lr0[3], lr0[4], lr0[5], lr0[6] };
                        bancoArtur.rightIdle = lr1[0];
                        bancoArtur.rightWalk = new Sprite[] { lr1[1], lr1[2], lr1[3], lr1[4], lr1[5], lr1[6] };
                    }
                }
            }
        }

        if (!BancoEsValido(bancoEnemigo1))
        {
            Texture2D tex1 = CargarTexturaCalle("Calle_Enemigo1_Grid", "Calle_Enemigo1_Grid.png");
            if (tex1 != null)
            {
                bancoEnemigo1 = new BancoExploracion
                {
                    texturaViva           = tex1,
                    caminar               = RecortarRango(tex1, 0, 2, 12, 0, 4, 76f),
                    correr                = RecortarRango(tex1, 0, 2, 12, 4, 3, 76f),
                    idle                  = RecortarRango(tex1, 0, 2, 12, 7, 2, 76f),
                    recoger               = RecortarRango(tex1, 0, 2, 12, 9, 3, 76f),
                    sprint                = RecortarRango(tex1, 1, 2, 12, 0, 6, 76f),
                    caminarArmadoOConItem = RecortarRango(tex1, 1, 2, 12, 6, 4, 76f)
                };
            }
        }

        if (!BancoEsValido(bancoEnemigo2))
        {
            Texture2D tex2 = CargarTexturaCalle("Calle_Enemigo2_Grid", "Calle_Enemigo2_Grid.png");
            if (tex2 != null)
            {
                bancoEnemigo2 = new BancoExploracion
                {
                    texturaViva           = tex2,
                    caminar               = RecortarRango(tex2, 0, 2, 12, 0, 4, 75f),
                    correr                = RecortarRango(tex2, 0, 2, 12, 4, 3, 75f),
                    idle                  = RecortarRango(tex2, 0, 2, 12, 7, 2, 75f),
                    recoger               = RecortarRango(tex2, 0, 2, 12, 9, 3, 75f),
                    sprint                = RecortarRango(tex2, 1, 2, 12, 0, 5, 75f),
                    caminarArmadoOConItem = RecortarRango(tex2, 1, 2, 12, 5, 5, 75f)
                };
            }
        }
    }

    private static Texture2D CargarTexturaCalle(string recurso, string archivo)
    {
        string[] rutas =
        {
            Path.Combine(Application.streamingAssetsPath, "Sprites/" + archivo),
            Path.Combine(Application.dataPath, "Resources/Sprites/" + archivo)
        };
        foreach (string ruta in rutas)
        {
            if (File.Exists(ruta))
            {
                byte[] bytes = File.ReadAllBytes(ruta);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (tex.LoadImage(bytes))
                {
                    tex.filterMode = FilterMode.Point;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    return tex;
                }
            }
        }

        Texture2D resTex = Resources.Load<Texture2D>("Sprites/" + recurso);
        if (resTex != null)
            resTex.filterMode = FilterMode.Point;
        return resTex;
    }

    private static Sprite CargarSpriteUnicoVertical(string nombreRecurso, float alturaMundo)
    {
        Texture2D tex = CargarTexturaCalle(nombreRecurso, nombreRecurso + ".png");
        if (tex == null)
            return null;

        float ppu = tex.height / Mathf.Max(0.5f, alturaMundo);
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.14f), ppu);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sp;
    }

    private static Sprite[] RecortarRango(Texture2D tex, int filaDesdeArriba, int totalFilas, int totalCols, int colInicio, int cantidad, float pixelsPerUnit, float pivotY = 0.18f)
    {
        int cellW = tex.width / totalCols;
        int cellH = tex.height / totalFilas;
        int y = Mathf.Clamp(tex.height - (filaDesdeArriba + 1) * cellH, 0, tex.height - cellH);
        Sprite[] salida = new Sprite[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            int x = Mathf.Clamp((colInicio + i) * cellW, 0, tex.width - cellW);
            Sprite sp = Sprite.Create(tex, new Rect(x, y, cellW, cellH), new Vector2(0.5f, pivotY), pixelsPerUnit);
            sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
            salida[i] = sp;
        }
        return salida;
    }

    private static Sprite ObtenerSpriteSombra()
    {
        if (sombraOvaloCache != null && sombraOvaloCache.texture != null)
            return sombraOvaloCache;

        const int tam = 32;
        Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
        Vector2 c = new Vector2(tam * 0.5f, tam * 0.5f);
        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c) / (tam * 0.48f);
                float a = Mathf.Clamp01(1f - d * d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        sombraOvaloCache = Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), 32f);
        sombraOvaloCache.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sombraOvaloCache;
    }

    // =========================================================================
    // SPRITES 4 DIRECCIONES DE ARTUR (64x64) CON ZANCADA ALTERNADA DE AMBAS PIERNAS
    // =========================================================================
    private static void AsegurarArtur4Dir()
    {
        if (bancoArtur4Dir != null && bancoArtur4Dir.idleAbajo != null && bancoArtur4Dir.idleAbajo.texture != null)
            return;

        bancoArtur4Dir = new Banco4Dir
        {
            idleAbajo     = CrearSpriteArturDir(DireccionVista.Abajo, 1, false),
            idleArriba    = CrearSpriteArturDir(DireccionVista.Arriba, 1, false),
            idleLado      = CrearSpriteArturDir(DireccionVista.Derecha, 1, false),
            caminarAbajo  = new[]
            {
                CrearSpriteArturDir(DireccionVista.Abajo, 0, true),
                CrearSpriteArturDir(DireccionVista.Abajo, 1, true),
                CrearSpriteArturDir(DireccionVista.Abajo, 2, true),
                CrearSpriteArturDir(DireccionVista.Abajo, 3, true)
            },
            caminarArriba = new[]
            {
                CrearSpriteArturDir(DireccionVista.Arriba, 0, true),
                CrearSpriteArturDir(DireccionVista.Arriba, 1, true),
                CrearSpriteArturDir(DireccionVista.Arriba, 2, true),
                CrearSpriteArturDir(DireccionVista.Arriba, 3, true)
            },
            caminarLado   = new[]
            {
                CrearSpriteArturDir(DireccionVista.Derecha, 0, true),
                CrearSpriteArturDir(DireccionVista.Derecha, 1, true),
                CrearSpriteArturDir(DireccionVista.Derecha, 2, true),
                CrearSpriteArturDir(DireccionVista.Derecha, 3, true)
            }
        };
    }

    private static Sprite CrearSpriteArturDir(DireccionVista dir, int fase, bool caminando)
    {
        const int res = 64;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

        Color[] clear = new Color[res * res];
        tex.SetPixels(clear);

        Color contorno   = new Color(0.05f, 0.05f, 0.08f, 1f);
        Color piel       = new Color(0.85f, 0.66f, 0.52f, 1f);
        Color pielSombra = new Color(0.68f, 0.49f, 0.37f, 1f);
        Color pelo       = new Color(0.14f, 0.10f, 0.09f, 1f);
        Color peloLuz    = new Color(0.24f, 0.17f, 0.14f, 1f);
        Color gabardina  = new Color(0.17f, 0.19f, 0.24f, 1f);
        Color gabarLuz   = new Color(0.26f, 0.29f, 0.36f, 1f);
        Color gabarOsc   = new Color(0.10f, 0.12f, 0.16f, 1f);
        Color camisa     = new Color(0.09f, 0.10f, 0.13f, 1f);
        Color pantalon   = new Color(0.13f, 0.14f, 0.18f, 1f);
        Color pantOsc    = new Color(0.08f, 0.09f, 0.12f, 1f);
        Color bota       = new Color(0.06f, 0.06f, 0.08f, 1f);
        Color suela      = new Color(0.19f, 0.20f, 0.24f, 1f);
        Color hebilla    = new Color(0.62f, 0.54f, 0.34f, 1f);

        int paso = 0; // -1 = pierna izq/delante avanza, +1 = pierna der/atras avanza
        if (caminando)
        {
            if (fase == 0) paso = -1;
            else if (fase == 2) paso = 1;
        }
        int bob = (caminando && (fase == 0 || fase == 2)) ? 1 : 0;

        if (dir == DireccionVista.Abajo || dir == DireccionVista.Arriba)
        {
            bool esFrente = (dir == DireccionVista.Abajo);
            int izqY = paso == -1 ? -2 : (paso == 1 ? 2 : 0);
            int derY = paso == 1 ? -2 : (paso == -1 ? 2 : 0);

            // Piernas y botas (alternando arriba/abajo para simular profundidad de paso)
            PintarRectArtur(tex, 24, 6 + Mathf.Max(0, izqY), 6, 15 - Mathf.Max(0, izqY), paso == -1 ? pantalon : pantOsc, contorno);
            PintarRectArtur(tex, 23, 3 + Mathf.Max(0, izqY), 7, 4, bota, contorno);
            PintarLineaHArtur(tex, 24, 3 + Mathf.Max(0, izqY), 5, suela);

            PintarRectArtur(tex, 34, 6 + Mathf.Max(0, derY), 6, 15 - Mathf.Max(0, derY), paso == 1 ? pantalon : pantOsc, contorno);
            PintarRectArtur(tex, 34, 3 + Mathf.Max(0, derY), 7, 4, bota, contorno);
            PintarLineaHArtur(tex, 35, 3 + Mathf.Max(0, derY), 5, suela);

            // Brazos balanceándose opuestos a las piernas
            int brazoIzqY = 23 + bob + (paso == 1 ? -1 : (paso == -1 ? 1 : 0));
            int brazoDerY = 23 + bob + (paso == -1 ? -1 : (paso == 1 ? 1 : 0));
            PintarRectArtur(tex, 18, brazoIzqY, 5, 16, gabarOsc, contorno);
            PintarRectArtur(tex, 19, brazoIzqY - 2, 3, 3, piel, contorno);
            PintarRectArtur(tex, 41, brazoDerY, 5, 16, gabarOsc, contorno);
            PintarRectArtur(tex, 42, brazoDerY - 2, 3, 3, piel, contorno);

            // Gabardina / Torso
            PintarRectArtur(tex, 22, 16 + bob, 20, 25, gabardina, contorno);
            PintarRectArtur(tex, 23, 18 + bob, 4, 21, gabarLuz, null);
            PintarRectArtur(tex, 37, 18 + bob, 4, 21, gabarOsc, null);

            if (esFrente)
            {
                // Camisa oscura central y cinturón
                PintarRectArtur(tex, 29, 24 + bob, 6, 17, camisa, null);
                PintarRectArtur(tex, 28, 28 + bob, 1, 10, gabarLuz, null);
                PintarRectArtur(tex, 35, 28 + bob, 1, 10, gabarLuz, null);
                PintarRectArtur(tex, 23, 25 + bob, 18, 2, bota, null);
                PintarRectArtur(tex, 31, 25 + bob, 2, 2, hebilla, null);
            }
            else
            {
                // Espalda de gabardina con costura central, cinto trasero y cuello alto
                PintarRectArtur(tex, 23, 25 + bob, 18, 2, gabarOsc, null);
                PintarRectArtur(tex, 31, 17 + bob, 2, 22, gabarOsc, null);
                PintarRectArtur(tex, 26, 39 + bob, 12, 4, gabarLuz, contorno);
            }

            // Cuello y Cabeza
            PintarRectArtur(tex, 29, 41 + bob, 6, 3, pielSombra, null);
            PintarRectArtur(tex, 25, 43 + bob, 14, 14, esFrente ? piel : pelo, contorno);

            if (esFrente)
            {
                // Cabello arriba y patillas + barba + ojos
                PintarRectArtur(tex, 24, 52 + bob, 16, 6, pelo, contorno);
                PintarRectArtur(tex, 26, 55 + bob, 10, 2, peloLuz, null);
                PintarRectArtur(tex, 25, 48 + bob, 2, 5, pelo, null);
                PintarRectArtur(tex, 37, 48 + bob, 2, 5, pelo, null);
                // Barba neo-noir
                PintarRectArtur(tex, 26, 43 + bob, 12, 5, pelo, null);
                PintarRectArtur(tex, 29, 45 + bob, 6, 1, pielSombra, null);
                // Ojos
                PintarRectArtur(tex, 28, 49 + bob, 2, 2, contorno, null);
                PintarRectArtur(tex, 34, 49 + bob, 2, 2, contorno, null);
            }
            else
            {
                // Vista trasera del cabello y nuca
                PintarRectArtur(tex, 24, 44 + bob, 16, 14, pelo, contorno);
                PintarRectArtur(tex, 27, 52 + bob, 10, 3, peloLuz, null);
                PintarRectArtur(tex, 29, 43 + bob, 6, 2, pielSombra, null);
            }
        }
        else
        {
            // VISTA LATERAL (mirando a la Derecha; flipX la voltea a la Izquierda)
            // Zancada alternada REAL de ambas piernas:
            // paso == -1: pierna trasera (osc) adelante, pierna delantera (clara) atrás
            // paso ==  1: pierna delantera (clara) adelante, pierna trasera (osc) atrás
            int xDelante = paso == 1 ? 35 : (paso == -1 ? 24 : 30);
            int xAtras   = paso == -1 ? 35 : (paso == 1 ? 24 : 28);

            // Brazo trasero (oscuro, oscila opuesto a la pierna delantera)
            int xBrazoAtras = paso == 1 ? 24 : (paso == -1 ? 34 : 28);
            PintarRectArtur(tex, xBrazoAtras, 24 + bob, 5, 14, gabarOsc, contorno);
            PintarRectArtur(tex, xBrazoAtras + 1, 22 + bob, 3, 3, pielSombra, contorno);

            // Pierna trasera (más oscura para distinguir claramente que alternan las dos piernas)
            PintarPiernaLateral(tex, xAtras, 4, pantOsc, bota, suela, contorno, paso == -1);

            // Pierna delantera
            PintarPiernaLateral(tex, xDelante, 4, pantalon, bota, suela, contorno, paso == 1);

            // Torso y gabardina de perfil (vuela levemente atrás al caminar)
            int colaGabar = caminando ? 2 : 0;
            PintarRectArtur(tex, 24 - colaGabar, 16 + bob, 15 + colaGabar, 25, gabardina, contorno);
            PintarRectArtur(tex, 35, 22 + bob, 4, 18, camisa, null);
            PintarRectArtur(tex, 25, 20 + bob, 9, 19, gabarLuz, null);
            PintarRectArtur(tex, 24, 25 + bob, 14, 2, bota, null);

            // Brazo delantero (oscila opuesto a la pierna delantera)
            int xBrazoDel = paso == -1 ? 34 : (paso == 1 ? 25 : 29);
            PintarRectArtur(tex, xBrazoDel, 23 + bob, 5, 15, gabarLuz, contorno);
            PintarRectArtur(tex, xBrazoDel + 1, 20 + bob, 3, 3, piel, contorno);

            // Cabeza de perfil mirando a la derecha
            PintarRectArtur(tex, 29, 41 + bob, 5, 3, pielSombra, null);
            PintarRectArtur(tex, 26, 43 + bob, 12, 14, piel, contorno);
            // Nariz
            PintarRectArtur(tex, 38, 48 + bob, 2, 2, piel, contorno);
            // Cabello y barba de perfil
            PintarRectArtur(tex, 24, 48 + bob, 6, 9, pelo, contorno);
            PintarRectArtur(tex, 25, 53 + bob, 14, 5, pelo, contorno);
            PintarRectArtur(tex, 27, 55 + bob, 9, 2, peloLuz, null);
            PintarRectArtur(tex, 28, 43 + bob, 10, 5, pelo, null);
            // Ojo
            PintarRectArtur(tex, 34, 50 + bob, 2, 2, contorno, null);
        }

        tex.Apply();
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.14f), 34f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sp;
    }

    private static void PintarPiernaLateral(Texture2D tex, int x, int y, Color pant, Color bota, Color suela, Color contorno, bool adelantada)
    {
        int altura = adelantada ? 14 : 13;
        PintarRectArtur(tex, x, y + 3, 6, altura, pant, contorno);
        PintarRectArtur(tex, x, y, 8, 4, bota, contorno);
        PintarLineaHArtur(tex, x + 1, y, 6, suela);
    }

    private static void PintarRectArtur(Texture2D tex, int x0, int y0, int w, int h, Color relleno, Color? borde)
    {
        for (int y = y0; y < y0 + h; y++)
        {
            if (y < 0 || y >= tex.height) continue;
            for (int x = x0; x < x0 + w; x++)
            {
                if (x < 0 || x >= tex.width) continue;
                bool esBorde = borde.HasValue && (x == x0 || x == x0 + w - 1 || y == y0 || y == y0 + h - 1);
                tex.SetPixel(x, y, esBorde ? borde.Value : relleno);
            }
        }
    }

    private static void PintarLineaHArtur(Texture2D tex, int x0, int y, int w, Color col)
    {
        if (y < 0 || y >= tex.height) return;
        for (int x = x0; x < x0 + w; x++)
        {
            if (x >= 0 && x < tex.width)
                tex.SetPixel(x, y, col);
        }
    }
}
