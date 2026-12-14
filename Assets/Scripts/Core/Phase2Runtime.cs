using UnityEngine;

// Inicializador de tiempo de ejecución para la Fase 2: enlaza jugador, cámara, clima de lluvia,
// sintetizador de audio procedural, cinemáticas, pantalla de inicio y sellado de muros perimetrales.
public class Phase2Runtime : MonoBehaviour
{
    private void Awake()
    {
        PlayerMovement movimiento = FindAnyObjectByType<PlayerMovement>();
        CameraFollow camara = FindAnyObjectByType<CameraFollow>();

        if (movimiento != null && camara != null)
        {
            // Límites iniciales correspondientes a la Calle Principal de la ciudad (permite ver las fachadas norte)
            camara.Configurar(movimiento.transform, new Vector2(-36f, -38f), new Vector2(36f, -10f));
            camara.SeguirInmediatamente();
        }

        // Asegurar muros de cierre detrás de cada puerta para que nunca se pueda caminar hacia lo negro
        SellarBordesDePuertas();

        // Asegurar sistemas avanzados de atmósfera, audio y UI cinematográfica
        ProceduralAudioManager.AsegurarInstancia();

        if (FindAnyObjectByType<StreetWeatherSystem>() == null)
            gameObject.AddComponent<StreetWeatherSystem>();

        ScreenTransitionUI.AsegurarInstancia();
        MilaMemoryCutsceneUI.AsegurarInstancia();
        TekkenFightManager.AsegurarInstancia();
        CheckpointManager.AsegurarInstancia();
        Phase3Expansion.AsegurarExpansionFase3(transform);
        Act2Stage1Expansion.AsegurarActo2Etapa1(transform);
        Act2Stage2Expansion.AsegurarActo2Etapa2(transform);
        Act2Stage3Expansion.AsegurarActo2Etapa3(transform);
        Act2Stage4Expansion.AsegurarActo2Etapa4(transform);
        Act2Stage5Expansion.AsegurarActo2Etapa5(transform);

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas != null && FindAnyObjectByType<StartMenuUI>(FindObjectsInactive.Include) == null)
        {
            StartMenuUI.CrearEnCanvas(canvas.transform);
        }
    }

    private void Update()
    {
        // Atajo cómodo en el .EXE para alternar Pantalla Completa / Ventana con [F11]
        if (Input.GetKeyDown(KeyCode.F11))
        {
            Screen.fullScreen = !Screen.fullScreen;
        }
    }

    private void SellarBordesDePuertas()
    {
        if (GameObject.Find("Muro_Calle_Norte_Cierre") == null)
            CrearBarrera("Muro_Calle_Norte_Cierre", new Vector2(0f, -14.8f), new Vector2(76f, 0.8f));

        if (GameObject.Find("Muro_Ofi_Sur_Cierre") == null)
            CrearBarrera("Muro_Ofi_Sur_Cierre", new Vector2(-20f, 1.4f), new Vector2(30f, 0.8f));

        Transform almacen = GameObject.Find("Edificio_Almacen_Industrial")?.transform;
        float offsetYAlmacen = almacen != null ? almacen.position.y : 40f;
        if (GameObject.Find("Muro_Alm_Sur_Cierre") == null)
            CrearBarrera("Muro_Alm_Sur_Cierre", new Vector2(2f, 1.4f + offsetYAlmacen), new Vector2(30f, 0.8f));

        Transform club = GameObject.Find("Edificio_Club_Nocturno")?.transform;
        float offsetYClub = club != null ? club.position.y : 80f;
        if (GameObject.Find("Muro_Club_Sur_Cierre") == null)
            CrearBarrera("Muro_Club_Sur_Cierre", new Vector2(24f, 1.4f + offsetYClub), new Vector2(30f, 0.8f));
    }

    private void CrearBarrera(string nombre, Vector2 pos, Vector2 tam)
    {
        GameObject muro = new GameObject(nombre);
        muro.transform.SetParent(transform);
        muro.transform.position = new Vector3(pos.x, pos.y, 0f);
        BoxCollider2D col = muro.AddComponent<BoxCollider2D>();
        col.size = Vector2.one;
        SolidSprite visual = muro.AddComponent<SolidSprite>();
        visual.Configurar(new Color(0.28f, 0.32f, 0.38f), tam, false, 1);
    }
}
