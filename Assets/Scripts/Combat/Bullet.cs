using UnityEngine;

// Proyectil 9mm disparado por la pistola de Artur en vista cenital (Fase 3).
// Impacta contra muros o enemigos, infligiendo daño táctico a distancia.
public class Bullet : MonoBehaviour
{
    private Vector2 direccion = Vector2.up;
    private float velocidad = 22f;
    private int daño = 2;
    private float tiempoVida = 1.35f;
    private GameObject propietario;

    public void Inicializar(Vector2 dir, int dañoProyectil, GameObject dueño)
    {
        direccion = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector2.up;
        daño = dañoProyectil;
        propietario = dueño;

        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        Destroy(gameObject, tiempoVida);
    }

    private void Update()
    {
        if (DialogueUI.EstaEnDialogo || MilaMemoryCutsceneUI.EstaEnRecuerdo || StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea)
            return;

        Vector2 posActual = transform.position;
        Vector2 posSiguiente = posActual + direccion * velocidad * Time.deltaTime;

        // Comprobar impacto en la trayectoria para que nunca atraviese enemigos ni muros
        RaycastHit2D[] impactos = Physics2D.LinecastAll(posActual, posSiguiente);
        foreach (RaycastHit2D hit in impactos)
        {
            if (hit.collider == null)
                continue;
            if (propietario != null && hit.collider.gameObject == propietario)
                continue;

            EnemySimple enemigo = hit.collider.GetComponent<EnemySimple>();
            if (enemigo != null)
            {
                enemigo.RecibirDañoPorDisparo(daño, posActual);
                CrearChispaImpacto(hit.point, new Color(1f, 0.35f, 0.25f, 0.95f));
                Destroy(gameObject);
                return;
            }

            // Si choca con un muro o mueble sólido (no trigger)
            if (!hit.collider.isTrigger)
            {
                CrearChispaImpacto(hit.point, new Color(1f, 0.85f, 0.35f, 0.9f));
                Destroy(gameObject);
                return;
            }
        }

        transform.position = posSiguiente;
    }

    private void CrearChispaImpacto(Vector2 punto, Color color)
    {
        GameObject chispa = new GameObject("FX_ImpactoBala");
        chispa.transform.position = new Vector3(punto.x, punto.y, 0f);
        SolidSprite sp = chispa.AddComponent<SolidSprite>();
        sp.Configurar(color, new Vector2(0.42f, 0.42f), true, 26);
        Destroy(chispa, 0.09f);
    }
}
