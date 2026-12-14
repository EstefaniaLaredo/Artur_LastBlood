using UnityEngine;

// Control de movimiento en 8 direcciones con teclado (WASD / Flechas), rotación hacia la dirección de avance
// y sistema de esquive táctico (Dash con LeftShift) con breve invulnerabilidad para Artur Jones.
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float velocidad = 5.2f;
    [SerializeField] private float velocidadEsquive = 13.5f;
    [SerializeField] private float duracionEsquive = 0.20f;
    [SerializeField] private float enfriamientoEsquive = 0.65f;

    private Rigidbody2D rb;
    private Health salud;
    private Vector2 movimiento;
    private Vector2 ultimaDireccion = Vector2.up;
    private Vector2 direccionEsquive = Vector2.up;
    private float tiempoRestanteEsquive = 0f;
    private float proximoEsquiveDisponible = 0f;
    private float proximoRastro = 0f;

    public Vector2 UltimaDireccion => ultimaDireccion;
    public bool EstaEsquivando => tiempoRestanteEsquive > 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        salud = GetComponent<Health>();
        // Asegurar 5 puntos de vida máximos para Artur (sincronizados con la barra de vida y los botiquines)
        if (salud != null && salud.VidaMaxima < 5)
            salud.Configurar(5);

        // Asegurar componentes de Fase 3 y el sprite 2D de cuerpo completo de Artur en el mundo
        if (GetComponent<PlayerResources>() == null)
            gameObject.AddComponent<PlayerResources>();
        if (GetComponent<PlayerGun>() == null)
            gameObject.AddComponent<PlayerGun>();

        WorldCharacterVisual vis = GetComponent<WorldCharacterVisual>();
        if (vis == null)
            vis = gameObject.AddComponent<WorldCharacterVisual>();
        vis.Configurar(WorldCharacterVisual.TipoVisualMundo.Artur, 12);
    }

    private void Update()
    {
        // Si hay una conversación, un recuerdo de Mila, la pantalla de inicio o pelea 1vs1 activa, detener al personaje
        WorldCharacterVisual visActual = GetComponent<WorldCharacterVisual>();
        if (DialogueUI.EstaEnDialogo || MilaMemoryCutsceneUI.EstaEnRecuerdo || StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || KeypadUI.EstaAbierto)
        {
            movimiento = Vector2.zero;
            tiempoRestanteEsquive = 0f;
            if (visActual != null)
            {
                visActual.EstablecerSprint(false);
                visActual.ActualizarMovimientoDirecto(false, 0f, 0f);
            }
            return;
        }

        // Si Artur se está agachando para recoger una pista del suelo, esperar ese medio segundo antes de volver a caminar
        if (visActual != null && visActual.EstaRecogiendoObjeto)
        {
            movimiento = Vector2.zero;
            visActual.EstablecerSprint(false);
            visActual.ActualizarMovimientoDirecto(false, 0f, 0f);
            return;
        }

        if (tiempoRestanteEsquive > 0f)
        {
            tiempoRestanteEsquive -= Time.deltaTime;
            if (visActual != null)
            {
                visActual.EstablecerSprint(true);
                visActual.ActualizarMovimientoDirecto(true, direccionEsquive.x, direccionEsquive.y);
            }
            if (Time.time >= proximoRastro)
            {
                proximoRastro = Time.time + 0.045f;
                CrearSombraEsquive();
            }
            return;
        }

        if (visActual != null)
            visActual.EstablecerSprint(false);

        movimiento = Vector2.zero;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            movimiento.x -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            movimiento.x += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            movimiento.y -= 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            movimiento.y += 1f;

        movimiento = movimiento.normalized;

        // Si Artur se está moviendo, guardar su dirección de apuntado (8 direcciones) y animar fluidamente sus piernas en cada frame
        bool moviendose = movimiento.sqrMagnitude > 0.001f;
        if (visActual != null)
            visActual.ActualizarMovimientoDirecto(moviendose, movimiento.x, movimiento.y);

        if (moviendose)
        {
            ultimaDireccion = movimiento;
            transform.rotation = Quaternion.identity;
            ProceduralAudioManager.AsegurarInstancia().ReproducirPaso();
        }

        // Esquive rápido con LeftShift o RightShift (invulnerabilidad temporal de 0.24s)
        if ((Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)) && Time.time >= proximoEsquiveDisponible)
        {
            IniciarEsquive();
        }
    }

    private void IniciarEsquive()
    {
        direccionEsquive = movimiento.sqrMagnitude > 0.001f ? movimiento : ultimaDireccion;
        if (direccionEsquive.sqrMagnitude < 0.001f)
            direccionEsquive = Vector2.up;

        tiempoRestanteEsquive = duracionEsquive;
        proximoEsquiveDisponible = Time.time + enfriamientoEsquive;

        if (salud == null)
            salud = GetComponent<Health>();
        if (salud != null)
            salud.ActivarInvulnerabilidadTemporal(duracionEsquive + 0.06f);

        ProceduralAudioManager.AsegurarInstancia().ReproducirWhooshAtaque();
        CrearSombraEsquive();
    }

    private void CrearSombraEsquive()
    {
        SpriteRenderer srActual = GetComponent<SpriteRenderer>();
        if (srActual != null && srActual.sprite != null)
        {
            GameObject rastro = new GameObject("FX_Esquive_Artur");
            rastro.transform.position = transform.position;
            rastro.transform.localScale = transform.localScale;
            SpriteRenderer srRastro = rastro.AddComponent<SpriteRenderer>();
            srRastro.sprite = srActual.sprite;
            srRastro.flipX = srActual.flipX;
            srRastro.color = new Color(0.35f, 0.72f, 1f, 0.42f);
            srRastro.sortingOrder = 10;
            Destroy(rastro, 0.14f);
            return;
        }

        GameObject rastroFallback = new GameObject("FX_Esquive_Artur");
        rastroFallback.transform.position = transform.position;
        SolidSprite sp = rastroFallback.AddComponent<SolidSprite>();
        sp.Configurar(new Color(0.35f, 0.75f, 1f, 0.42f), new Vector2(0.95f, 0.95f), true, 9);
        Destroy(rastroFallback, 0.14f);
    }

    private void FixedUpdate()
    {
        if (DialogueUI.EstaEnDialogo || MilaMemoryCutsceneUI.EstaEnRecuerdo || StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || KeypadUI.EstaAbierto)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        WorldCharacterVisual visFisica = GetComponent<WorldCharacterVisual>();
        if (visFisica != null && visFisica.EstaRecogiendoObjeto)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (tiempoRestanteEsquive > 0f)
        {
            rb.MovePosition(rb.position + direccionEsquive * velocidadEsquive * Time.fixedDeltaTime);
            return;
        }

        rb.MovePosition(rb.position + movimiento * velocidad * Time.fixedDeltaTime);
    }
}
