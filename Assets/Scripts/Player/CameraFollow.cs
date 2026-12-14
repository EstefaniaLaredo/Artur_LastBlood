using UnityEngine;

// Cámara ortográfica que sigue a Artur con límites configurables por cada escenario.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform objetivo;
    [SerializeField] private float suavidad = 6f;
    [SerializeField] private Vector2 limitesMinimos = new Vector2(-14f, -8f);
    [SerializeField] private Vector2 limitesMaximos = new Vector2(14f, 8f);
    private Camera camara;
    private float tiempoSacudida = 0f;
    private float duracionSacudida = 0.12f;
    private float intensidadSacudida = 0f;
    private Vector3 ultimoOffsetSacudida = Vector3.zero;

    public static CameraFollow Instancia { get; private set; }

    private void Awake()
    {
        Instancia = this;
        camara = GetComponent<Camera>();
        EnlazarConJugador();
    }

    public static void Sacudir(float intensidad = 0.14f, float duracion = 0.11f)
    {
        CameraFollow cam = Instancia != null ? Instancia : FindAnyObjectByType<CameraFollow>();
        if (cam == null) return;
        cam.intensidadSacudida = Mathf.Max(cam.intensidadSacudida, intensidad);
        cam.duracionSacudida = Mathf.Max(0.04f, duracion);
        cam.tiempoSacudida = cam.duracionSacudida;
    }

    private void Start()
    {
        EnlazarConJugador();
        SeguirInmediatamente();
    }

    private void EnlazarConJugador()
    {
        if (objetivo != null)
            return;

        PlayerMovement jugador = FindFirstObjectByType<PlayerMovement>();
        if (jugador != null)
            objetivo = jugador.transform;
    }

    public void Configurar(Transform nuevoObjetivo, Vector2 minimos, Vector2 maximos)
    {
        objetivo = nuevoObjetivo;
        limitesMinimos = minimos;
        limitesMaximos = maximos;
    }

    public void EstablecerLimites(Vector2 minimos, Vector2 maximos)
    {
        limitesMinimos = minimos;
        limitesMaximos = maximos;
    }

    private void LateUpdate()
    {
        if (objetivo == null)
        {
            EnlazarConJugador();
            if (objetivo == null)
                return;
        }

        Vector3 posicionDeseada = new Vector3(
            objetivo.position.x,
            objetivo.position.y,
            transform.position.z
        );

        if (camara == null)
            camara = GetComponent<Camera>();

        float mitadAlto = camara.orthographicSize;
        float mitadAncho = mitadAlto * camara.aspect;
        float minimoX = limitesMinimos.x + mitadAncho;
        float maximoX = limitesMaximos.x - mitadAncho;
        float minimoY = limitesMinimos.y + mitadAlto;
        float maximoY = limitesMaximos.y - mitadAlto;

        if (minimoX > maximoX)
        {
            minimoX = (limitesMinimos.x + limitesMaximos.x) * .5f;
            maximoX = minimoX;
        }
        if (minimoY > maximoY)
        {
            minimoY = (limitesMinimos.y + limitesMaximos.y) * .5f;
            maximoY = minimoY;
        }

        Vector3 posicionLimitada = new Vector3(
            Mathf.Clamp(posicionDeseada.x, minimoX, maximoX),
            Mathf.Clamp(posicionDeseada.y, minimoY, maximoY),
            posicionDeseada.z);

        Vector3 basePos = transform.position - ultimoOffsetSacudida;
        ultimoOffsetSacudida = Vector3.zero;

        Vector3 nuevaBase = Vector3.Lerp(
            basePos,
            posicionLimitada,
            1f - Mathf.Exp(-suavidad * Time.deltaTime));

        if (float.IsNaN(nuevaBase.x) || float.IsNaN(nuevaBase.y))
            nuevaBase = basePos;

        if (tiempoSacudida > 0f)
        {
            tiempoSacudida = Mathf.Max(0f, tiempoSacudida - Time.deltaTime);
            float factor = duracionSacudida > 0.001f ? (tiempoSacudida / duracionSacudida) : 0f;
            float amp = intensidadSacudida * factor;
            ultimoOffsetSacudida = new Vector3(Random.Range(-amp, amp), Random.Range(-amp, amp), 0f);
            if (tiempoSacudida <= 0f)
                intensidadSacudida = 0f;
        }

        transform.position = nuevaBase + ultimoOffsetSacudida;
    }

    public void SeguirInmediatamente()
    {
        if (objetivo == null)
            return;
        transform.position = new Vector3(objetivo.position.x, objetivo.position.y, transform.position.z);
    }
}
