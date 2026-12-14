using UnityEngine;

// Luz fluorescente rota de estación subterránea que parpadea suavemente sobre un halo radial difuminado.
public class SubwayFlickerLight : MonoBehaviour
{
    [SerializeField] private Color colorBase = new Color(0.45f, 0.90f, 1f, 0.22f);
    [SerializeField] private float semilla = 1.0f;

    private SpriteRenderer renderLuz;

    public void Configurar(Color colorFluorescente, float desfase)
    {
        colorBase = colorFluorescente;
        semilla = desfase;
        renderLuz = GetComponent<SpriteRenderer>();
        if (renderLuz != null)
            renderLuz.color = colorBase;
    }

    private void Awake()
    {
        renderLuz = GetComponent<SpriteRenderer>();
        if (semilla == 0f)
            semilla = Random.Range(0.2f, 50f);
        if (renderLuz != null && colorBase.a <= 0.001f)
            colorBase = renderLuz.color;
    }

    private void Update()
    {
        if (renderLuz == null)
        {
            renderLuz = GetComponent<SpriteRenderer>();
            if (renderLuz == null)
                return;
        }

        if (colorBase.a <= 0.001f)
            colorBase = new Color(0.45f, 0.90f, 1f, 0.20f);

        float t = Time.time + semilla;
        float alfa = colorBase.a * (0.80f + 0.20f * Mathf.Sin(t * 2.8f));

        // Breves cortocircuitos realistas de tubo fluorescente averiado
        float ciclo = (t * 0.85f) % 4.6f;
        if ((ciclo > 1.05f && ciclo < 1.11f) || (ciclo > 1.17f && ciclo < 1.22f))
        {
            alfa *= 0.18f;
        }

        renderLuz.color = new Color(colorBase.r, colorBase.g, colorBase.b, alfa);
    }
}
