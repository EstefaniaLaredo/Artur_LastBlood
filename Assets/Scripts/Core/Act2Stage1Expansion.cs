using TMPro;
using UnityEngine;

// Expansión automática del ACTO II (Estación de Metro Abandonada — Línea 04):
// 1. Añade en la Acera Sur de la Calle Central la boca subterránea detallada hacia la Estación de Metro,
//    que se desbloquea al recoger "La última carta de Mila" (continuando el juego sin cortarlo).
// 2. Construye la Estación de Metro Abandonada en arte procedural 2.5D de alta nitidez (SubwayPropVisual):
//    andenes embaldosados con línea amarilla/negra de precaución, foso profundo con balasto, traviesas empernadas,
//    rieles 3D y tercer riel electrificado, Vagón de Metro Serie L-04 detallado (ventanas, puertas correderas,
//    cabina blindada, bogies con ruedas y unidades HVAC en el techo), torniquetes, columnas de azulejo,
//    cabinas acristaladas con monitor CRT, luces fluorescentes con halo radial suave, guardias y suministros.
// 3. Incluye las 2 pistas del Consejo de Sangre que permiten deducir la clave real de 4 dígitos (0419)
//    en el Teclado Numérico de la Compuerta Blindada hacia la Clínica Forense.
public class Act2Stage1Expansion : MonoBehaviour
{
    private const string MarcaVersionVisual = "Metro_Visual_V3_HD";
    private static readonly Vector2 OffsetMetro = new Vector2(0f, 175f);

    public static void AsegurarActo2Etapa1(Transform root)
    {
        if (root == null)
            return;

        KeypadUI.AsegurarInstancia();

        GameObject metroExistente = GameObject.Find("Edificio_Estacion_Metro_Acto2");
        if (metroExistente != null)
        {
            // Si ya es la nueva versión visual HD, solo re-enlazar la puerta del Metro con el gestor de misiones
            if (metroExistente.transform.Find(MarcaVersionVisual) != null)
            {
                GameObject puertaExistente = GameObject.Find("Puerta_Calle_A_Metro");
                if (puertaExistente != null)
                {
                    Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
                    if (mm != null)
                        mm.RegistrarPuertaMetro(puertaExistente.GetComponent<DoorTransition>());
                }
                return;
            }

            // Si en Main.unity quedó la versión vieja de bloques planos, reemplazarla en caliente por la versión detallada V2
            LimpiarObjetosViejosMetro(root, metroExistente);
        }

        ConstruirEntradaCalleYEstacionMetro(root);
    }

    private static void LimpiarObjetosViejosMetro(Transform root, GameObject metroViejo)
    {
        DestruirInmediatoOSeguro(metroViejo);

        string[] nombresViejosCalle =
        {
            "Metro_Barandilla_Exterior",
            "Peldaño_Metro_0", "Peldaño_Metro_1", "Peldaño_Metro_2", "Peldaño_Metro_3",
            "Rotulo_Metro_Calle",
            "Texto_Rotulo_Metro",
            "Puerta_Calle_A_Metro",
            "Spawn_Calle_DesdeMetro",
            "Boca_Metro_Calle_HD",
            "Halo_Neon_BocaMetro"
        };

        Transform calle = root.Find("Escenario_CallePrincipal");
        foreach (string n in nombresViejosCalle)
        {
            Transform t = calle != null ? calle.Find(n) : null;
            if (t != null)
                DestruirInmediatoOSeguro(t.gameObject);
            else
            {
                GameObject g = GameObject.Find(n);
                if (g != null)
                    DestruirInmediatoOSeguro(g);
            }
        }
    }

    private static void DestruirInmediatoOSeguro(GameObject go)
    {
        if (go == null) return;
        go.transform.SetParent(null);
        if (Application.isPlaying)
            Destroy(go);
        else
            DestroyImmediate(go);
    }

    private static void ConstruirEntradaCalleYEstacionMetro(Transform root)
    {
        Transform calle = root.Find("Escenario_CallePrincipal");
        Transform padreCalle = calle != null ? calle : root;

        // =====================================================================
        // 1. BOCA DE METRO DETALLADA EN LA ACERA SUR DE LA CALLE CENTRAL (x = -2, y = -36.1)
        // =====================================================================
        CrearPiezaMetro(padreCalle, "Boca_Metro_Calle_HD", SubwayPropVisual.TipoPieza.BocaMetroCalle, new Vector2(-2f, -36.15f), new Vector2(5.2f, 2.5f), -6);
        CrearPiezaMetro(padreCalle, "Halo_Neon_BocaMetro", SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(-2f, -35.2f), new Vector2(6.8f, 4.2f), -5, false, new Color(0.15f, 0.85f, 0.98f, 0.22f));
        CrearDecor(padreCalle, "Rotulo_Metro_Calle", new Vector2(-2f, -34.45f), new Vector2(5.6f, 0.78f), new Color(0.06f, 0.30f, 0.38f), 4);
        CrearEtiquetaMundo(padreCalle, "Texto_Rotulo_Metro", new Vector2(-2f, -34.45f), "[M] METRO LÍNEA 04 — DISTRITO ROJO", new Color(0.68f, 0.97f, 1f), 2.75f, 6);

        // =====================================================================
        // 2. ESCENARIO COMPLETO HD: ESTACIÓN DE METRO ABANDONADA (x: -20..24, y: 179..203)
        // =====================================================================
        GameObject metro = new GameObject("Edificio_Estacion_Metro_Acto2");
        metro.transform.SetParent(root);
        Transform tm = metro.transform;

        GameObject marcadorV2 = new GameObject(MarcaVersionVisual);
        marcadorV2.transform.SetParent(tm);

        // Fondo perimetral oscuro
        CrearDecor(tm, "Suelo_Base_Metro", new Vector2(2f, 16f) + OffsetMetro, new Vector2(45f, 26f), new Color(0.03f, 0.035f, 0.045f), -11);

        // Andén Sur y Andén Norte con baldosas cerámicas y línea amarilla/negra de precaución
        CrearPiezaMetro(tm, "Anden_Sur_HD", SubwayPropVisual.TipoPieza.AndenSur, new Vector2(2f, 8.2f) + OffsetMetro, new Vector2(42.4f, 7.6f), -9);
        CrearPiezaMetro(tm, "Anden_Norte_HD", SubwayPropVisual.TipoPieza.AndenNorte, new Vector2(2f, 23.8f) + OffsetMetro, new Vector2(42.4f, 7.6f), -9);

        // Foso central hundido con grava, manchas de aceite, traviesas empernadas, rieles de acero 3D y Tercer Riel
        CrearPiezaMetro(tm, "Foso_Vias_Ferreas_HD", SubwayPropVisual.TipoPieza.FosoVias, new Vector2(2f, 16f) + OffsetMetro, new Vector2(42.4f, 8.0f), -10);

        // Dos amplias pasarelas industriales de cruce sobre las vías (Oeste x = -11.5 y Este x = 15.5)
        CrearPiezaMetro(tm, "Pasarela_Cruce_Oeste", SubwayPropVisual.TipoPieza.PasarelaCruce, new Vector2(-11.5f, 16f) + OffsetMetro, new Vector2(4.6f, 8.2f), -7);
        CrearPiezaMetro(tm, "Pasarela_Cruce_Este", SubwayPropVisual.TipoPieza.PasarelaCruce, new Vector2(15.5f, 16f) + OffsetMetro, new Vector2(4.6f, 8.2f), -7);

        // EL TREN ABANDONADO (Vagón Serie L-04 en perspectiva 2.5D con ventanas, puertas correderas, cabina, bogies y unidades HVAC)
        CrearPiezaMetro(tm, "Tren_Metro_Linea04_HD", SubwayPropVisual.TipoPieza.VagonTren, new Vector2(2.0f, 16.05f) + OffsetMetro, new Vector2(16.4f, 4.55f), 2, true);

        // Halos suaves de las luces rojas de emergencia del vagón sobre las vías
        CrearPiezaMetro(tm, "Luz_Faro_Tren_Der", SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(10.3f, 15.6f) + OffsetMetro, new Vector2(3.8f, 2.8f), 3, false, new Color(1f, 0.18f, 0.16f, 0.26f));
        CrearPiezaMetro(tm, "Luz_Interior_Tren", SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(0.5f, 15.9f) + OffsetMetro, new Vector2(8.5f, 3.6f), 3, false, new Color(0.95f, 0.24f, 0.18f, 0.14f));

        // Barandillas de hierro forjado transparentes en los bordes abiertos de ambos andenes (dejan ver las vías y el tren detrás)
        CrearPiezaMetro(tm, "Baranda_Sur_Izq", SubwayPropVisual.TipoPieza.BarandillaHierro, new Vector2(-16.5f, 12.15f) + OffsetMetro, new Vector2(5.2f, 0.75f), 1, true);
        CrearPiezaMetro(tm, "Baranda_Sur_Centro", SubwayPropVisual.TipoPieza.BarandillaHierro, new Vector2(2.0f, 12.15f) + OffsetMetro, new Vector2(21.6f, 0.75f), 1, true);
        CrearPiezaMetro(tm, "Baranda_Sur_Der", SubwayPropVisual.TipoPieza.BarandillaHierro, new Vector2(20.5f, 12.15f) + OffsetMetro, new Vector2(5.2f, 0.75f), 1, true);

        CrearPiezaMetro(tm, "Baranda_Norte_Izq", SubwayPropVisual.TipoPieza.BarandillaHierro, new Vector2(-16.5f, 19.85f) + OffsetMetro, new Vector2(5.2f, 0.75f), 1, true);
        CrearPiezaMetro(tm, "Baranda_Norte_Centro", SubwayPropVisual.TipoPieza.BarandillaHierro, new Vector2(2.0f, 19.85f) + OffsetMetro, new Vector2(21.6f, 0.75f), 1, true);
        CrearPiezaMetro(tm, "Baranda_Norte_Der", SubwayPropVisual.TipoPieza.BarandillaHierro, new Vector2(20.5f, 19.85f) + OffsetMetro, new Vector2(5.2f, 0.75f), 1, true);

        // Muros perimetrales revestidos de azulejo subterráneo (con cierre trasero en las puertas norte y sur)
        CrearMuroAzulejo(tm, "Muro_Metro_Norte_Izq", new Vector2(-9.8f, 27.8f) + OffsetMetro, new Vector2(19.6f, 0.85f));
        CrearMuroAzulejo(tm, "Muro_Metro_Norte_Der", new Vector2(13.8f, 27.8f) + OffsetMetro, new Vector2(19.6f, 0.85f));
        CrearMuroAzulejo(tm, "Muro_Metro_Norte_Cierre", new Vector2(2f, 28.65f) + OffsetMetro, new Vector2(43.2f, 0.75f));

        CrearMuroAzulejo(tm, "Muro_Metro_Sur_Izq", new Vector2(-9.5f, 4.2f) + OffsetMetro, new Vector2(20f, 0.85f));
        CrearMuroAzulejo(tm, "Muro_Metro_Sur_Der", new Vector2(13.5f, 4.2f) + OffsetMetro, new Vector2(20f, 0.85f));
        CrearMuroAzulejo(tm, "Muro_Metro_Sur_Cierre", new Vector2(2f, 3.45f) + OffsetMetro, new Vector2(43.2f, 0.75f));

        CrearMuroAzulejo(tm, "Muro_Metro_Oeste", new Vector2(-19.3f, 16f) + OffsetMetro, new Vector2(0.85f, 25f));
        CrearMuroAzulejo(tm, "Muro_Metro_Este", new Vector2(23.3f, 16f) + OffsetMetro, new Vector2(0.85f, 25f));

        // Columnas estructurales de azulejo, torniquetes de acero, bancos, máquina expendedora, mapas luminosos y cabinas CRT
        CrearPiezaMetro(tm, "Columna_Sur_1", SubwayPropVisual.TipoPieza.ColumnaAzulejo, new Vector2(-5.5f, 9.8f) + OffsetMetro, new Vector2(1.25f, 1.55f), 2, true);
        CrearPiezaMetro(tm, "Columna_Sur_2", SubwayPropVisual.TipoPieza.ColumnaAzulejo, new Vector2(9.5f, 9.8f) + OffsetMetro, new Vector2(1.25f, 1.55f), 2, true);
        CrearPiezaMetro(tm, "Columna_Norte_1", SubwayPropVisual.TipoPieza.ColumnaAzulejo, new Vector2(-5.5f, 22.2f) + OffsetMetro, new Vector2(1.25f, 1.55f), 2, true);
        CrearPiezaMetro(tm, "Columna_Norte_2", SubwayPropVisual.TipoPieza.ColumnaAzulejo, new Vector2(9.5f, 22.2f) + OffsetMetro, new Vector2(1.25f, 1.55f), 2, true);

        // Torniquetes flanqueando el vestíbulo de entrada sur (dejando pasillo libre en el centro)
        CrearPiezaMetro(tm, "Torniquetes_Entrada_Izq", SubwayPropVisual.TipoPieza.Torniquetes, new Vector2(-3.2f, 6.2f) + OffsetMetro, new Vector2(3.6f, 0.95f), 2, true);
        CrearPiezaMetro(tm, "Torniquetes_Entrada_Der", SubwayPropVisual.TipoPieza.Torniquetes, new Vector2(7.2f, 6.2f) + OffsetMetro, new Vector2(3.6f, 0.95f), 2, true);

        // Bancos metálicos y máquina expendedora retroiluminada
        CrearPiezaMetro(tm, "Banco_Anden_Sur", SubwayPropVisual.TipoPieza.BancoMetalico, new Vector2(-14.2f, 5.6f) + OffsetMetro, new Vector2(3.4f, 0.95f), 2, true);
        CrearPiezaMetro(tm, "Banco_Anden_Norte", SubwayPropVisual.TipoPieza.BancoMetalico, new Vector2(11.5f, 26.2f) + OffsetMetro, new Vector2(3.4f, 0.95f), 2, true);
        CrearPiezaMetro(tm, "Expendedora_Sur", SubwayPropVisual.TipoPieza.MaquinaExpendedora, new Vector2(-9.5f, 5.4f) + OffsetMetro, new Vector2(1.45f, 1.75f), 2, true);
        CrearPiezaMetro(tm, "Halo_Expendedora", SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(-9.5f, 6.2f) + OffsetMetro, new Vector2(3.8f, 3.2f), -3, false, new Color(0.20f, 0.85f, 0.98f, 0.16f));

        // Paneles de Mapa de Rutas de la Línea 04 en los muros
        CrearPiezaMetro(tm, "Mapa_Luminoso_Sur", SubwayPropVisual.TipoPieza.MapaRutasLuminoso, new Vector2(10.5f, 4.45f) + OffsetMetro, new Vector2(3.2f, 1.05f), 3);
        CrearPiezaMetro(tm, "Mapa_Luminoso_Norte", SubwayPropVisual.TipoPieza.MapaRutasLuminoso, new Vector2(-7.2f, 27.55f) + OffsetMetro, new Vector2(3.2f, 1.05f), 3);

        // Cabina de Tráfico (Sureste) y Cabina de Archivo de Vía (Noroeste) con cristal armado y monitor CRT encendido
        CrearPiezaMetro(tm, "Cabina_Control_Sur_HD", SubwayPropVisual.TipoPieza.CabinaControl, new Vector2(17.2f, 8.6f) + OffsetMetro, new Vector2(4.2f, 2.0f), 2, true);
        CrearPiezaMetro(tm, "Cabina_Archivo_Norte_HD", SubwayPropVisual.TipoPieza.CabinaControl, new Vector2(-15.5f, 25.4f) + OffsetMetro, new Vector2(4.2f, 2.0f), 2, true);

        // 5 Tubos fluorescentes físicos + Halos radiales suaves parpadeantes (cero círculos planos duros)
        CrearLuzFluorescenteRadial(tm, "Luz_Fluorescente_1", new Vector2(-11.5f, 8.6f) + OffsetMetro, new Color(0.38f, 0.88f, 0.98f, 0.24f), 0.4f);
        CrearLuzFluorescenteRadial(tm, "Luz_Fluorescente_2", new Vector2(2.0f, 7.6f) + OffsetMetro, new Color(0.45f, 0.92f, 1.00f, 0.22f), 1.3f);
        CrearLuzFluorescenteRadial(tm, "Luz_Fluorescente_3", new Vector2(16.2f, 8.6f) + OffsetMetro, new Color(1.00f, 0.78f, 0.34f, 0.24f), 2.1f);
        CrearLuzFluorescenteRadial(tm, "Luz_Fluorescente_4", new Vector2(-12.5f, 23.4f) + OffsetMetro, new Color(0.38f, 0.88f, 0.98f, 0.24f), 3.4f);
        SubwayFlickerLight luzAlarmaCompuerta = CrearLuzFluorescenteRadial(tm, "Luz_Fluorescente_5", new Vector2(2.0f, 25.2f) + OffsetMetro, new Color(0.96f, 0.26f, 0.26f, 0.26f), 5.1f);

        CrearEtiquetaMundo(tm, "Label_Estacion_Titulo", new Vector2(2f, 11.15f) + OffsetMetro, "ESTACIÓN CENTRAL — LÍNEA 04", new Color(0.62f, 0.92f, 0.98f, 0.75f), 2.9f);
        CrearEtiquetaMundo(tm, "Label_Cabina_Sur", new Vector2(17.2f, 10.15f) + OffsetMetro, "CABINA DE TRÁFICO", new Color(1f, 0.82f, 0.38f, 0.82f), 2.4f);
        CrearEtiquetaMundo(tm, "Label_Taquilla_Norte", new Vector2(-15.5f, 23.85f) + OffsetMetro, "ARCHIVO DE VÍA", new Color(0.65f, 0.92f, 0.98f, 0.82f), 2.4f);

        // =====================================================================
        // 3. DOS NUEVAS PISTAS SOBRE LOS 3 LÍDERES + ACERTIJO DEL CÓDIGO 0419
        // =====================================================================
        CrearPiezaMetro(tm, "Brillo_Pista_Consejo", SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(17.2f, 6.3f) + OffsetMetro, new Vector2(3.0f, 3.0f), 3, false, new Color(1f, 0.82f, 0.28f, 0.32f));
        CrearPista(
            tm,
            "Pista_Metro_OrganigramaConsejo",
            new Vector3(17.2f, 6.3f + OffsetMetro.y, 0f),
            "Organigrama Cifrado: El Consejo de Sangre",
            "Marcus era solo un ejecutor menor. El Distrito Rojo está controlado por dos capitanes —Salazar 'La Víbora' (Casino Sangre Real) y el Comisario Krov (Policía)— bajo el mando supremo de 'El Patriarca' (nombre tachado). Nota de seguridad: 'La compuerta médica usa los 2 dígitos de esta Línea de Metro seguidos de los 2 dígitos del Sector Quirúrgico'.",
            "Cabina de Tráfico — Estación de Metro",
            "Documento reciente",
            new Color(0.95f, 0.76f, 0.26f)
        );

        CrearPiezaMetro(tm, "Brillo_Pista_BitacoraKael", SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(-15.5f, 22.1f) + OffsetMetro, new Vector2(3.0f, 3.0f), 3, false, new Color(0.42f, 0.90f, 1f, 0.32f));
        CrearPista(
            tm,
            "Pista_Metro_BitacoraKael",
            new Vector3(-15.5f, 22.1f + OffsetMetro.y, 0f),
            "Bitácora Nocturna del Dr. Viktor Kael",
            "Registro manchado de sangre del 14 de octubre (01:15 AM): 'Evacuamos por los túneles de la LÍNEA 04 a dos hombres heridos tras el asalto en casa de Artur Jones. Ingresados de urgencia en el SECTOR 19 (Clínica Forense Clandestina). Mantened bloqueado el teclado de la compuerta norte'.",
            "Archivo Norte — Estación de Metro",
            "Madrugada del 15 de octubre",
            new Color(0.45f, 0.88f, 0.98f)
        );

        // =====================================================================
        // 4. SUMINISTROS Y GUARDIAS PATRULLANDO LOS ANDENES
        // =====================================================================
        CrearRecurso(tm, "Municion_Metro_Taquilla", new Vector3(-16.8f, 9.2f + OffsetMetro.y, 0f), ResourcePickup.TipoRecurso.Municion, 8, "Munición 9mm de Patrulla");
        CrearRecurso(tm, "Botiquin_Metro_AndenNorte", new Vector3(19.2f, 22.6f + OffsetMetro.y, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Emergencia del Metro");

        CrearEnemigo(tm, "Guardia_Metro_AndenSur", new Vector3(9.0f, 7.8f + OffsetMetro.y, 0f), 4, 2.25f, 1, new Color(0.70f, 0.16f, 0.16f));
        CrearEnemigo(tm, "Perseguidor_Metro_Pasarela", new Vector3(-11.5f, 21.5f + OffsetMetro.y, 0f), 4, 2.40f, 1, new Color(0.80f, 0.22f, 0.16f));
        CrearEnemigo(tm, "Defensivo_Metro_Compuerta", new Vector3(3.5f, 23.8f + OffsetMetro.y, 0f), 5, 2.30f, 1, new Color(0.58f, 0.14f, 0.24f));

        // =====================================================================
        // 5. COMPUERTA BLINDADA CON TECLADO NUMÉRICO DE 4 DÍGITOS (CLAVE REAL: 0419)
        // =====================================================================
        GameObject compuertaObj = new GameObject("Compuerta_Blindada_Clinica_Keypad");
        compuertaObj.transform.SetParent(tm);
        compuertaObj.transform.position = new Vector3(2f, 27.3f + OffsetMetro.y, 0f);
        BoxCollider2D colComp = compuertaObj.AddComponent<BoxCollider2D>();
        colComp.size = new Vector2(3.6f, 2.2f);
        colComp.isTrigger = true;
        compuertaObj.AddComponent<SubwayPropVisual>().Configurar(SubwayPropVisual.TipoPieza.CompuertaBlindada, new Vector2(3.4f, 2.1f), 3);

        // Luz LED indicadora junto a la compuerta (textura blanca teñida en rojo -> pasa a verde brillante puro al introducir 0419)
        GameObject ledMundoObj = new GameObject("LED_Compuerta_Clinica");
        ledMundoObj.transform.SetParent(tm);
        ledMundoObj.transform.position = new Vector3(4.15f, 27.35f + OffsetMetro.y, 0f);
        SolidSprite spLed = ledMundoObj.AddComponent<SolidSprite>();
        spLed.Configurar(Color.white, new Vector2(0.45f, 0.45f), true, 6);
        SpriteRenderer srLed = ledMundoObj.GetComponent<SpriteRenderer>();
        if (srLed != null)
            srLed.color = new Color(0.98f, 0.16f, 0.16f, 1f);

        TextMeshPro labelCompuerta = CrearEtiquetaMundo(tm, "Label_Compuerta_Clinica", new Vector2(2f, 28.75f) + OffsetMetro, "[E] TÚNEL A CLÍNICA FORENSE (TECLADO 4 DÍGITOS)", new Color(0.55f, 0.95f, 0.85f, 0.95f), 2.65f);

        KeypadDoorInteractable keypadCompuerta = compuertaObj.AddComponent<KeypadDoorInteractable>();
        keypadCompuerta.Configurar(
            "Compuerta Blindada — Túnel Clínico",
            "Clave electrónica de 4 dígitos — Revisa las pistas del Metro en tu Diario [J]",
            "0419",
            null,
            srLed,
            () =>
            {
                Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
                if (mm != null)
                    mm.NotificarCompuertaForenseDesbloqueada();
            },
            "Compuerta abierta (Código 0419 verificado — Acceso a la Clínica Forense del Dr. Kael desbloqueado)",
            luzAlarmaCompuerta,
            labelCompuerta
        );

        // =====================================================================
        // 6. CONEXIÓN BIDIRECCIONAL CALLE CENTRAL <-> ESTACIÓN DE METRO
        // =====================================================================
        GameObject spawnEnMetro = new GameObject("Spawn_Metro_Entrada");
        spawnEnMetro.transform.SetParent(tm);
        spawnEnMetro.transform.position = new Vector3(2f, 6.5f + OffsetMetro.y, 0f);

        GameObject spawnEnCalleDesdeMetro = new GameObject("Spawn_Calle_DesdeMetro");
        spawnEnCalleDesdeMetro.transform.SetParent(padreCalle);
        spawnEnCalleDesdeMetro.transform.position = new Vector3(-2f, -33.0f, 0f);

        Vector2 camMetroMin = new Vector2(-20f, 3f) + OffsetMetro;
        Vector2 camMetroMax = new Vector2(24f, 29.5f) + OffsetMetro;
        Vector2 camCalleMin = new Vector2(-36f, -38f);
        Vector2 camCalleMax = new Vector2(36f, -10f);

        // Trigger de entrada en la boca de metro de la Calle -> Metro
        GameObject puertaCalleAMetroObj = new GameObject("Puerta_Calle_A_Metro");
        puertaCalleAMetroObj.transform.SetParent(padreCalle);
        puertaCalleAMetroObj.transform.position = new Vector3(-2f, -35.8f, 0f);
        BoxCollider2D colCalleMetro = puertaCalleAMetroObj.AddComponent<BoxCollider2D>();
        colCalleMetro.size = new Vector2(3.8f, 2.2f);
        colCalleMetro.isTrigger = true;
        DoorTransition puertaCalleAMetro = puertaCalleAMetroObj.AddComponent<DoorTransition>();
        puertaCalleAMetro.Configurar(
            "Estación de Metro Abandonada",
            spawnEnMetro.transform,
            LocationID.EstacionMetro,
            camMetroMin,
            camMetroMax,
            true,
            "Reja del Metro sellada. Completa primero la investigación de Mila en tu oficina."
        );

        // Salida en Metro -> Calle Central
        GameObject puertaMetroACalleObj = new GameObject("Puerta_Metro_A_Calle");
        puertaMetroACalleObj.transform.SetParent(tm);
        puertaMetroACalleObj.transform.position = new Vector3(2f, 4.65f + OffsetMetro.y, 0f);
        BoxCollider2D colMetroCalle = puertaMetroACalleObj.AddComponent<BoxCollider2D>();
        colMetroCalle.size = new Vector2(2.6f, 1.6f);
        colMetroCalle.isTrigger = true;
        puertaMetroACalleObj.AddComponent<SolidSprite>().Configurar(new Color(0.14f, 0.55f, 0.68f), new Vector2(2.4f, 1.55f), false, 3);
        DoorTransition puertaMetroACalle = puertaMetroACalleObj.AddComponent<DoorTransition>();
        puertaMetroACalle.Configurar(
            "Calle Central",
            spawnEnCalleDesdeMetro.transform,
            LocationID.Calle,
            camCalleMin,
            camCalleMax,
            false
        );
        CrearEtiquetaMundo(tm, "Label_Salida_Metro", new Vector2(2f, 3.15f) + OffsetMetro, "[E] SUBIR A LA CALLE CENTRAL", new Color(0.55f, 0.88f, 1f, 0.90f), 2.65f);

        Phase2MissionManager missionManager = FindAnyObjectByType<Phase2MissionManager>();
        if (missionManager != null)
            missionManager.RegistrarPuertaMetro(puertaCalleAMetro);
    }

    private static GameObject CrearPiezaMetro(
        Transform parent,
        string nombre,
        SubwayPropVisual.TipoPieza tipo,
        Vector2 posicion,
        Vector2 tamano,
        int orden,
        bool conColisionSolida = false,
        Color? tinte = null)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = new Vector3(posicion.x, posicion.y, 0f);

        if (conColisionSolida)
        {
            BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
            col.size = tamano;
        }

        SubwayPropVisual vis = obj.AddComponent<SubwayPropVisual>();
        vis.Configurar(tipo, tamano, orden, tinte);
        return obj;
    }

    private static void CrearMuroAzulejo(Transform parent, string nombre, Vector2 posicion, Vector2 tamano)
    {
        CrearPiezaMetro(parent, nombre, SubwayPropVisual.TipoPieza.MuroAzulejoSubterraneo, posicion, tamano, 1, true);
    }

    private static SubwayFlickerLight CrearLuzFluorescenteRadial(Transform parent, string nombre, Vector2 posicion, Color colorHalo, float semilla)
    {
        // Lámpara física de tubo fluorescente
        CrearPiezaMetro(parent, nombre + "_Tubo", SubwayPropVisual.TipoPieza.TuboFluorescente, posicion + new Vector2(0f, 1.55f), new Vector2(2.2f, 0.26f), 4);

        // Halo radial suave y difuminado con parpadeo orgánico
        GameObject halo = CrearPiezaMetro(parent, nombre, SubwayPropVisual.TipoPieza.HaloLuzRadial, posicion, new Vector2(8.5f, 7.2f), -3, false, colorHalo);
        SubwayFlickerLight flicker = halo.AddComponent<SubwayFlickerLight>();
        flicker.Configurar(colorHalo, semilla);
        return flicker;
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

    private static void CrearDecor(Transform parent, string nombre, Vector2 posicion, Vector2 tamano, Color color, int orden, bool circular = false)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        SolidSprite sprite = obj.AddComponent<SolidSprite>();
        sprite.Configurar(color, tamano, circular, orden);
    }

    private static TextMeshPro CrearEtiquetaMundo(Transform parent, string nombre, Vector2 posicion, string texto, Color color, float fontSize = 3.2f, int sortingOrder = 5)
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
            rect.sizeDelta = new Vector2(14f, 2f);
        return tmp;
    }
}
