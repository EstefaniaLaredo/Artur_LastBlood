using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Sistema de clima Neo-Noir para la calle: lluvia diagonal con ParticleSystem, salpicaduras en el asfalto
// y relámpagos ocasionales que iluminan las fachadas y disparan sonido de trueno.
public class StreetWeatherSystem : MonoBehaviour
{
    public static StreetWeatherSystem Instancia { get; private set; }

    private ParticleSystem particulasLluvia;
    private Image imagenRelampago;
    private bool enExterior = true;
    private float temporizadorRelampago = 9f;
    private Transform camaraTransform;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
    }

    private void Start()
    {
        ProceduralAudioManager.AsegurarInstancia();
        Camera cam = Camera.main;
        if (cam != null)
            camaraTransform = cam.transform;

        CrearSistemaParticulasLluvia();
        CrearOverlayRelampago();
        EstablecerExterior(true);
    }

    private void Update()
    {
        if (camaraTransform != null && particulasLluvia != null)
        {
            particulasLluvia.transform.position = new Vector3(
                camaraTransform.position.x + 2.5f,
                camaraTransform.position.y + 8f,
                0f
            );
        }

        if (!enExterior || StartMenuUI.EstaEnMenuInicio || MilaMemoryCutsceneUI.EstaEnRecuerdo || TekkenFightManager.EstaEnPelea)
            return;

        temporizadorRelampago -= Time.deltaTime;
        if (temporizadorRelampago <= 0f)
        {
            temporizadorRelampago = Random.Range(11f, 19f);
            StartCoroutine(DispararRelampago());
        }
    }

    public void EstablecerExterior(bool activoEnCalle)
    {
        enExterior = activoEnCalle;
        if (particulasLluvia != null)
        {
            var emission = particulasLluvia.emission;
            emission.enabled = activoEnCalle;
        }

        ProceduralAudioManager.AsegurarInstancia().AjustarAmbienteExterior(activoEnCalle);
    }

    private void CrearSistemaParticulasLluvia()
    {
        GameObject lluviaObj = new GameObject("Particulas_LluviaNoir");
        lluviaObj.transform.SetParent(transform);

        particulasLluvia = lluviaObj.AddComponent<ParticleSystem>();
        var main = particulasLluvia.main;
        main.loop = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = 0.85f;
        main.startSpeed = 19f;
        main.startSize3D = true;
        main.startSizeX = 0.045f;
        main.startSizeY = 0.75f;
        main.startSizeZ = 1f;
        main.startRotationZ = -0.22f; // Inclinación diagonal de la lluvia
        main.maxParticles = 350;
        main.startColor = new Color(0.68f, 0.80f, 0.96f, 0.42f);

        var emission = particulasLluvia.emission;
        emission.rateOverTime = 160f;

        var shape = particulasLluvia.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(26f, 2f, 1f);

        var vel = particulasLluvia.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-4.2f, -4.2f);
        vel.y = new ParticleSystem.MinMaxCurve(-18f, -18f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        ParticleSystemRenderer renderer = lluviaObj.GetComponent<ParticleSystemRenderer>();
        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            Material mat = new Material(shader);
            Texture2D tex = new Texture2D(4, 16);
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 4; x++)
                    tex.SetPixel(x, y, Color.white);
            tex.Apply();
            mat.mainTexture = tex;
            renderer.material = mat;
        }
        renderer.sortingOrder = 18;
    }

    private void CrearOverlayRelampago()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return;

        GameObject relampagoObj = new GameObject("Efecto_RelampagoCalle", typeof(RectTransform));
        relampagoObj.transform.SetParent(canvas.transform, false);
        relampagoObj.transform.SetAsFirstSibling();

        RectTransform rect = relampagoObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        imagenRelampago = relampagoObj.AddComponent<Image>();
        imagenRelampago.color = new Color(0.82f, 0.90f, 1f, 0f);
        imagenRelampago.raycastTarget = false;
    }

    private IEnumerator DispararRelampago()
    {
        if (imagenRelampago == null)
            yield break;

        // Doble destello corto de relámpago estilo cine negro
        imagenRelampago.color = new Color(0.85f, 0.92f, 1f, 0.28f);
        yield return new WaitForSeconds(0.05f);
        imagenRelampago.color = new Color(0.85f, 0.92f, 1f, 0.04f);
        yield return new WaitForSeconds(0.06f);
        imagenRelampago.color = new Color(0.85f, 0.92f, 1f, 0.18f);

        ProceduralAudioManager.AsegurarInstancia().ReproducirTrueno();

        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(0.18f, 0f, t / 0.35f);
            imagenRelampago.color = new Color(0.85f, 0.92f, 1f, a);
            yield return null;
        }
        imagenRelampago.color = new Color(0.85f, 0.92f, 1f, 0f);
    }
}

