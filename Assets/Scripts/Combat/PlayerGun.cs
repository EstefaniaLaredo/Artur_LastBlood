using UnityEngine;

// Arma de fuego reglamentaria de Artur (Pistola 9mm con silenciador táctico desgastado).
// Tecla [F] para disparar en la dirección hacia la que mira Artur y tecla [R] para recargar.
// El disparo alerta a los enemigos cercanos en un radio moderado y debilita o elimina guardias a distancia.
public class PlayerGun : MonoBehaviour
{
    [SerializeField] private float cadenciaDisparo = 0.28f;
    [SerializeField] private int dañoBala = 2;
    [SerializeField] private float radioRuidoDisparo = 9.5f;

    private PlayerMovement movimiento;
    private PlayerResources recursos;
    private float proximoDisparo = 0f;

    private void Awake()
    {
        movimiento = GetComponent<PlayerMovement>();
        recursos = GetComponent<PlayerResources>();
        if (recursos == null)
            recursos = gameObject.AddComponent<PlayerResources>();
    }

    private void Update()
    {
        if (DialogueUI.EstaEnDialogo || MilaMemoryCutsceneUI.EstaEnRecuerdo || StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || KeypadUI.EstaAbierto)
            return;

        // Tecla R: Recargar pistola
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (recursos != null)
                recursos.RecargarArma();
            return;
        }

        // Tecla F: Disparar pistola 9mm en la dirección en la que mira Artur
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= proximoDisparo)
        {
            IntentarDisparar();
        }
    }

    private void IntentarDisparar()
    {
        if (recursos == null)
            recursos = GetComponent<PlayerResources>();

        if (recursos != null && !recursos.ConsumirBala())
        {
            // Si el cargador está vacío pero queda reserva, recargar automáticamente
            if (recursos.BalasReserva > 0)
                recursos.RecargarArma();
            return;
        }

        proximoDisparo = Time.time + cadenciaDisparo;
        Vector2 dir = (movimiento != null && movimiento.UltimaDireccion.sqrMagnitude > 0.001f)
            ? movimiento.UltimaDireccion.normalized
            : (Vector2)transform.up;

        Vector3 origenDisparo = transform.position + (Vector3)(dir * 0.65f);

        // Chispazo de cañón (Muzzle Flash doble capa + micro screen-shake)
        GameObject fogonazo = new GameObject("FX_Fogonazo9mm");
        fogonazo.transform.position = origenDisparo;
        SolidSprite spFogonazo = fogonazo.AddComponent<SolidSprite>();
        spFogonazo.Configurar(new Color(1f, 0.72f, 0.20f, 0.85f), new Vector2(0.72f, 0.72f), true, 25);
        GameObject nucleoFlash = new GameObject("FX_Fogonazo9mm_Nucleo");
        nucleoFlash.transform.SetParent(fogonazo.transform, false);
        SolidSprite spNucleo = nucleoFlash.AddComponent<SolidSprite>();
        spNucleo.Configurar(new Color(1f, 0.98f, 0.82f, 1f), new Vector2(0.36f, 0.36f), true, 26);
        Destroy(fogonazo, 0.065f);

        CameraFollow.Sacudir(0.14f, 0.11f);

        // Proyectil físico visible
        GameObject balaObj = new GameObject("Proyectil_9mm");
        balaObj.transform.position = origenDisparo;
        SolidSprite spBala = balaObj.AddComponent<SolidSprite>();
        spBala.Configurar(new Color(1f, 0.92f, 0.45f, 1f), new Vector2(0.16f, 0.46f), false, 24);
        Bullet compBala = balaObj.AddComponent<Bullet>();
        compBala.Inicializar(dir, dañoBala, gameObject);

        ProceduralAudioManager.AsegurarInstancia().ReproducirDisparo();
        AlarmSystemManager.NotificarDisparo(transform.position);

        // Alertar por sonido a enemigos dentro del radio de disparo
        EnemySimple[] enemigos = FindObjectsByType<EnemySimple>();
        foreach (EnemySimple enemigo in enemigos)
        {
            if (enemigo != null && Vector2.Distance(transform.position, enemigo.transform.position) <= radioRuidoDisparo)
            {
                enemigo.EscucharRuido(transform.position);
            }
        }
    }
}
