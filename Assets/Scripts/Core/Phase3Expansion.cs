using TMPro;
using UnityEngine;

// Expansión en tiempo de ejecución y editor de la Fase 3:
// - Añade el HUD táctico de Sigilo, Pistola 9mm y Botiquines.
// - Añade al Jefe del Almacén ("Jefe_Marcus_Ejecutor") custodiando el depósito y la puerta a la Bóveda Secreta.
// - Construye la 5.ª zona explorable: "Bóveda Clandestina del Muelle" (archivo forense de la Organización)
//   y el "Callejón Forense" en la calle, con 6 nuevas pistas de investigación, cajas de munición 9mm y botiquines.
public class Phase3Expansion : MonoBehaviour
{
    private static readonly Vector2 OffsetBoveda = new Vector2(0f, 120f);

    public static void AsegurarExpansionFase3(Transform root)
    {
        if (root == null)
            return;

        // Asegurar que Artur tenga recursos y pistola 9mm
        PlayerMovement artur = FindAnyObjectByType<PlayerMovement>();
        if (artur != null)
        {
            if (artur.GetComponent<PlayerResources>() == null)
                artur.gameObject.AddComponent<PlayerResources>();
            if (artur.GetComponent<PlayerGun>() == null)
                artur.gameObject.AddComponent<PlayerGun>();
        }

        // Asegurar HUD táctico de Fase 3 en el Canvas
        StealthAndResourceHUD.AsegurarEnCanvas();

        // Si ya se construyó la expansión de Fase 3 en la escena, limpiar la antigua puerta roja si aún existe y salir
        GameObject viejaPuerta = GameObject.Find("Puerta_Almacen_A_Boveda");
        if (viejaPuerta != null)
            Object.DestroyImmediate(viejaPuerta);
        GameObject viejaEtiqueta = GameObject.Find("Label_Puerta_Boveda");
        if (viejaEtiqueta != null)
            Object.DestroyImmediate(viejaEtiqueta);

        if (GameObject.Find("Jefe_Marcus_El_Ejecutor") != null)
            return;

        ConstruirExpansionMundoFase3(root);
    }

    public static void ConstruirExpansionMundoFase3(Transform root)
    {
        // 1. PISTAS Y RECURSOS ADICIONALES EN LA CALLE PRINCIPAL (Callejón Forense)
        Transform calle = root.Find("Escenario_CallePrincipal");
        if (calle != null)
        {
            CrearPista(
                calle,
                "Pista_Callejon_Casquillo",
                new Vector3(-31.5f, -21f, 0f),
                "Casquillos 9mm con marca de la Organización",
                "Tres casquillos percutidos junto a una mancha de sangre seca cerca del bordillo. Son munición subsónica idéntica a la que usaban los ejecutores de Marcus.",
                "Callejón Oeste de la Avenida",
                "Noche del crimen de Mila",
                new Color(0.95f, 0.72f, 0.25f)
            );

            CrearPista(
                calle,
                "Pista_Calle_TelefonoRoto",
                new Vector3(31f, -21f, 0f),
                "Teléfono desechable destrozado",
                "Un móvil prepago pisoteado frente al callejón este. El último mensaje enviado a las 23:40 dice: 'La chica vio los expedientes. Limpiad el despacho de Jones'.",
                "Acera Este del Distrito Central",
                "14 de octubre, 23:40 PM",
                new Color(0.55f, 0.85f, 0.95f)
            );

            CrearRecurso(calle, "Municion_Calle_1", new Vector3(-25f, -33.5f, 0f), ResourcePickup.TipoRecurso.Municion, 8, "Caja de Munición 9mm");
            CrearRecurso(calle, "Botiquin_Calle_1", new Vector3(18f, -33.5f, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Emergencia");

            // Patrulla adicional tipo Perseguidor en el extremo este
            CrearEnemigo(calle, "Perseguidor_Callejon_Este", new Vector3(29f, -27.5f, 0f), 4, 2.35f, 1, new Color(0.75f, 0.22f, 0.16f));
        }

        // 2. PISTAS Y RECURSOS ADICIONALES EN LA OFICINA DE ARTUR
        Transform oficina = root.Find("Edificio_Oficina_Artur");
        if (oficina != null)
        {
            CrearPista(
                oficina,
                "Pista_Oficina_CerraduraForzada",
                new Vector3(-16.2f, 8.2f, 0f),
                "Marcas de ganzúa profesional en recepción",
                "La cerradura interior no fue rota a golpes: usaron una llave maestra de la Organización que solo tenían los capitanes de Marcus.",
                "Recepción de la Oficina de Artur",
                "Noche del 14 de octubre",
                new Color(0.90f, 0.78f, 0.35f)
            );

            CrearRecurso(oficina, "Municion_Oficina_Armero", new Vector3(-8.2f, 18.2f, 0f), ResourcePickup.TipoRecurso.Municion, 8, "Reserva 9mm del Armero de Artur");
            CrearRecurso(oficina, "Botiquin_Oficina_Descanso", new Vector3(-32.2f, 14.5f, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín Médico de Oficina");
        }

        // 3. PISTAS Y RECURSOS ADICIONALES EN EL CLUB NOCTURNO VORTEX
        Transform club = root.Find("Edificio_Club_Nocturno");
        if (club != null)
        {
            float offYClub = club.position.y;
            CrearPista(
                club,
                "Pista_Club_CamaraSeguridad",
                new Vector3(14f, 8.5f + offYClub, 0f),
                "Cinta borrada de cámaras exteriores",
                "Un disco duro oculto bajo la barra del Club Vortex. Alguien borró los minutos exactos en que un sedán negro salió rumbo a la casa de Artur y Mila.",
                "Cabina de Control del Club Vortex",
                "Madrugada del 15 de octubre",
                new Color(0.92f, 0.42f, 0.85f)
            );

            CrearRecurso(club, "Botiquin_Club_Barra", new Vector3(14f, 14.5f + offYClub, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín del Reservado");
            CrearRecurso(club, "Municion_Club_Trasera", new Vector3(34f, 8.5f + offYClub, 0f), ResourcePickup.TipoRecurso.Municion, 8, "Cargador 9mm Confiscado");
        }

        // 4. NUEVA ZONA 5 (FASE 3): BÓVEDA CLANDESTINA DEL MUELLE + JEFE DEL ALMACÉN ("MARCUS, EL EJECUTOR")
        ConstruirBovedaYJefeAlmacen(root);
    }

    private static void ConstruirBovedaYJefeAlmacen(Transform root)
    {
        Transform almacen = root.Find("Edificio_Almacen_Industrial");
        float offYAlm = almacen != null ? almacen.position.y : 40f;
        Transform padreAlmacen = almacen != null ? almacen : root;

        // Recursos tácticos en el Almacén antes del Jefe
        CrearRecurso(padreAlmacen, "Municion_Almacen_Entrada", new Vector3(-8.5f, 5.2f + offYAlm, 0f), ResourcePickup.TipoRecurso.Municion, 8, "Caja de Munición 9mm");
        CrearRecurso(padreAlmacen, "Botiquin_Almacen_Cuervo", new Vector3(10.5f, 12.2f + offYAlm, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Contrabando");

        // Convertir o crear al JEFE DEL ALMACÉN: "Jefe_Marcus_Ejecutor"
        Transform guardiaEliteExistente = padreAlmacen.Find("Guardia_Elite_Deposito");
        GameObject jefeObj;
        if (guardiaEliteExistente != null)
        {
            jefeObj = guardiaEliteExistente.gameObject;
            jefeObj.name = "Jefe_Marcus_El_Ejecutor";
        }
        else
        {
            jefeObj = CrearEnemigo(padreAlmacen, "Jefe_Marcus_El_Ejecutor", new Vector3(2f, 18.5f + offYAlm, 0f), 7, 2.5f, 2, new Color(0.92f, 0.12f, 0.12f));
        }

        EnemySimple compJefe = jefeObj.GetComponent<EnemySimple>();
        if (compJefe != null)
        {
            compJefe.Configurar(7, 2.5f, 2, "Jefe_Marcus_El_Ejecutor");
            compJefe.ConfigurarRecompensaJefe(
                "Orden de Ejecución de Marcus",
                "Al derrotar a Marcus, El Ejecutor, encontraste la orden firmada para registrar el despacho de Artur la noche en que mataron a Mila.",
                "Depósito Central del Almacén"
            );
        }

        CrearEtiquetaMundo(padreAlmacen, "Label_Jefe_Marcus", new Vector2(2f, 19.8f + offYAlm), "★ JEFE: MARCUS, EL EJECUTOR ★", new Color(1f, 0.28f, 0.28f, 0.95f), 3.1f, 14);
    }

    private static EvidenceInteractable CrearPista(
        Transform parent,
        string nombre,
        Vector3 posicion,
        string titulo,
        string descripcion,
        string lugar,
        string fecha,
        Color color)
    {
        GameObject pista = new GameObject(nombre);
        pista.transform.SetParent(parent);
        pista.transform.position = posicion;

        BoxCollider2D collider = pista.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(2f / 1.2f, 1.8f / 0.85f);
        collider.isTrigger = true;

        SolidSprite visual = pista.AddComponent<SolidSprite>();
        visual.Configurar(color, new Vector2(1.2f, 0.85f), false, 5);

        EvidenceInteractable evidencia = pista.AddComponent<EvidenceInteractable>();
        evidencia.ConfigurarCompleto(titulo, descripcion, lugar, fecha);
        return evidencia;
    }

    private static ResourcePickup CrearRecurso(
        Transform parent,
        string nombre,
        Vector3 posicion,
        ResourcePickup.TipoRecurso tipo,
        int cantidad,
        string etiqueta)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = posicion;

        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.5f, 1.5f);
        col.isTrigger = true;

        Color colorVisual = tipo == ResourcePickup.TipoRecurso.Botiquin
            ? new Color(0.22f, 0.88f, 0.42f)
            : new Color(0.95f, 0.72f, 0.20f);

        SolidSprite sp = obj.AddComponent<SolidSprite>();
        sp.Configurar(colorVisual, new Vector2(0.85f, 0.75f), false, 6);

        ResourcePickup pickup = obj.AddComponent<ResourcePickup>();
        pickup.Configurar(tipo, cantidad, etiqueta);
        return pickup;
    }

    private static GameObject CrearEnemigo(Transform parent, string nombre, Vector3 posicion, int vida, float vel, int daño, Color colorVisual)
    {
        GameObject enemigo = new GameObject(nombre);
        enemigo.transform.SetParent(parent);
        enemigo.transform.position = posicion;

        CircleCollider2D collider = enemigo.AddComponent<CircleCollider2D>();
        collider.radius = 0.48f;

        SolidSprite visual = enemigo.AddComponent<SolidSprite>();
        visual.Configurar(colorVisual, new Vector2(1.25f, 1.25f), true, 10);

        EnemySimple enemigoComp = enemigo.AddComponent<EnemySimple>();
        enemigoComp.Configurar(vida, vel, daño, nombre);
        return enemigo;
    }

    private static void CrearMuro(Transform parent, string nombre, Vector2 posicion, Vector2 tamaño)
    {
        GameObject muro = new GameObject(nombre);
        muro.transform.SetParent(parent);
        muro.transform.position = posicion;

        BoxCollider2D collider = muro.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;

        SolidSprite visual = muro.AddComponent<SolidSprite>();
        visual.Configurar(new Color(0.28f, 0.32f, 0.38f), tamaño, false, 1);
    }

    private static void CrearMueble(Transform parent, string nombre, Vector2 posicion, Vector2 tamaño, Color color)
    {
        GameObject mueble = new GameObject(nombre);
        mueble.transform.SetParent(parent);
        mueble.transform.position = posicion;

        BoxCollider2D collider = mueble.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;

        SolidSprite visual = mueble.AddComponent<SolidSprite>();
        visual.Configurar(color, tamaño, false, 2);
    }

    private static void CrearDecor(Transform parent, string nombre, Vector2 posicion, Vector2 tamaño, Color color, int orden, bool circular = false)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        SolidSprite sprite = obj.AddComponent<SolidSprite>();
        sprite.Configurar(color, tamaño, circular, orden);
    }

    private static void CrearEtiquetaMundo(Transform parent, string nombre, Vector2 posicion, string texto, Color color, float fontSize = 3.2f, int sortingOrder = 5)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        TextMeshPro tmp = obj.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;
        tmp.sortingOrder = sortingOrder;
        RectTransform rect = obj.GetComponent<RectTransform>();
        if (rect != null)
            rect.sizeDelta = new Vector2(12f, 2f);
    }
}
