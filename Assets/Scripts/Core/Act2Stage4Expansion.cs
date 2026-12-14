using TMPro;
using UnityEngine;

// ACTO II — ETAPA 4: COMISARÍA DEL DISTRITO ROJO
// Recepción, Celdas (Inspectora Elena Vega), Despacho del Comisario y Sala de Pruebas con Bóveda de 4 dígitos (0911).
// Incluye el sistema de Alarma y Refuerzos (sirena roja 20 s + 2 guardias), paneles de alarma sabotables, cámaras láser y caja eléctrica.
// Se accede desde el Hub del Metro con la Credencial Policial Cifrada que suelta Salazar.
public class Act2Stage4Expansion : MonoBehaviour
{
    private const string Marca = "Comisaria_Visual_V3";
    private static readonly Vector2 OffM = new Vector2(0f, 175f);
    private static readonly Vector2 Off = new Vector2(0f, 365f);

    private static Vector2 P(float x, float y) { return new Vector2(x, y) + Off; }

    public static void AsegurarActo2Etapa4(Transform root)
    {
        if (root == null) return;
        GameObject ex = GameObject.Find("Edificio_Comisaria_Acto2");
        if (ex != null)
        {
            if (ex.transform.Find(Marca) != null)
            {
                ConfigurarAlarma(ex.transform);
                RegistrarPuertas();
                return;
            }
            Act2BuildHelpers.Destruir(ex);
        }
        Construir(root);
    }

    private static void RegistrarPuertas()
    {
        GameObject p = GameObject.Find("Puerta_Metro_A_Comisaria");
        Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
        if (p != null && mm != null) mm.RegistrarPuertaComisaria(p.GetComponent<DoorTransition>());
    }

    private static void ConfigurarAlarma(Transform tc)
    {
        AlarmSystemManager al = AlarmSystemManager.AsegurarInstancia();
        al.ConfigurarZona(new Rect(-20f, 3f + Off.y, 44f, 27f), new Vector2[] { P(-0.5f, 6.2f), P(4.5f, 6.2f) }, tc);
        foreach (AlarmPanelInteractable pan in tc.GetComponentsInChildren<AlarmPanelInteractable>(true))
            al.RegistrarPanel(pan);
        foreach (ElectricalBoxInteractable caja in tc.GetComponentsInChildren<ElectricalBoxInteractable>(true))
            caja.ConfigurarDesarmeAlarma(true);
    }

    private static void Construir(Transform root)
    {
        GameObject edificio = new GameObject("Edificio_Comisaria_Acto2");
        edificio.transform.SetParent(root);
        Transform tc = edificio.transform;
        new GameObject(Marca).transform.SetParent(tc);

        var T = DistrictPropVisual.Tipo.SueloComisaria;
        Act2BuildHelpers.Decor(tc, "Fondo_Comisaria", P(2f, 16.2f), new Vector2(46f, 29f), new Color(0.02f, 0.025f, 0.035f), -12);
        Act2BuildHelpers.Pieza(tc, "Suelo_Comisaria", T, P(2f, 16.2f), new Vector2(42.4f, 25.4f), -10);

        // ----- Muros perimetrales (entrada sur con hueco en x = 0.2..3.8) -----
        var M = DistrictPropVisual.Tipo.MuroComisaria;
        Act2BuildHelpers.Muro(tc, "Muro_Com_Norte", M, P(2f, 29.2f), new Vector2(43.2f, 0.85f));
        Act2BuildHelpers.Muro(tc, "Muro_Com_Sur_Izq", M, P(-9.5f, 4.2f), new Vector2(19.4f, 0.85f));
        Act2BuildHelpers.Muro(tc, "Muro_Com_Sur_Der", M, P(13.5f, 4.2f), new Vector2(19.4f, 0.85f));
        Act2BuildHelpers.Muro(tc, "Muro_Com_Sur_Cierre", M, P(2f, 3.45f), new Vector2(43.2f, 0.75f));
        Act2BuildHelpers.Muro(tc, "Muro_Com_Oeste", M, P(-19.3f, 16.2f), new Vector2(0.85f, 26f));
        Act2BuildHelpers.Muro(tc, "Muro_Com_Este", M, P(23.3f, 16.2f), new Vector2(0.85f, 26f));

        // ----- Divisiones: Recepción / interior, Celdas, Sala de Pruebas, Despacho del Comisario -----
        Act2BuildHelpers.Muro(tc, "Div_Recepcion_Izq", M, P(-9.75f, 13.3f), new Vector2(18.5f, 0.7f));
        Act2BuildHelpers.Muro(tc, "Div_Recepcion_Der", M, P(13.75f, 13.3f), new Vector2(18.5f, 0.7f));
        Act2BuildHelpers.Muro(tc, "Div_Celdas_Sur", M, P(-7.5f, 15.9f), new Vector2(0.7f, 4.6f));
        Act2BuildHelpers.Muro(tc, "Div_Celdas_Norte", M, P(-7.5f, 25.6f), new Vector2(0.7f, 6.8f));
        Act2BuildHelpers.Muro(tc, "Div_Pruebas_Sur", M, P(8.5f, 15.9f), new Vector2(0.7f, 4.6f));
        Act2BuildHelpers.Muro(tc, "Div_Pruebas_Norte", M, P(8.5f, 25.6f), new Vector2(0.7f, 6.8f));
        Act2BuildHelpers.Muro(tc, "Div_Despacho_Izq", M, P(-4.25f, 24.2f), new Vector2(6.5f, 0.7f));
        Act2BuildHelpers.Muro(tc, "Div_Despacho_Der", M, P(5.75f, 24.2f), new Vector2(5.5f, 0.7f));

        // Celdas (barrotes con colisión, abiertas por el lado del pasillo) y camas
        var B = DistrictPropVisual.Tipo.BarrotesCelda;
        Act2BuildHelpers.Pieza(tc, "Barrotes_Celda_1", B, P(-15.75f, 18.0f), new Vector2(6.5f, 0.6f), 4, true);
        Act2BuildHelpers.Pieza(tc, "Barrotes_Celda_2", B, P(-15.75f, 22.8f), new Vector2(6.5f, 0.6f), 4, true);
        Act2BuildHelpers.Pieza(tc, "Cama_Celda_1", DistrictPropVisual.Tipo.CamaCelda, P(-17.7f, 15.6f), new Vector2(1.9f, 1.0f), 2);
        Act2BuildHelpers.Pieza(tc, "Cama_Celda_2", DistrictPropVisual.Tipo.CamaCelda, P(-17.7f, 20.3f), new Vector2(1.9f, 1.0f), 2);
        Act2BuildHelpers.Pieza(tc, "Cama_Celda_3", DistrictPropVisual.Tipo.CamaCelda, P(-17.7f, 25.4f), new Vector2(1.9f, 1.0f), 2);

        // ----- Mobiliario -----
        Act2BuildHelpers.Pieza(tc, "Mostrador_Recepcion", DistrictPropVisual.Tipo.Mostrador, P(2f, 9.0f), new Vector2(7f, 1.2f), 2, true);
        Act2BuildHelpers.Pieza(tc, "Banco_Espera_1", DistrictPropVisual.Tipo.BancoEspera, P(-12f, 8.2f), new Vector2(3.4f, 0.9f), 2, true);
        Act2BuildHelpers.Pieza(tc, "Banco_Espera_2", DistrictPropVisual.Tipo.BancoEspera, P(-8f, 8.2f), new Vector2(3.4f, 0.9f), 2, true);
        Act2BuildHelpers.Pieza(tc, "Tablero_Corcho_Recepcion", DistrictPropVisual.Tipo.TableroCorcho, P(-13.5f, 12.7f), new Vector2(3.2f, 1.0f), 3);
        Act2BuildHelpers.Pieza(tc, "Escritorio_Guardia_Recepcion", DistrictPropVisual.Tipo.EscritorioPolicia, P(14f, 9.5f), new Vector2(3.4f, 1.4f), 2, true);
        Act2BuildHelpers.Pieza(tc, "Escritorio_Comisario_Krov", DistrictPropVisual.Tipo.EscritorioPolicia, P(-3f, 27.2f), new Vector2(3.8f, 1.5f), 2, true);
        Act2BuildHelpers.Pieza(tc, "Estanteria_Pruebas_1", DistrictPropVisual.Tipo.EstanteriaPruebas, P(13f, 28.1f), new Vector2(4.8f, 1.2f), 2, true);
        Act2BuildHelpers.Pieza(tc, "Estanteria_Pruebas_2", DistrictPropVisual.Tipo.EstanteriaPruebas, P(22.3f, 22f), new Vector2(1.2f, 4.8f), 2, true);
        Act2BuildHelpers.Pieza(tc, "Estanteria_Pruebas_3", DistrictPropVisual.Tipo.EstanteriaPruebas, P(11f, 16.5f), new Vector2(1.2f, 2.8f), 2, true);

        // Alfombras institucionales y zonas de profundidad en Recepción y Despacho
        Act2BuildHelpers.Decor(tc, "Alfombra_Recepcion", P(2f, 7.6f), new Vector2(9.5f, 4.2f), new Color(0.08f, 0.13f, 0.24f, 0.72f), -8);
        Act2BuildHelpers.Decor(tc, "Alfombra_Despacho_Krov", P(0.5f, 26.6f), new Vector2(8.5f, 3.8f), new Color(0.24f, 0.07f, 0.09f, 0.70f), -8);
        Act2BuildHelpers.Decor(tc, "Borde_Sombra_Celdas", P(-13.5f, 20.5f), new Vector2(11.0f, 12.0f), new Color(0.02f, 0.03f, 0.05f, 0.38f), -8);

        // Iluminación fría de comisaría y lámpara cálida en despacho
        Act2BuildHelpers.LuzParpadeante(tc, "Luz_Recepcion", P(2f, 7.5f), new Color(0.55f, 0.75f, 1f, 0.20f), 0.6f);
        Act2BuildHelpers.LuzParpadeante(tc, "Luz_Pasillo", P(0.5f, 18.5f), new Color(0.50f, 0.70f, 1f, 0.18f), 2.1f);
        Act2BuildHelpers.LuzParpadeante(tc, "Luz_Celdas", P(-13f, 20f), new Color(0.60f, 0.80f, 0.95f, 0.16f), 3.3f);
        Act2BuildHelpers.LuzParpadeante(tc, "Luz_Pruebas", P(16f, 21f), new Color(1f, 0.85f, 0.45f, 0.16f), 4.4f);
        Act2BuildHelpers.LuzParpadeante(tc, "Luz_Despacho", P(0.5f, 27f), new Color(1f, 0.80f, 0.40f, 0.18f), 5.5f);

        Act2BuildHelpers.Etiqueta(tc, "Label_Recepcion", P(2f, 5.9f), "COMISARÍA DEL DISTRITO ROJO — RECEPCIÓN", new Color(0.65f, 0.82f, 1f, 0.85f), 2.7f);
        Act2BuildHelpers.Etiqueta(tc, "Label_Celdas", P(-13f, 28.3f), "CELDAS", new Color(0.75f, 0.85f, 0.95f, 0.8f), 2.4f);
        Act2BuildHelpers.Etiqueta(tc, "Label_Pruebas", P(16f, 22.8f), "SALA DE PRUEBAS CONFISCADAS", new Color(1f, 0.85f, 0.45f, 0.85f), 2.4f);
        Act2BuildHelpers.Etiqueta(tc, "Label_Despacho", P(0.5f, 24.9f), "DESPACHO DEL COMISARIO KROV", new Color(1f, 0.50f, 0.50f, 0.85f), 2.3f);

        // ----- Paneles de alarma, cámaras láser y caja eléctrica -----
        CrearPanelAlarma(tc, "Panel_Alarma_1", P(-5f, 12.75f));
        CrearPanelAlarma(tc, "Panel_Alarma_2", P(11f, 12.75f));
        CrearPanelAlarma(tc, "Panel_Alarma_3", P(7.8f, 16.5f));
        Act2BuildHelpers.Etiqueta(tc, "Label_Panel_Alarma", P(3f, 12.2f), "🚨 PANELES DE ALARMA — [E] SABOTEAR", new Color(1f, 0.45f, 0.45f, 0.8f), 2.0f);

        SecurityCameraLaser cam1 = Act2BuildHelpers.CamaraLaser(tc, "Camara_Laser_Pasillo", P(0.5f, 23.3f), 180f, 42f, 1.1f, 7.2f, 0.4f);
        SecurityCameraLaser cam2 = Act2BuildHelpers.CamaraLaser(tc, "Camara_Laser_Pruebas", P(15.5f, 27.6f), 180f, 40f, 1.2f, 6.6f, 2.0f);

        GameObject cajaObj = new GameObject("Caja_Electrica_Comisaria");
        cajaObj.transform.SetParent(tc);
        cajaObj.transform.position = new Vector3(-17.4f, 6.4f + Off.y, 0f);
        BoxCollider2D cc = cajaObj.AddComponent<BoxCollider2D>();
        cc.size = new Vector2(2f, 2f); cc.isTrigger = true;
        ElectricalBoxInteractable caja = cajaObj.AddComponent<ElectricalBoxInteractable>();
        caja.Configurar("Cuadro Eléctrico — Cámaras y Alarma", new SecurityCameraLaser[] { cam1, cam2 });
        caja.ConfigurarDesarmeAlarma(true);
        Act2BuildHelpers.Etiqueta(tc, "Label_Caja_Com", P(-15.4f, 7.9f), "⚡ [E] CAJA ELÉCTRICA (APAGA CÁMARAS Y ALARMA)", new Color(1f, 0.84f, 0.28f, 0.88f), 2.0f);

        // ----- Pistas del acertijo de la Bóveda (clave real 0911 = 09/11, día y mes del cierre del caso) -----
        Act2BuildHelpers.Pista(tc, "Pista_Com_Pizarra", P(-13.5f, 10.8f),
            "Pizarra del Sargento de Guardia",
            "Nota clavada en el corcho: 'Recordatorio: el Comisario Krov cambió la clave de la Bóveda de Pruebas. Es VANIDOSO: usa el DÍA y el MES (DDMM, 4 cifras) en que él mismo firmó y cerró el expediente del caso Mila Jones. No la anoten en ningún papel'.",
            "Recepción — Comisaría", "Esta semana", new Color(0.95f, 0.85f, 0.35f));
        Act2BuildHelpers.Pista(tc, "Pista_Com_SelloArchivado", new Vector2(3.5f, 27.4f + Off.y),
            "Sello de Archivado: Caso Mila Jones",
            "Carátula de expediente en la mesa de Krov, sellada en rojo: 'CASO MILA JONES — ARCHIVADO SIN SOSPECHOSOS — 09/11 — Firmado: Comisario Krov'. Anotado a mano debajo: 'Pruebas bajo llave en la Bóveda'.",
            "Despacho del Comisario — Comisaría", "09/11", new Color(0.95f, 0.45f, 0.45f));
        Act2BuildHelpers.Pista(tc, "Pista_Com_ProtocoloAlarma", P(14f, 7.6f),
            "Protocolo Interno de Alarma",
            "Circular policial: 'Ante disparos o intrusos, el guardia más cercano debe pulsar un PANEL DE ALARMA rojo. La sirena dura 20 segundos y acuden 2 agentes de refuerzo. Los paneles y las cámaras dependen del cuadro eléctrico del vestíbulo'.",
            "Recepción — Comisaría", "Circular vigente", new Color(0.55f, 0.82f, 1f));

        // ----- Inspectora Elena Vega (aliada, en la celda central) -----
        GameObject elenaObj = new GameObject("NPC_ElenaVega");
        elenaObj.transform.SetParent(tc);
        elenaObj.transform.position = new Vector3(-15.3f, 20.4f + Off.y, 0f);
        CircleCollider2D ce = elenaObj.AddComponent<CircleCollider2D>();
        ce.radius = 0.58f;
        elenaObj.AddComponent<SolidSprite>().Configurar(new Color(0.20f, 0.30f, 0.48f), new Vector2(1.25f, 1.25f), true, 11);
        DialogueNPC elena = elenaObj.AddComponent<DialogueNPC>();
        elena.Configurar("Inspectora Elena Vega", "Detective Honesta",
            new DialogueLine[]
            {
                new DialogueLine("Inspectora Elena Vega", "Silencio... ¿Artur Jones? Soy la Inspectora Elena Vega. Krov me encerró aquí por seguir el caso de tu hija."),
                new DialogueLine("Artur", "Mataron a Mila. Dime qué sabes y no pierdas el tiempo."),
                new DialogueLine("Inspectora Elena Vega", "Fui la primera en llegar a tu casa esa noche. Recogí casquillos 9mm y una cinta de vigilancia. Krov me obligó a archivar el caso y selló las pruebas en la bóveda de esta comisaría."),
                new DialogueLine("Artur", "Entonces la bóveda se abre hoy."),
                new DialogueLine("Inspectora Elena Vega", "Solo Krov sabe la clave, pero es un vanidoso: usa la fecha en que cerró el expediente de Mila, día y mes. Busca el sello de archivado en su despacho."),
                new DialogueLine("Inspectora Elena Vega", "Y cuidado: si suena un disparo o un guardia llega a un panel rojo, la sirena traerá refuerzos. Sabotea los paneles o corta la caja eléctrica del vestíbulo."),
                new DialogueLine("Artur", "¿Dónde está Krov ahora?"),
                new DialogueLine("Inspectora Elena Vega", "Las pruebas lo dirán. Pero escucha: Krov solo obedece a alguien más grande, al que llaman el Patriarca. Ten cuidado, Artur.")
            },
            new DialogueLine[]
            {
                new DialogueLine("Inspectora Elena Vega", "El sello de archivado en el despacho del Comisario, Artur. Día y mes. Abre esa bóveda.")
            });
        Act2BuildHelpers.Etiqueta(tc, "Label_Elena", P(-15.3f, 22.45f), "Inspectora Elena Vega (Aliada)", new Color(0.55f, 0.85f, 1f, 0.95f), 2.4f, 14);

        // ----- Guardias y suministros -----
        Act2BuildHelpers.Recurso(tc, "Botiquin_Com_Celdas", P(-10.5f, 14.8f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Enfermería");
        Act2BuildHelpers.Recurso(tc, "Municion_Com_Despacho", P(6.2f, 28.0f), ResourcePickup.TipoRecurso.Municion, 10, "Munición 9mm Reglamentaria");
        Act2BuildHelpers.Recurso(tc, "Municion_Com_Recepcion", P(-17.8f, 10.5f), ResourcePickup.TipoRecurso.Municion, 8, "Munición 9mm de Armero");

        Act2BuildHelpers.Enemigo(tc, "Guardia_Comisaria_Recepcion", P(-9f, 9.5f), 4, 2.35f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(-12f, 6.5f), P(-3f, 6.5f), P(-3f, 11.5f), P(-12f, 11.5f) }, 0.95f);
        Act2BuildHelpers.Enemigo(tc, "Guardia_Comisaria_Mostrador", P(10f, 7f), 4, 2.35f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(8f, 6.2f), P(20f, 6.2f), P(20f, 11.8f), P(8f, 11.8f) }, 0.95f);
        Act2BuildHelpers.Enemigo(tc, "Seguridad_Comisaria_Pasillo", P(0f, 16f), 6, 2.40f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(-4f, 15f), P(6f, 15f), P(6f, 21.5f), P(-4f, 21.5f) }, 0.9f);
        Act2BuildHelpers.Enemigo(tc, "Perseguidor_Comisaria_Celdas", P(-10f, 22f), 5, 2.55f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(-10f, 15f), P(-10f, 27f) }, 1.0f);
        Act2BuildHelpers.Enemigo(tc, "Defensivo_Comisaria_Pruebas", P(14f, 20f), 6, 2.35f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(11.5f, 19f), P(20.5f, 19f), P(20.5f, 24f), P(11.5f, 24f) }, 0.9f);

        // ----- Bóveda de Pruebas (clave 0911) -----
        GameObject botin = new GameObject("Botin_Boveda_Pruebas");
        botin.transform.SetParent(tc);
        Act2BuildHelpers.Recurso(botin.transform, "Botiquin_Boveda", P(16.5f, 26.4f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Evidencia");
        Act2BuildHelpers.Recurso(botin.transform, "Municion_Boveda", P(19.5f, 26.4f), ResourcePickup.TipoRecurso.Municion, 12, "Munición Incautada");

        GameObject bov = new GameObject("Boveda_Pruebas_Keypad");
        bov.transform.SetParent(tc);
        bov.transform.position = new Vector3(18f, 28.1f + Off.y, 0f);
        BoxCollider2D cb = bov.AddComponent<BoxCollider2D>();
        cb.size = new Vector2(3.2f, 2.0f); cb.isTrigger = true;
        bov.AddComponent<DistrictPropVisual>().Configurar(DistrictPropVisual.Tipo.PuertaBoveda, new Vector2(2.9f, 1.85f), 4);

        GameObject led = new GameObject("LED_Boveda_Pruebas");
        led.transform.SetParent(tc);
        led.transform.position = new Vector3(19.9f, 28.2f + Off.y, 0f);
        led.AddComponent<SolidSprite>().Configurar(Color.white, new Vector2(0.38f, 0.38f), true, 6);
        SpriteRenderer srLed = led.GetComponent<SpriteRenderer>();
        if (srLed != null) srLed.color = new Color(0.98f, 0.16f, 0.16f, 1f);

        TextMeshPro lblB = Act2BuildHelpers.Etiqueta(tc, "Label_Boveda", P(18f, 29.9f), "[E] BÓVEDA DE PRUEBAS (TECLADO 4 DÍGITOS)", new Color(1f, 0.84f, 0.28f, 0.95f), 2.3f);
        KeypadDoorInteractable kp = bov.AddComponent<KeypadDoorInteractable>();
        kp.Configurar("Bóveda de Pruebas — Comisaría", "Clave de 4 dígitos — Revisa el despacho del Comisario y habla con la Inspectora [J]",
            "0911", null, srLed, null, "Bóveda abierta (Pruebas del Caso Mila recuperadas)", null, lblB);
        kp.ConfigurarRecompensaCajaFuerte(
            "Pruebas del Caso Mila: Ubicación del Comisario Krov",
            "Casquillos 9mm y cinta de vigilancia sellados por Krov. Los casquillos coinciden con el arma de servicio del propio Comisario. Una nota manuscrita revela su escondite: 'Krov se oculta en EL MATADERO FRIGORÍFICO del distrito industrial, protegido por hombres del Patriarca'.",
            "Bóveda de Pruebas — Comisaría", botin);

        // ----- Conexión con el Hub del Metro -----
        GameObject spawnEntrada = new GameObject("Spawn_Comisaria_Entrada");
        spawnEntrada.transform.SetParent(tc);
        spawnEntrada.transform.position = new Vector3(2f, 6.4f + Off.y, 0f);

        GameObject metro = GameObject.Find("Edificio_Estacion_Metro_Acto2");
        Transform padreMetro = metro != null ? metro.transform : root;
        Vector2 camMetroMin = new Vector2(-20f, 3f) + OffM, camMetroMax = new Vector2(24f, 29.5f) + OffM;

        Transform vieja = padreMetro.Find("Puerta_Metro_A_Comisaria");
        if (vieja != null) Act2BuildHelpers.Destruir(vieja.gameObject);
        Transform spMetro = padreMetro.Find("Spawn_Metro_DesdeComisaria");
        if (spMetro == null)
        {
            GameObject s = new GameObject("Spawn_Metro_DesdeComisaria");
            s.transform.SetParent(padreMetro);
            s.transform.position = new Vector3(20.2f, 6.0f + OffM.y, 0f);
            spMetro = s.transform;
        }

        Act2BuildHelpers.Halo(padreMetro, "Halo_Puerta_Comisaria", new Vector2(22.1f, 8.0f) + OffM, new Vector2(4.2f, 4.2f), new Color(0.30f, 0.55f, 1f, 0.26f));
        DoorTransition dMetroCom = Act2BuildHelpers.Puerta(padreMetro, "Puerta_Metro_A_Comisaria", new Vector2(22.1f, 8.0f) + OffM, new Vector2(2.2f, 2.4f),
            new Color(0.16f, 0.32f, 0.72f), new Vector2(1.8f, 2.2f), "Comisaría del Distrito Rojo", spawnEntrada.transform, LocationID.ComisariaDistritoRojo,
            new Vector2(-20f, 3f) + Off, new Vector2(24f, 29.5f) + Off, true,
            "Escalera a la Comisaría con lector policial. Necesitas la Credencial Policial Cifrada de Salazar (Casino).");
        Act2BuildHelpers.Etiqueta(padreMetro, "Label_Puerta_Comisaria", new Vector2(18.6f, 9.9f) + OffM, "🚔 [E] ACCESO A LA COMISARÍA (REQUIERE CREDENCIAL)", new Color(0.60f, 0.80f, 1f, 0.95f), 2.2f, 7);

        Act2BuildHelpers.Puerta(tc, "Puerta_Comisaria_A_Metro", new Vector2(2f, 4.65f) + Off, new Vector2(2.8f, 1.6f),
            new Color(0.16f, 0.32f, 0.72f), new Vector2(2.5f, 1.55f), "Estación de Metro Abandonada", spMetro, LocationID.EstacionMetro, camMetroMin, camMetroMax);
        Act2BuildHelpers.Etiqueta(tc, "Label_Salida_Comisaria", P(2f, 3.15f), "[E] SALIR AL HUB DEL METRO", new Color(0.65f, 0.82f, 1f, 0.9f), 2.5f);

        ConfigurarAlarma(tc);
        Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
        if (mm != null) mm.RegistrarPuertaComisaria(dMetroCom);
    }

    private static void CrearPanelAlarma(Transform tc, string nombre, Vector2 pos)
    {
        GameObject p = new GameObject(nombre);
        p.transform.SetParent(tc);
        p.transform.position = new Vector3(pos.x, pos.y, 0f);
        BoxCollider2D c = p.AddComponent<BoxCollider2D>();
        c.size = new Vector2(1.8f, 1.8f); c.isTrigger = true;
        p.AddComponent<DistrictPropVisual>().Configurar(DistrictPropVisual.Tipo.PanelAlarma, new Vector2(0.8f, 1.0f), 6);
        p.AddComponent<AlarmPanelInteractable>();
    }
}
