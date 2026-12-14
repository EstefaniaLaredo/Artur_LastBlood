using System;
using System.Collections;
using UnityEngine;

// Sistema de vida con eventos, curación por botiquín, invulnerabilidad temporal durante el esquive,
// parpadeo de daño y empuje por impacto.
public class Health : MonoBehaviour
{
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private int vidaActual;

    public int VidaMaxima => vidaMaxima;
    public int VidaActual => vidaActual;
    public bool EstaVivo => vidaActual > 0;
    public bool EsInvulnerable { get; private set; }

    public event Action<int, int> OnVidaCambiada;
    public event Action OnMuerte;

    private SpriteRenderer spriteRenderer;
    private Color colorOriginal = Color.white;
    private Coroutine corrutinaParpadeo;
    private Coroutine corrutinaInvulnerable;
    private Rigidbody2D rb;

    private void Awake()
    {
        vidaActual = vidaMaxima;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
    }

    public void Configurar(int nuevaVidaMaxima)
    {
        vidaMaxima = nuevaVidaMaxima;
        vidaActual = vidaMaxima;
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
        OnVidaCambiada?.Invoke(vidaActual, vidaMaxima);
    }

    public void RestaurarVidaEspecifica(int nuevaVidaActual)
    {
        vidaActual = Mathf.Clamp(nuevaVidaActual, 0, vidaMaxima);
        OnVidaCambiada?.Invoke(vidaActual, vidaMaxima);
    }

    public void MejorarVidaMaximaPermanente(int nuevaVidaMaxima, bool curarAlMaximo = true)
    {
        if (nuevaVidaMaxima <= vidaMaxima)
        {
            if (curarAlMaximo)
                RestaurarVidaEspecifica(vidaMaxima);
            return;
        }

        int incremento = nuevaVidaMaxima - vidaMaxima;
        vidaMaxima = nuevaVidaMaxima;
        vidaActual = curarAlMaximo ? vidaMaxima : Mathf.Min(vidaMaxima, vidaActual + incremento);
        OnVidaCambiada?.Invoke(vidaActual, vidaMaxima);

        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (corrutinaParpadeo != null)
                StopCoroutine(corrutinaParpadeo);
            corrutinaParpadeo = StartCoroutine(EfectoDestello(new Color(0.40f, 0.95f, 1f)));
        }
    }

    public bool Curar(int cantidad)
    {
        if (!EstaVivo || vidaActual >= vidaMaxima || cantidad <= 0)
            return false;

        vidaActual = Mathf.Min(vidaMaxima, vidaActual + cantidad);
        OnVidaCambiada?.Invoke(vidaActual, vidaMaxima);

        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (corrutinaParpadeo != null)
                StopCoroutine(corrutinaParpadeo);
            corrutinaParpadeo = StartCoroutine(EfectoDestello(new Color(0.35f, 1f, 0.55f)));
        }
        return true;
    }

    public void ActivarInvulnerabilidadTemporal(float segundos)
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (corrutinaInvulnerable != null)
            StopCoroutine(corrutinaInvulnerable);
        corrutinaInvulnerable = StartCoroutine(CorrutinaInvulnerabilidad(segundos));
    }

    private IEnumerator CorrutinaInvulnerabilidad(float segundos)
    {
        EsInvulnerable = true;
        yield return new WaitForSeconds(segundos);
        EsInvulnerable = false;
    }

    public void RecibirDaño(int daño)
    {
        RecibirDaño(daño, null);
    }

    public void RecibirDaño(int daño, Vector2? puntoOrigen)
    {
        if (!EstaVivo || EsInvulnerable)
            return;

        vidaActual = Mathf.Max(0, vidaActual - daño);
        OnVidaCambiada?.Invoke(vidaActual, vidaMaxima);

        // Retroalimentación visual: parpadeo rojo/blanco
        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (corrutinaParpadeo != null)
                StopCoroutine(corrutinaParpadeo);
            corrutinaParpadeo = StartCoroutine(EfectoDestello(new Color(1f, 0.25f, 0.25f)));
        }

        // Empuje (retroceso) si hay un origen definido y un Rigidbody2D
        if (puntoOrigen.HasValue && rb != null)
        {
            Vector2 direccion = ((Vector2)transform.position - puntoOrigen.Value).normalized;
            rb.AddForce(direccion * 4f, ForceMode2D.Impulse);
        }

        if (vidaActual == 0)
        {
            OnMuerte?.Invoke();
            EnemySimple enemigo = GetComponent<EnemySimple>();
            if (enemigo != null)
                enemigo.Morir();
        }
    }

    private IEnumerator EfectoDestello(Color colorDestello)
    {
        if (spriteRenderer == null)
            yield break;

        spriteRenderer.color = colorDestello;
        yield return new WaitForSeconds(0.12f);
        if (spriteRenderer != null)
            spriteRenderer.color = colorOriginal;
    }
}
