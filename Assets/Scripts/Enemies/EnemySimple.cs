using TMPro;
using UnityEngine;

// Enemigo con máquina de estados finita completa de Fase 3:
// 6 Estados: Patrullar, Sospechar (?), Detectar (!), Perseguir, Atacar y Buscar.
// 4 Tipos: Guardia, Perseguidor, Defensivo y Jefe.
// Incluye cono de visión procedural en tiempo real y neutralización sigilosa por la espalda con la tecla [E].
public class EnemySimple : MonoBehaviour
{
    public enum EstadoEnemigo
    {
        Patrullar,
        Sospechar,
        Detectar,
        Perseguir,
        Atacar,
        Buscar,
        Muerto,
        // Alias compatibles con llamadas previas
        Vigilancia = Patrullar,
        Persecucion = Perseguir,
        Ataque = Atacar
    }

    public enum ClaseEnemigo
    {
        Guardia,
        Perseguidor,
        Defensivo,
        Jefe
    }

    [SerializeField] private float velocidad = 2.4f;
    [SerializeField] private float rangoDeteccion = 6.2f;
    [SerializeField] private float anguloVision = 75f;
    [SerializeField] private float distanciaAtaque = 1.45f;
    [SerializeField] private int vidaInicial = 4;
    [SerializeField] private int dañoAtaque = 1;
    [SerializeField] private float tiempoEntreAtaques = 1.0f;
    [SerializeField] private string tipoEnemigo = "Guardia";
    [SerializeField] private ClaseEnemigo clase = ClaseEnemigo.Guardia;

    private EstadoEnemigo estadoActual = EstadoEnemigo.Patrullar;
    private Transform jugador;
    private Health salud;
    private Rigidbody2D rb;
    private float siguienteAtaque;
    private Vector3 posicionInicial;
    [SerializeField] private Vector2[] puntosRutaPatrulla;
    [SerializeField] private float multiplicadorVelPatrulla = 0.72f;
    private int indicePuntoRuta = 0;
    private float pausaEnPuntoRuta = 0f;
    private Vector2 ultimaPosicionConocidaJugador;
    private Vector2 direccionMirada = Vector2.down;
    private float nivelSospecha = 0f;
    private float temporizadorEstado = 0f;

    // Visuales de sigilo: Cono de visión e indicador flotante (? / !)
    private Transform pivoteConoVision;
    private SpriteRenderer renderConoVision;
    private TextMeshPro textoAlertaFlotante;
    private static Sprite spriteConoCache;

    // Recompensa opcional al derrotar a un Jefe o guardia clave (serializada para persistir en Main.unity)
    [SerializeField] private GameObject objetoDesbloqueadoAlMorir;
    [SerializeField] private DoorTransition puertaDesbloqueadaAlMorir;
    [SerializeField] private string pistaTituloAlMorir;
    [SerializeField] private string pistaDescAlMorir;
    [SerializeField] private string pistaLugarAlMorir;

    public EstadoEnemigo Estado => estadoActual;
    public string Tipo => tipoEnemigo;
    public ClaseEnemigo Clase => clase;
    public bool EsJefe => clase == ClaseEnemigo.Jefe || gameObject.name.Contains("Jefe") || gameObject.name.Contains("Boss");

    private void Awake()
    {
        posicionInicial = transform.position;

        salud = GetComponent<Health>();
        if (salud == null)
            salud = gameObject.AddComponent<Health>();
        salud.Configurar(vidaInicial);

        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        EnemyHealthBar.CrearBarra(gameObject);
        CrearConoVisionEIndicador();
    }

    public void Configurar(int vida, float vel, int daño, string nombreTipo = "Guardia")
    {
        vidaInicial = vida;
        velocidad = vel;
        dañoAtaque = daño;
        tipoEnemigo = nombreTipo;

        if (nombreTipo.Contains("Jefe") || nombreTipo.Contains("Boss") || nombreTipo.Contains("Marcus") || nombreTipo.Contains("Salazar") || nombreTipo.Contains("Vibora"))
        {
            clase = ClaseEnemigo.Jefe;
            rangoDeteccion = 7.4f;
            anguloVision = 98f;
        }
        else if (nombreTipo.Contains("Perseguidor") || nombreTipo.Contains("Maton") || nombreTipo.Contains("Encapuchado"))
        {
            clase = ClaseEnemigo.Perseguidor;
            rangoDeteccion = 6.8f;
            anguloVision = 82f;
        }
        else if (nombreTipo.Contains("Defensivo") || nombreTipo.Contains("Elite") || nombreTipo.Contains("Seguridad") || nombreTipo.Contains("Trajeado"))
        {
            clase = ClaseEnemigo.Defensivo;
            rangoDeteccion = 6.2f;
            anguloVision = 76f;
        }
        else
        {
            clase = ClaseEnemigo.Guardia;
            rangoDeteccion = 5.6f;
            anguloVision = 68f;
        }

        if (salud == null)
            salud = GetComponent<Health>();
        if (salud != null)
            salud.Configurar(vidaInicial);
    }

    public void ConfigurarRecompensaJefe(
        string tituloPista,
        string descripcionPista,
        string lugarPista,
        DoorTransition puertaADesbloquear = null,
        GameObject objetoAActivar = null)
    {
        pistaTituloAlMorir = tituloPista;
        pistaDescAlMorir = descripcionPista;
        pistaLugarAlMorir = lugarPista;
        puertaDesbloqueadaAlMorir = puertaADesbloquear;
        objetoDesbloqueadoAlMorir = objetoAActivar;
    }

    private void CrearConoVisionEIndicador()
    {
        if (spriteConoCache == null)
            spriteConoCache = GenerarSpriteConoVision();

        GameObject conoObj = new GameObject("Cono_Vision_Sigilo");
        conoObj.transform.SetParent(transform, false);
        conoObj.transform.localPosition = new Vector3(0f, -0.15f, 0f);
        conoObj.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
        conoObj.transform.localScale = new Vector3(rangoDeteccion * 0.95f, rangoDeteccion * 1.05f, 1f);
        pivoteConoVision = conoObj.transform;

        renderConoVision = conoObj.AddComponent<SpriteRenderer>();
        renderConoVision.sprite = spriteConoCache;
        renderConoVision.sortingOrder = -2;
        renderConoVision.color = new Color(0.25f, 0.78f, 0.95f, 0.16f);

        GameObject indObj = new GameObject("Indicador_Sigilo");
        indObj.transform.SetParent(transform, false);
        indObj.transform.localPosition = new Vector3(0f, 1.88f, 0f);
        textoAlertaFlotante = indObj.AddComponent<TextMeshPro>();
        textoAlertaFlotante.text = "";
        textoAlertaFlotante.fontSize = 4.2f;
        textoAlertaFlotante.fontStyle = FontStyles.Bold;
        textoAlertaFlotante.alignment = TextAlignmentOptions.Center;
        textoAlertaFlotante.sortingOrder = 22;
        RectTransform rt = indObj.GetComponent<RectTransform>();
        if (rt != null)
            rt.sizeDelta = new Vector2(3f, 1.5f);
    }

    private static Sprite GenerarSpriteConoVision()
    {
        const int w = 96;
        const int h = 96;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        Vector2 origen = new Vector2(w * 0.5f, 6f);
        float maxDist = h - 10f;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                Vector2 d = new Vector2(x, y) - origen;
                float dist = d.magnitude;
                if (dist < 2f || dist > maxDist || d.y <= 0f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float ang = Mathf.Abs(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg);
                if (ang > 38f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float atenDist = 1f - Mathf.Clamp01(dist / maxDist);
                float atenBorde = 1f - Mathf.Pow(ang / 38f, 3f);
                float alfa = Mathf.Clamp01(atenDist * atenBorde);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.06f), 64f);
    }

    private void Start()
    {
        BuscarJugador();
    }

    private void BuscarJugador()
    {
        PlayerMovement jugadorMov = FindAnyObjectByType<PlayerMovement>();
        if (jugadorMov != null)
            jugador = jugadorMov.transform;
    }

    private void Update()
    {
        if (salud == null || !salud.EstaVivo || estadoActual == EstadoEnemigo.Muerto)
            return;

        if (jugador == null)
        {
            BuscarJugador();
            return;
        }

        if (textoAlertaFlotante != null)
            textoAlertaFlotante.transform.rotation = Quaternion.identity;

        // Si hay diálogo, recuerdo, menú o pelea tipo Tekken activa, el enemigo del mapa se queda quieto
        WorldCharacterVisual visEnem = GetComponent<WorldCharacterVisual>();
        if (DialogueUI.EstaEnDialogo || MilaMemoryCutsceneUI.EstaEnRecuerdo || StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || KeypadUI.EstaAbierto)
        {
            rb.linearVelocity = Vector2.zero;
            if (visEnem != null)
                visEnem.ActualizarMovimientoDirecto(false, 0f);
            return;
        }
        if (visEnem != null)
            visEnem.ActualizarMovimientoDirecto(false, 0f);

        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);
        bool veAlJugador = JugadorEnConoDeVision(distanciaAlJugador);

        // Si ya detectó a Artur (o si choca de frente con él) a distancia de combate cuerpo a cuerpo, abrir Arena Tekken 1vs1
        bool enAlerta = estadoActual == EstadoEnemigo.Detectar || estadoActual == EstadoEnemigo.Perseguir || estadoActual == EstadoEnemigo.Atacar;
        if ((enAlerta && distanciaAlJugador <= 1.65f) || (veAlJugador && distanciaAlJugador <= 1.35f) || distanciaAlJugador <= 0.85f)
        {
            rb.linearVelocity = Vector2.zero;
            TekkenFightManager arena = TekkenFightManager.AsegurarInstancia();
            if (arena != null)
            {
                arena.IniciarCombate(this);
                return;
            }
        }

        switch (estadoActual)
        {
            case EstadoEnemigo.Patrullar:
                ActualizarVisualSigilo(new Color(0.22f, 0.78f, 0.95f, 0.16f), "");
                if (veAlJugador)
                {
                    ultimaPosicionConocidaJugador = jugador.position;
                    nivelSospecha = 0.45f;
                    estadoActual = EstadoEnemigo.Sospechar;
                }
                else
                {
                    EjecutarMovimientoPatrulla();
                }
                break;

            case EstadoEnemigo.Sospechar:
                ActualizarVisualSigilo(new Color(1f, 0.85f, 0.20f, 0.25f), "<color=#FFD54F>?</color>");
                if (veAlJugador)
                {
                    ultimaPosicionConocidaJugador = jugador.position;
                    OrientarHacia(ultimaPosicionConocidaJugador);
                    float velocidadDeteccion = (distanciaAlJugador < 3.2f) ? 2.2f : 1.25f;
                    nivelSospecha += Time.deltaTime * velocidadDeteccion;
                    if (nivelSospecha >= 1f)
                    {
                        temporizadorEstado = 0.25f;
                        estadoActual = EstadoEnemigo.Detectar;
                        ProceduralAudioManager.AsegurarInstancia().ReproducirAlerta();
                    }
                }
                else
                {
                    // Se acerca lentamente hacia donde creyó ver algo
                    MoverHacia(ultimaPosicionConocidaJugador, velocidad * 0.55f);
                    nivelSospecha -= Time.deltaTime * 0.45f;
                    if (nivelSospecha <= 0f)
                    {
                        nivelSospecha = 0f;
                        estadoActual = EstadoEnemigo.Patrullar;
                    }
                }
                break;

            case EstadoEnemigo.Detectar:
                ActualizarVisualSigilo(new Color(1f, 0.22f, 0.22f, 0.32f), "<color=#FF5252>!</color>");
                if (veAlJugador)
                    ultimaPosicionConocidaJugador = jugador.position;
                OrientarHacia(ultimaPosicionConocidaJugador);
                temporizadorEstado -= Time.deltaTime;
                if (temporizadorEstado <= 0f)
                {
                    estadoActual = EstadoEnemigo.Perseguir;
                }
                break;

            case EstadoEnemigo.Perseguir:
                ActualizarVisualSigilo(new Color(1f, 0.18f, 0.18f, 0.30f), "<color=#FF5252>!</color>");
                if (veAlJugador || distanciaAlJugador <= rangoDeteccion * 0.85f)
                {
                    ultimaPosicionConocidaJugador = jugador.position;
                    if (distanciaAlJugador <= distanciaAtaque)
                    {
                        estadoActual = EstadoEnemigo.Atacar;
                    }
                    else
                    {
                        float multPersecucion = (clase == ClaseEnemigo.Perseguidor) ? 1.52f : (clase == ClaseEnemigo.Defensivo ? 1.18f : 1.35f);
                        MoverHacia(jugador.position, velocidad * multPersecucion);
                    }
                }
                else
                {
                    // Perdió de vista a Artur: pasa al estado Buscar en su última posición conocida
                    temporizadorEstado = 3.5f;
                    estadoActual = EstadoEnemigo.Buscar;
                }
                break;

            case EstadoEnemigo.Atacar:
                ActualizarVisualSigilo(new Color(1f, 0.15f, 0.15f, 0.35f), "<color=#FF5252>!!</color>");
                if (distanciaAlJugador > distanciaAtaque * 1.3f)
                {
                    estadoActual = EstadoEnemigo.Perseguir;
                }
                else if (Time.time >= siguienteAtaque)
                {
                    siguienteAtaque = Time.time + tiempoEntreAtaques;
                    EjecutarAtaque();
                }
                break;

            case EstadoEnemigo.Buscar:
                ActualizarVisualSigilo(new Color(1f, 0.65f, 0.18f, 0.24f), "<color=#FFB74D>?</color>");
                if (veAlJugador)
                {
                    ultimaPosicionConocidaJugador = jugador.position;
                    estadoActual = EstadoEnemigo.Perseguir;
                    break;
                }

                temporizadorEstado -= Time.deltaTime;
                if (Vector2.Distance(rb.position, ultimaPosicionConocidaJugador) > 0.35f)
                {
                    MoverHacia(ultimaPosicionConocidaJugador, velocidad * 0.85f);
                }
                else
                {
                    // Otea a ambos lados buscando a Artur (gira el cono de visión manteniendo el cuerpo erguido)
                    float giro = Mathf.Sin(Time.time * 4.2f) * 95f;
                    EstablecerAnguloCono(giro);
                }

                if (temporizadorEstado <= 0f)
                {
                    nivelSospecha = 0f;
                    estadoActual = EstadoEnemigo.Patrullar;
                }
                break;
        }
    }

    public void ConfigurarRutaPatrulla(Vector2[] waypoints, float multVelocidadPatrulla = 0.94f)
    {
        puntosRutaPatrulla = waypoints;
        multiplicadorVelPatrulla = multVelocidadPatrulla;
        indicePuntoRuta = 0;
        pausaEnPuntoRuta = 0f;
    }

    private void EjecutarMovimientoPatrulla()
    {
        // Si tiene una ruta táctica por waypoints (ej. escoltas trajeados y encapuchados del Casino), recorre todo el circuito
        if (puntosRutaPatrulla != null && puntosRutaPatrulla.Length >= 2)
        {
            if (pausaEnPuntoRuta > 0f)
            {
                pausaEnPuntoRuta -= Time.deltaTime;
                return;
            }

            Vector2 objetivo = puntosRutaPatrulla[indicePuntoRuta % puntosRutaPatrulla.Length];
            if (Vector2.Distance(rb.position, objetivo) <= 0.28f)
            {
                indicePuntoRuta = (indicePuntoRuta + 1) % puntosRutaPatrulla.Length;
                pausaEnPuntoRuta = 0.35f;
            }
            else
            {
                MoverHacia(objetivo, velocidad * multiplicadorVelPatrulla);
            }
            return;
        }

        if (clase == ClaseEnemigo.Defensivo || clase == ClaseEnemigo.Jefe)
        {
            // El enemigo defensivo o Jefe mantiene su puesto vigilando un arco de 110 grados
            Vector2 distPuesto = (Vector2)posicionInicial - rb.position;
            if (distPuesto.sqrMagnitude > 0.15f)
            {
                MoverHacia(posicionInicial, velocidad * 0.7f);
            }
            else
            {
                float anguloVigilancia = 180f + Mathf.Sin(Time.time * 1.1f + posicionInicial.x) * 55f;
                EstablecerAnguloCono(anguloVigilancia);
            }
            return;
        }

        // Guardia y Perseguidor: patrulla activa en ronda alrededor de su puesto
        float fase = Time.time * 1.25f + (posicionInicial.x * 0.5f);
        Vector2 destinoPatrulla = (Vector2)posicionInicial + new Vector2(Mathf.Sin(fase) * 2.6f, Mathf.Cos(fase * 0.7f) * 1.4f);
        MoverHacia(destinoPatrulla, velocidad * 0.72f);
    }

    private void EstablecerAnguloCono(float anguloGrados)
    {
        transform.rotation = Quaternion.identity;
        float rad = (anguloGrados + 90f) * Mathf.Deg2Rad;
        direccionMirada = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;
        if (pivoteConoVision != null)
            pivoteConoVision.rotation = Quaternion.Euler(0f, 0f, anguloGrados);

        WorldCharacterVisual vis = GetComponent<WorldCharacterVisual>();
        if (vis != null)
            vis.OrientarHorizontal(direccionMirada.x);
    }

    private void MoverHacia(Vector2 destino, float velMovimiento)
    {
        Vector2 dir = destino - rb.position;
        if (dir.sqrMagnitude > 0.01f)
        {
            Vector2 dirNorm = dir.normalized;
            direccionMirada = dirNorm;
            float angulo = Mathf.Atan2(dirNorm.y, dirNorm.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.identity;
            if (pivoteConoVision != null)
                pivoteConoVision.rotation = Quaternion.Euler(0f, 0f, angulo);
            rb.MovePosition(rb.position + dirNorm * velMovimiento * Time.deltaTime);

            WorldCharacterVisual vis = GetComponent<WorldCharacterVisual>();
            if (vis != null)
                vis.ActualizarMovimientoDirecto(true, dirNorm.x);
        }
    }

    // Si Artur logra evadir/escapar herido de la pelea 1vs1, el enemigo regresa unos segundos a su puesto inicial para no re-atraparlo al instante
    public void ReiniciarTrasEvasion()
    {
        if (estadoActual == EstadoEnemigo.Muerto)
            return;

        transform.position = posicionInicial;
        if (rb != null)
        {
            rb.position = posicionInicial;
            rb.linearVelocity = Vector2.zero;
        }
        nivelSospecha = 0f;
        estadoActual = EstadoEnemigo.Patrullar;
    }

    private void OrientarHacia(Vector2 destino)
    {
        Vector2 dir = destino - rb.position;
        if (dir.sqrMagnitude > 0.001f)
        {
            direccionMirada = dir.normalized;
            float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.identity;
            if (pivoteConoVision != null)
                pivoteConoVision.rotation = Quaternion.Euler(0f, 0f, angulo);

            WorldCharacterVisual vis = GetComponent<WorldCharacterVisual>();
            if (vis != null)
                vis.OrientarHorizontal(direccionMirada.x);
        }
    }

    private bool JugadorEnConoDeVision(float distancia)
    {
        if (jugador == null || distancia > rangoDeteccion)
            return false;

        Vector2 dirAlJugador = ((Vector2)jugador.position - (Vector2)transform.position).normalized;
        Vector2 miradaEnemigo = direccionMirada.sqrMagnitude > 0.001f ? direccionMirada : Vector2.down;
        float angulo = Vector2.Angle(miradaEnemigo, dirAlJugador);

        // Si está dentro del ángulo de visión (o demasiado cerca por delante)
        if (angulo <= anguloVision * 0.5f || (distancia <= 1.55f && angulo <= 105f))
        {
            // Comprobar que no haya un muro sólido tapando la línea de visión
            RaycastHit2D[] hits = Physics2D.LinecastAll(transform.position, jugador.position);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == null || hit.collider.isTrigger)
                    continue;
                if (hit.collider.gameObject == gameObject || hit.collider.transform == jugador)
                    continue;
                if (hit.collider.GetComponent<EnemySimple>() != null)
                    continue;
                // Hay una pared o mueble sólido cubriendo a Artur
                return false;
            }
            return true;
        }
        return false;
    }

    private void ActualizarVisualSigilo(Color colorCono, string simbolo)
    {
        if (renderConoVision != null)
            renderConoVision.color = colorCono;
        if (textoAlertaFlotante != null && textoAlertaFlotante.text != simbolo)
            textoAlertaFlotante.text = simbolo;

        WorldCharacterVisual vis = GetComponent<WorldCharacterVisual>();
        if (vis != null)
        {
            switch (estadoActual)
            {
                case EstadoEnemigo.Sospechar:
                case EstadoEnemigo.Buscar:
                    vis.EstablecerModoEnemigo(WorldCharacterVisual.ModoAnimacionEnemigo.Inspeccionando);
                    break;
                case EstadoEnemigo.Detectar:
                    vis.EstablecerModoEnemigo(WorldCharacterVisual.ModoAnimacionEnemigo.AlertaArmado);
                    break;
                case EstadoEnemigo.Perseguir:
                case EstadoEnemigo.Atacar:
                    vis.EstablecerModoEnemigo(WorldCharacterVisual.ModoAnimacionEnemigo.PersiguiendoSprint);
                    break;
                default:
                    vis.EstablecerModoEnemigo(WorldCharacterVisual.ModoAnimacionEnemigo.Normal);
                    break;
            }
        }
    }

    public void EscucharRuido(Vector2 origenRuido)
    {
        if (estadoActual == EstadoEnemigo.Muerto)
            return;

        ultimaPosicionConocidaJugador = origenRuido;
        if (estadoActual == EstadoEnemigo.Patrullar || estadoActual == EstadoEnemigo.Sospechar)
        {
            temporizadorEstado = 3.5f;
            estadoActual = EstadoEnemigo.Buscar;
        }
    }

    // Llamado por las Cámaras de Seguridad con Cono Láser cuando detectan a Artur en su barrido
    public void AlertarPorCamara(Vector2 posicionIntruso)
    {
        if (salud == null || !salud.EstaVivo || estadoActual == EstadoEnemigo.Muerto)
            return;

        ultimaPosicionConocidaJugador = posicionIntruso;
        nivelSospecha = 1f;
        OrientarHacia(posicionIntruso);
        if (estadoActual != EstadoEnemigo.Atacar)
            estadoActual = EstadoEnemigo.Perseguir;
    }

    // =========================================================================
    // NEUTRALIZACIÓN SIGILOSA POR LA ESPALDA (IInteractable con Tecla E)
    // =========================================================================
    public string ObtenerTextoInteraccion()
    {
        if (EsJefe)
            return "[E] Desafiar a " + tipoEnemigo.Replace("_", " ");
        return "[E] Neutralizar en sigilo (Por la espalda)";
    }

    public bool PuedeInteractuar()
    {
        if (salud == null || !salud.EstaVivo || estadoActual == EstadoEnemigo.Muerto || jugador == null)
            return false;

        // Solo se puede neutralizar en sigilo si el enemigo NO nos ha detectado
        bool noDetectado = estadoActual == EstadoEnemigo.Patrullar ||
                           estadoActual == EstadoEnemigo.Sospechar ||
                           estadoActual == EstadoEnemigo.Buscar;
        if (!noDetectado)
            return false;

        // Comprobar que Artur esté situado detrás o en el flanco ciego del cono de visión del enemigo
        Vector2 dirAlJugador = ((Vector2)jugador.position - (Vector2)transform.position).normalized;
        Vector2 miradaEnemigo = direccionMirada.sqrMagnitude > 0.001f ? direccionMirada : Vector2.down;
        float anguloDesdeMirada = Vector2.Angle(miradaEnemigo, dirAlJugador);
        return anguloDesdeMirada >= 85f;
    }

    public void Interactuar()
    {
        if (!PuedeInteractuar())
            return;

        if (EsJefe)
        {
            // Los Jefes no mueren de un golpe sigiloso, pero reciben daño inicial antes del duelo 1vs1
            salud.RecibirDaño(1, jugador != null ? (Vector2?)jugador.position : null);
            TekkenFightManager arena = TekkenFightManager.AsegurarInstancia();
            if (arena != null)
                arena.IniciarCombate(this);
            return;
        }

        // Derribo silencioso instantáneo sin entrar en pelea ruidosa
        GameStats.DerribosSigilo++;
        ProceduralAudioManager.AsegurarInstancia().ReproducirNeutralizacionSigilo();
        Morir();
    }

    private void EjecutarAtaque()
    {
        if (jugador == null)
            return;

        Health saludJugador = jugador.GetComponent<Health>();
        if (saludJugador != null)
        {
            saludJugador.RecibirDaño(dañoAtaque, transform.position);
        }
    }

    public void RecibirDaño(int daño, Vector2? puntoOrigen = null)
    {
        if (salud != null)
            salud.RecibirDaño(daño, puntoOrigen);

        if (estadoActual != EstadoEnemigo.Muerto)
            estadoActual = EstadoEnemigo.Perseguir;
    }

    public void RecibirDañoPorDisparo(int daño, Vector2 origenDisparo)
    {
        // El enemigo Defensivo amortigua parcialmente disparos frontales con su chaleco pesado
        int dañoFinal = (clase == ClaseEnemigo.Defensivo && daño > 1) ? (daño - 1) : daño;
        ultimaPosicionConocidaJugador = origenDisparo;

        if (salud != null)
            salud.RecibirDaño(dañoFinal, origenDisparo);

        if (salud != null && salud.EstaVivo && estadoActual != EstadoEnemigo.Muerto)
        {
            estadoActual = EstadoEnemigo.Perseguir;
        }
    }

    public void Morir()
    {
        if (estadoActual == EstadoEnemigo.Muerto)
            return;

        estadoActual = EstadoEnemigo.Muerto;
        GameStats.EnemigosDerrotados++;
        if (EsJefe) GameStats.JefesDerrotados++;

        // Respaldo automático si la escena se guardó antes de serializar la recompensa del jefe
        if (string.IsNullOrEmpty(pistaTituloAlMorir))
        {
            if (gameObject.name.Contains("Salazar") || gameObject.name.Contains("Vibora"))
            {
                pistaTituloAlMorir = "Credencial Policial Cifrada (Comisaría Distrito Rojo)";
                pistaDescAlMorir = "Tarjeta magnética de alto rango arrebatada a Salazar 'La Víbora' tras derrotarlo en su suite. Otorga acceso directo desde el Metro hacia la Comisaría del Distrito Rojo.";
                pistaLugarAlMorir = "Suite Imperial — Casino Sangre Real";
            }
            else if (gameObject.name.Contains("Krov"))
            {
                pistaTituloAlMorir = "Expediente de Krov: El Nombre de Viktor Vane";
                pistaDescAlMorir = "Archivo final arrebatado al Comisario Krov en el Matadero Frigorífico que revela el nombre del autor intelectual: Viktor Vane.";
                pistaLugarAlMorir = "El Matadero Frigorífico";
            }
        }

        // Si este enemigo (o Jefe) tenía una recompensa narrativa o puerta bloqueada, entregarla
        if (!string.IsNullOrEmpty(pistaTituloAlMorir))
        {
            EvidenceJournal diario = FindAnyObjectByType<EvidenceJournal>();
            if (diario != null)
            {
                diario.AgregarPista(pistaTituloAlMorir, pistaDescAlMorir, pistaLugarAlMorir, "Esta misma noche");
            }
            Phase2MissionManager mision = FindAnyObjectByType<Phase2MissionManager>();
            if (mision != null)
            {
                mision.NotificarPistaRecogida(pistaTituloAlMorir);
            }
        }

        if (puertaDesbloqueadaAlMorir != null)
            puertaDesbloqueadaAlMorir.Desbloquear();

        if (objetoDesbloqueadoAlMorir != null)
            objetoDesbloqueadoAlMorir.SetActive(true);

        MissionProgression progresionFase1 = FindAnyObjectByType<MissionProgression>();
        if (progresionFase1 != null)
            progresionFase1.NotificarEnemigoDerrotado();

        Phase2MissionManager progresionFase2 = FindAnyObjectByType<Phase2MissionManager>();
        if (progresionFase2 != null)
            progresionFase2.NotificarEnemigoDerrotado();

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);
    }
}
