using TMPro;
using UnityEngine;

// Expansión automática del ACTO II — ETAPA 2: CLÍNICA FORENSE CLANDESTINA (SECTOR 19)
// 1. Conecta bidireccionalmente la Compuerta Blindada (código 0419) de la Estación de Metro con la Clínica Forense.
// 2. Construye quirófanos oscuros, camillas, morgue frigorífica, archivos médicos, luces quirúrgicas y Checkpoint.
// 3. Integra al nuevo informante NPC "Dr. Viktor Kael" con diálogo Neo-Noir y retrato expresivo dual.
// 4. Coloca las 2 Mejoras Permanentes de Artur: Chaleco Kevlar Oculto (Vida 5 -> 7) y Cargador Táctico 9mm (8 -> 12 balas).
// 5. Despliega 3 Cámaras de Seguridad con Cono Láser conectadas a la Caja Eléctrica de pared (apagón táctico a media luz)
//    y 3 pistas forenses clave que apuntan directamente a Salazar "La Víbora" y al Casino "Sangre Real".
public class Act2Stage2Expansion : MonoBehaviour
{
    private const string MarcaVersionClinica = "Clinica_Visual_V1_HD";
    private static readonly Vector2 OffsetMetro = new Vector2(0f, 175f);
    private static readonly Vector2 OffsetClinica = new Vector2(0f, 235f);

    public static void AsegurarActo2Etapa2(Transform root)
    {
        if (root == null)
            return;

        GameObject clinicaExistente = GameObject.Find("Edificio_Clinica_Forense_Acto2");
        if (clinicaExistente != null)
        {
            if (clinicaExistente.transform.Find(MarcaVersionClinica) != null)
            {
                VincularCompuertaMetroConClinica(clinicaExistente.transform);
                return;
            }

            clinicaExistente.transform.SetParent(null);
            if (Application.isPlaying)
                Destroy(clinicaExistente);
            else
                DestroyImmediate(clinicaExistente);
        }

        ConstruirClinicaForenseCompleta(root);
    }

    private static void ConstruirClinicaForenseCompleta(Transform root)
    {
        GameObject clinica = new GameObject("Edificio_Clinica_Forense_Acto2");
        clinica.transform.SetParent(root);
        Transform tc = clinica.transform;

        GameObject marcador = new GameObject(MarcaVersionClinica);
        marcador.transform.SetParent(tc);

        // =====================================================================
        // 1. ARQUITECTURA DE LA CLÍNICA FORENSE (x: -19.5..23.5, y: 238..264)
        // =====================================================================
        CrearDecor(tc, "Fondo_Abismo_Clinica", new Vector2(2f, 16f) + OffsetClinica, new Vector2(46f, 27f), new Color(0.02f, 0.03f, 0.035f), -11);
        CrearPiezaClinica(tc, "Suelo_Clinica_HD", ClinicPropVisual.TipoPiezaClinica.SueloClinica, new Vector2(2f, 16f) + OffsetClinica, new Vector2(42.4f, 24.2f), -10);

        // Rejillas de drenaje quirúrgico en el suelo
        CrearPiezaClinica(tc, "Desague_Quirofano", ClinicPropVisual.TipoPiezaClinica.RejillaDesague, new Vector2(-12.5f, 12.2f) + OffsetClinica, new Vector2(1.4f, 0.85f), -8);
        CrearPiezaClinica(tc, "Desague_Morgue", ClinicPropVisual.TipoPiezaClinica.RejillaDesague, new Vector2(15.5f, 12.2f) + OffsetClinica, new Vector2(1.4f, 0.85f), -8);

        // Muros exteriores perimetrales con abertura sur de 4.4m en x = 2.0
        CrearMuroClinica(tc, "Muro_Clinica_Norte", new Vector2(2f, 27.9f) + OffsetClinica, new Vector2(43.2f, 0.85f));
        CrearMuroClinica(tc, "Muro_Clinica_Sur_Izq", new Vector2(-9.6f, 4.2f) + OffsetClinica, new Vector2(19.2f, 0.85f));
        CrearMuroClinica(tc, "Muro_Clinica_Sur_Der", new Vector2(13.6f, 4.2f) + OffsetClinica, new Vector2(19.2f, 0.85f));
        CrearMuroClinica(tc, "Muro_Clinica_Sur_Cierre", new Vector2(2f, 3.45f) + OffsetClinica, new Vector2(43.2f, 0.75f));
        CrearMuroClinica(tc, "Muro_Clinica_Oeste", new Vector2(-19.3f, 16f) + OffsetClinica, new Vector2(0.85f, 25f));
        CrearMuroClinica(tc, "Muro_Clinica_Este", new Vector2(23.3f, 16f) + OffsetClinica, new Vector2(0.85f, 25f));

        // Tabiques interiores amplios (todos con pasos de 4.6m a 5.5m completamente despejados)
        // División Oeste: Quirófano Oscuro 1 (abertura amplia entre y = 13.0 y y = 17.8)
        CrearMuroClinica(tc, "Tabique_Quirofano_Sur", new Vector2(-12.2f, 10.2f) + OffsetClinica, new Vector2(13.4f, 0.65f));
        CrearMuroClinica(tc, "Tabique_Quirofano_Este_Inf", new Vector2(-5.5f, 11.6f) + OffsetClinica, new Vector2(0.65f, 2.8f));
        CrearMuroClinica(tc, "Tabique_Quirofano_Este_Sup", new Vector2(-5.5f, 19.3f) + OffsetClinica, new Vector2(0.65f, 3.2f));

        // División Este: Morgue Frigorífica (abertura amplia entre y = 13.0 y y = 17.8)
        CrearMuroClinica(tc, "Tabique_Morgue_Sur", new Vector2(16.2f, 10.2f) + OffsetClinica, new Vector2(13.4f, 0.65f));
        CrearMuroClinica(tc, "Tabique_Morgue_Oeste_Inf", new Vector2(9.5f, 11.6f) + OffsetClinica, new Vector2(0.65f, 2.8f));
        CrearMuroClinica(tc, "Tabique_Morgue_Oeste_Sup", new Vector2(9.5f, 19.3f) + OffsetClinica, new Vector2(0.65f, 3.2f));

        // División Norte: Archivo Médico (Oeste) y Despacho Privado del Dr. Kael (Este), con dos pasos anchos
        CrearMuroClinica(tc, "Tabique_Norte_Oeste", new Vector2(-16.6f, 21.0f) + OffsetClinica, new Vector2(4.8f, 0.65f));
        CrearMuroClinica(tc, "Tabique_Norte_CentroIzq", new Vector2(-5.6f, 21.0f) + OffsetClinica, new Vector2(7.2f, 0.65f));
        CrearMuroClinica(tc, "Tabique_Norte_Derecha", new Vector2(13.4f, 21.0f) + OffsetClinica, new Vector2(19.0f, 0.65f));
        CrearMuroClinica(tc, "Tabique_Divisor_Archivo_Kael", new Vector2(-4.5f, 25.6f) + OffsetClinica, new Vector2(0.65f, 4.2f));

        // =====================================================================
        // 2. MOBILIARIO MÉDICO: QUIRÓFANO, PASILLO DE TRIAJE, MORGUE Y ARCHIVO
        // =====================================================================
        // Vestíbulo Sur y Pasillo Central (con biombos quirúrgicos estratégicos para cubrirse de los láseres)
        CrearPiezaClinica(tc, "Camilla_Triaje_1", ClinicPropVisual.TipoPiezaClinica.CamillaPasillo, new Vector2(-8.2f, 6.4f) + OffsetClinica, new Vector2(2.8f, 1.15f), 2, true);
        CrearPiezaClinica(tc, "Camilla_Triaje_2", ClinicPropVisual.TipoPiezaClinica.CamillaPasillo, new Vector2(12.8f, 6.6f) + OffsetClinica, new Vector2(2.8f, 1.15f), 2, true);
        CrearPiezaClinica(tc, "Biombo_Cobertura_Central", ClinicPropVisual.TipoPiezaClinica.BiomboQuirurgico, new Vector2(-1.2f, 15.2f) + OffsetClinica, new Vector2(2.4f, 0.65f), 3, true);
        CrearPiezaClinica(tc, "Biombo_Cobertura_Este", ClinicPropVisual.TipoPiezaClinica.BiomboQuirurgico, new Vector2(5.2f, 17.6f) + OffsetClinica, new Vector2(2.4f, 0.65f), 3, true);

        // Quirófano Oscuro 1 (Oeste)
        CrearPiezaClinica(tc, "Mesa_Operaciones_1", ClinicPropVisual.TipoPiezaClinica.MesaQuirofano, new Vector2(-12.6f, 15.8f) + OffsetClinica, new Vector2(3.4f, 1.55f), 2, true);
        CrearPiezaClinica(tc, "Monitor_ECG_1", ClinicPropVisual.TipoPiezaClinica.MonitorECG, new Vector2(-15.5f, 17.5f) + OffsetClinica, new Vector2(1.15f, 1.25f), 3, true);
        CrearPiezaClinica(tc, "Mesa_Instrumental_1", ClinicPropVisual.TipoPiezaClinica.MesaInstrumental, new Vector2(-9.6f, 17.4f) + OffsetClinica, new Vector2(1.8f, 0.95f), 2, true);

        // Morgue Frigorífica (Este)
        CrearPiezaClinica(tc, "Cajones_Frigorificos_Morgue", ClinicPropVisual.TipoPiezaClinica.CajonesMorgue, new Vector2(16.6f, 19.8f) + OffsetClinica, new Vector2(8.4f, 1.45f), 2, true);
        CrearPiezaClinica(tc, "Camilla_Cadaver_Morgue", ClinicPropVisual.TipoPiezaClinica.CamillaCadaver, new Vector2(15.5f, 15.5f) + OffsetClinica, new Vector2(3.0f, 1.25f), 2, true);
        CrearPiezaClinica(tc, "Mesa_Autopsia_Aux", ClinicPropVisual.TipoPiezaClinica.MesaInstrumental, new Vector2(20.8f, 19.2f) + OffsetClinica, new Vector2(1.8f, 0.95f), 2, true);

        // Archivo Médico (Noroeste) y Despacho del Dr. Viktor Kael (Noreste)
        CrearPiezaClinica(tc, "Estanteria_Archivo_1", ClinicPropVisual.TipoPiezaClinica.ArchivoMedico, new Vector2(-17.8f, 24.4f) + OffsetClinica, new Vector2(1.35f, 4.2f), 2, true);
        CrearPiezaClinica(tc, "Estanteria_Archivo_2", ClinicPropVisual.TipoPiezaClinica.ArchivoMedico, new Vector2(-9.5f, 26.7f) + OffsetClinica, new Vector2(4.2f, 1.15f), 2, true);
        CrearPiezaClinica(tc, "Negatoscopio_RayosX_Norte", ClinicPropVisual.TipoPiezaClinica.NegatoscopioRayosX, new Vector2(-14.2f, 27.35f) + OffsetClinica, new Vector2(2.6f, 1.05f), 3);

        CrearPiezaClinica(tc, "Escritorio_DrKael", ClinicPropVisual.TipoPiezaClinica.EscritorioMedico, new Vector2(11.5f, 25.8f) + OffsetClinica, new Vector2(3.8f, 1.45f), 2, true);
        CrearPiezaClinica(tc, "Negatoscopio_DespachoKael", ClinicPropVisual.TipoPiezaClinica.NegatoscopioRayosX, new Vector2(11.5f, 27.35f) + OffsetClinica, new Vector2(2.6f, 1.05f), 3);
        CrearPiezaClinica(tc, "Monitor_ECG_Kael", ClinicPropVisual.TipoPiezaClinica.MonitorECG, new Vector2(7.8f, 26.2f) + OffsetClinica, new Vector2(1.1f, 1.2f), 3, true);

        // Iluminación quirúrgica fría + Velo de penumbra cuando Artur corta la Caja Eléctrica
        SubwayFlickerLight luzQ1 = CrearLuzQuirurgica(tc, "Luz_Clinica_Quirofano", new Vector2(-12.6f, 15.8f) + OffsetClinica, new Color(0.42f, 0.95f, 0.92f, 0.24f), 0.7f);
        SubwayFlickerLight luzPas = CrearLuzQuirurgica(tc, "Luz_Clinica_Triaje", new Vector2(2.0f, 13.5f) + OffsetClinica, new Color(0.45f, 0.92f, 0.98f, 0.20f), 2.2f);
        SubwayFlickerLight luzMor = CrearLuzQuirurgica(tc, "Luz_Clinica_Morgue", new Vector2(15.8f, 15.6f) + OffsetClinica, new Color(0.38f, 0.85f, 0.95f, 0.22f), 3.8f);
        SubwayFlickerLight luzKael = CrearLuzQuirurgica(tc, "Luz_Clinica_Despacho", new Vector2(11.5f, 24.2f) + OffsetClinica, new Color(0.48f, 0.96f, 0.88f, 0.22f), 5.0f);

        GameObject veloPenumbra = new GameObject("Velo_MediaLuz_Clinica");
        veloPenumbra.transform.SetParent(tc);
        veloPenumbra.transform.position = new Vector3(2f, 16f + OffsetClinica.y, 0f);
        veloPenumbra.AddComponent<SolidSprite>().Configurar(new Color(0.01f, 0.025f, 0.045f, 0.46f), new Vector2(43f, 25f), false, 18);
        veloPenumbra.SetActive(false);

        CrearEtiquetaMundo(tc, "Label_Zona_Triaje", new Vector2(2f, 8.8f) + OffsetClinica, "SECTOR 19 — CLÍNICA FORENSE CLANDESTINA", new Color(0.55f, 0.94f, 0.90f, 0.72f), 2.8f);
        CrearEtiquetaMundo(tc, "Label_Quirofano1", new Vector2(-12.6f, 19.6f) + OffsetClinica, "QUIRÓFANO DE URGENCIAS", new Color(0.55f, 0.95f, 0.88f, 0.75f), 2.4f);
        CrearEtiquetaMundo(tc, "Label_Morgue", new Vector2(16.5f, 11.4f) + OffsetClinica, "MORGUE Y ARMERÍA INCAUTADA", new Color(0.62f, 0.88f, 0.98f, 0.75f), 2.4f);
        CrearEtiquetaMundo(tc, "Label_ArchivoMed", new Vector2(-13.2f, 22.2f) + OffsetClinica, "ARCHIVOS MÉDICOS", new Color(0.62f, 0.92f, 0.98f, 0.75f), 2.4f);
        CrearEtiquetaMundo(tc, "Label_DespachoKael", new Vector2(11.5f, 22.0f) + OffsetClinica, "DESPACHO — DR. VIKTOR KAEL", new Color(1f, 0.84f, 0.36f, 0.82f), 2.5f);

        // =====================================================================
        // 3. CÁMARAS DE SEGURIDAD CON CONO LÁSER + CAJA ELÉCTRICA DE PARED
        // =====================================================================
        SecurityCameraLaser camCentral = CrearCamaraLaser(tc, "Camara_Laser_PasilloCentral", new Vector2(2.0f, 20.3f) + OffsetClinica, 180f, 46f, 1.15f, 7.2f, 0.0f);
        SecurityCameraLaser camMorgue = CrearCamaraLaser(tc, "Camara_Laser_Morgue", new Vector2(10.3f, 18.8f) + OffsetClinica, -132f, 38f, 1.05f, 6.4f, 1.7f);
        SecurityCameraLaser camArchivo = CrearCamaraLaser(tc, "Camara_Laser_ArchivoNorte", new Vector2(-5.4f, 27.1f) + OffsetClinica, 145f, 38f, 1.20f, 6.8f, 3.1f);

        // Caja Eléctrica accesible con sigilo en el cuarto técnico Suroeste (antes de cruzar los haces láser)
        GameObject cajaElecObj = new GameObject("Caja_Electrica_Clinica");
        cajaElecObj.transform.SetParent(tc);
        cajaElecObj.transform.position = new Vector3(-17.4f, 7.2f + OffsetClinica.y, 0f);
        BoxCollider2D colCaja = cajaElecObj.AddComponent<BoxCollider2D>();
        colCaja.size = new Vector2(2.0f, 2.0f);
        colCaja.isTrigger = true;
        ElectricalBoxInteractable cajaElec = cajaElecObj.AddComponent<ElectricalBoxInteractable>();
        cajaElec.Configurar(
            "Cuadro Eléctrico — Quirófanos y Cámaras CCTV",
            new SecurityCameraLaser[] { camCentral, camMorgue, camArchivo },
            new SubwayFlickerLight[] { luzQ1, luzPas, luzMor, luzKael },
            veloPenumbra
        );
        CrearEtiquetaMundo(tc, "Label_CajaElectrica", new Vector2(-15.5f, 8.65f) + OffsetClinica, "⚡ [E] CAJA ELÉCTRICA (APAGAR CÁMARAS)", new Color(1f, 0.84f, 0.25f, 0.90f), 2.25f);

        // =====================================================================
        // 4. NUEVO INFORMANTE NPC: DR. VIKTOR KAEL (CON RETRATO EXPRESIVO DUAL)
        // =====================================================================
        GameObject kaelObj = new GameObject("NPC_DrViktorKael");
        kaelObj.transform.SetParent(tc);
        kaelObj.transform.position = new Vector3(11.5f, 23.7f + OffsetClinica.y, 0f);
        CircleCollider2D colKael = kaelObj.AddComponent<CircleCollider2D>();
        colKael.radius = 0.58f;
        kaelObj.AddComponent<SolidSprite>().Configurar(new Color(0.84f, 0.90f, 0.94f), new Vector2(1.25f, 1.25f), true, 11);

        DialogueNPC kaelNpc = kaelObj.AddComponent<DialogueNPC>();
        DialogueLine[] lineasKael = new DialogueLine[]
        {
            new DialogueLine("Dr. Viktor Kael", "No des un paso más... Conozco esa silueta. Artur Jones. Creí que seguías enterrado en tu retiro."),
            new DialogueLine("Artur", "Baja el bisturí, Kael. A la 01:15 de esa noche cosiste aquí mismo a dos hombres que venían de mi casa. Donde asesinaron a mi hija Mila."),
            new DialogueLine("Dr. Viktor Kael", "¡No dispares, te lo juro! Solo soy el cirujano del Consejo... Si no opero a quien traen por el túnel, amanezco en mis propios cajones frigoríficos."),
            new DialogueLine("Artur", "Nombres, Viktor. ¿Quién los envió a mi casa y adónde sacaste al que sobrevivió?"),
            new DialogueLine("Dr. Viktor Kael", "¡Eran escoltas personales de Salazar 'La Víbora'! Uno se desangró en mi quirófano; llevaba fichas doradas del Casino Sangre Real cosidas al forro."),
            new DialogueLine("Dr. Viktor Kael", "Al superviviente se lo llevaron en un sedán blindado hacia el ático VIP del Casino Sangre Real. Salazar controla el lavado de dinero de toda la Organización desde allí."),
            new DialogueLine("Artur", "El Casino Sangre Real... Entonces Salazar es el siguiente en mi lista."),
            new DialogueLine("Dr. Viktor Kael", "Espera, Artur... Salazar tiene tiradores de élite. Abre el maletín azul a mi derecha y llévate el Chaleco Kevlar subdérmico. Y nunca menciones que hablaste conmigo.")
        };
        DialogueLine[] repKael = new DialogueLine[]
        {
            new DialogueLine("Dr. Viktor Kael", "Salazar 'La Víbora' esconde al sicario superviviente en el ático VIP del Casino Sangre Real. Llévate el Chaleco Kevlar de mi despacho antes de subir.")
        };
        kaelNpc.Configurar("Dr. Viktor Kael", "Cirujano Forense Clandestino", lineasKael, repKael);
        CrearEtiquetaMundo(tc, "Label_NPC_Kael", new Vector2(11.5f, 24.85f) + OffsetClinica, "Dr. Viktor Kael (Cirujano Forense)", new Color(0.52f, 0.95f, 1f, 0.95f), 2.55f, 13);

        // =====================================================================
        // 5. MEJORAS PERMANENTES DE ARTUR (CHALECO KEVLAR 7 HP + CARGADOR 12 BALAS)
        // =====================================================================
        CrearMejoraPermanente(
            tc,
            "Mejora_ChalecoKevlar_Artur",
            new Vector3(18.5f, 25.0f + OffsetClinica.y, 0f),
            PermanentUpgradeInteractable.TipoMejora.ChalecoKevlar,
            "Chaleco Kevlar Oculto",
            7,
            new Color(0.35f, 0.92f, 1f, 0.30f),
            "[E] MEJORA: CHALECO KEVLAR (VIDA 5 → 7)"
        );

        CrearMejoraPermanente(
            tc,
            "Mejora_CargadorTactico_9mm",
            new Vector3(20.4f, 15.8f + OffsetClinica.y, 0f),
            PermanentUpgradeInteractable.TipoMejora.CargadorTactico9mm,
            "Cargador Táctico Extendido 9mm",
            12,
            new Color(1f, 0.82f, 0.25f, 0.30f),
            "[E] MEJORA: CARGADOR TÁCTICO (8 → 12 BALAS)"
        );

        // =====================================================================
        // 6. TRES PISTAS FORENSES CLAVE QUE APUNTAN AL CASINO "SANGRE REAL"
        // =====================================================================
        CrearHaloPista(tc, "Halo_Pista_Autopsia", new Vector2(-12.6f, 13.4f) + OffsetClinica, new Color(0.45f, 0.95f, 0.88f, 0.30f));
        CrearPista(
            tc,
            "Pista_Clinica_AutopsiaSicario",
            new Vector3(-12.6f, 13.4f + OffsetClinica.y, 0f),
            "Informe de Autopsia: Sicario del Asalto",
            "Dictamen forense del Dr. Kael (14 de octubre, 02:10 AM): 'Varón fallecido en quirófano tras el ataque a la residencia Jones. Tatuaje de víbora en la muñeca y forro interior con credenciales de seguridad privada del CASINO & HOTEL SANGRE REAL'.",
            "Quirófano 1 — Clínica Forense",
            "Madrugada del 15 de octubre",
            new Color(0.45f, 0.94f, 0.88f)
        );

        CrearHaloPista(tc, "Halo_Pista_FichaCasino", new Vector2(13.2f, 13.2f) + OffsetClinica, new Color(1f, 0.82f, 0.26f, 0.32f));
        CrearPista(
            tc,
            "Pista_Clinica_FichaSangreReal",
            new Vector3(13.2f, 13.2f + OffsetClinica.y, 0f),
            "Ficha VIP Manchada — Casino Sangre Real",
            "Ficha de obsidiana y oro de 10.000$ extraída del bolsillo del sicario herido. Lleva grabada una serpiente enroscada: el emblema personal de Salazar 'La Víbora', capitán financiero del Consejo de Sangre que opera desde la planta VIP del Casino Sangre Real.",
            "Morgue — Clínica Forense",
            "Evidencia física incautada",
            new Color(0.96f, 0.78f, 0.22f)
        );

        CrearHaloPista(tc, "Halo_Pista_OrdenExtraccion", new Vector2(-13.5f, 24.4f) + OffsetClinica, new Color(0.95f, 0.40f, 0.45f, 0.30f));
        CrearPista(
            tc,
            "Pista_Clinica_OrdenSalazar",
            new Vector3(-13.5f, 24.4f + OffsetClinica.y, 0f),
            "Orden de Extracción al Casino Sangre Real",
            "Mensaje cifrado firmado por Salazar 'La Víbora': 'Kael: estabiliza al superviviente del encargo Jones y envíalo en mi furgón blindado al sótano del Casino Sangre Real antes del alba. Si Artur Jones sigue vivo, no debe rastrearnos hasta mi bóveda VIP'.",
            "Archivo Médico — Clínica Forense",
            "03:40 AM — Confidencial",
            new Color(0.94f, 0.36f, 0.40f)
        );

        // =====================================================================
        // 7. GUARDIAS DE SEGURIDAD CLÍNICA Y SUMINISTROS MÉDICOS
        // =====================================================================
        CrearRecurso(tc, "Botiquin_Clinica_Quirofano", new Vector3(-16.8f, 12.2f + OffsetClinica.y, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín Quirúrgico Estéril");
        CrearRecurso(tc, "Botiquin_Clinica_Morgue", new Vector3(20.6f, 12.0f + OffsetClinica.y, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Urgencias");
        CrearRecurso(tc, "Municion_Clinica_Archivo", new Vector3(-16.2f, 26.2f + OffsetClinica.y, 0f), ResourcePickup.TipoRecurso.Municion, 8, "Munición 9mm de Escolta");

        CrearEnemigo(tc, "Guardia_Clinica_Pasillo", new Vector3(3.5f, 12.8f + OffsetClinica.y, 0f), 4, 2.25f, 1, new Color(0.68f, 0.16f, 0.18f));
        CrearEnemigo(tc, "Perseguidor_Clinica_Morgue", new Vector3(14.5f, 17.2f + OffsetClinica.y, 0f), 5, 2.40f, 1, new Color(0.80f, 0.20f, 0.16f));
        CrearEnemigo(tc, "Defensivo_Clinica_GuardiaKael", new Vector3(2.8f, 24.2f + OffsetClinica.y, 0f), 5, 2.30f, 1, new Color(0.55f, 0.14f, 0.26f));

        // =====================================================================
        // 8. CONEXIÓN BIDIRECCIONAL ESTACIÓN DE METRO <-> CLÍNICA FORENSE
        // =====================================================================
        GameObject spawnClinicaEntrada = new GameObject("Spawn_Clinica_Entrada");
        spawnClinicaEntrada.transform.SetParent(tc);
        spawnClinicaEntrada.transform.position = new Vector3(2f, 6.4f + OffsetClinica.y, 0f);

        Vector2 camMetroMin = new Vector2(-20f, 3f) + OffsetMetro;
        Vector2 camMetroMax = new Vector2(24f, 29.5f) + OffsetMetro;

        GameObject metroObj = GameObject.Find("Edificio_Estacion_Metro_Acto2");
        Transform padreMetro = metroObj != null ? metroObj.transform : root;

        Transform spawnMetroRegreso = padreMetro.Find("Spawn_Metro_DesdeClinica");
        if (spawnMetroRegreso == null)
        {
            GameObject spObj = new GameObject("Spawn_Metro_DesdeClinica");
            spObj.transform.SetParent(padreMetro);
            spObj.transform.position = new Vector3(2f, 25.0f + OffsetMetro.y, 0f);
            spawnMetroRegreso = spObj.transform;
        }

        // Puerta de salida desde la Clínica hacia el Andén Norte del Metro
        GameObject puertaClinicaAMetroObj = new GameObject("Puerta_Clinica_A_Metro");
        puertaClinicaAMetroObj.transform.SetParent(tc);
        puertaClinicaAMetroObj.transform.position = new Vector3(2f, 4.65f + OffsetClinica.y, 0f);
        BoxCollider2D colSalida = puertaClinicaAMetroObj.AddComponent<BoxCollider2D>();
        colSalida.size = new Vector2(2.8f, 1.6f);
        colSalida.isTrigger = true;
        puertaClinicaAMetroObj.AddComponent<SolidSprite>().Configurar(new Color(0.18f, 0.56f, 0.60f), new Vector2(2.5f, 1.55f), false, 3);

        DoorTransition puertaClinicaAMetro = puertaClinicaAMetroObj.AddComponent<DoorTransition>();
        puertaClinicaAMetro.Configurar(
            "Estación de Metro Abandonada",
            spawnMetroRegreso,
            LocationID.EstacionMetro,
            camMetroMin,
            camMetroMax,
            false
        );
        CrearEtiquetaMundo(tc, "Label_Salida_Clinica", new Vector2(2f, 3.15f) + OffsetClinica, "[E] VOLVER AL TÚNEL DEL METRO (LÍNEA 04)", new Color(0.55f, 0.94f, 0.92f, 0.90f), 2.6f);

        VincularCompuertaMetroConClinica(tc);
    }

    private static void VincularCompuertaMetroConClinica(Transform transformClinica)
    {
        GameObject compuertaMetro = GameObject.Find("Compuerta_Blindada_Clinica_Keypad");
        if (compuertaMetro == null || transformClinica == null)
            return;

        Transform spawnClinica = transformClinica.Find("Spawn_Clinica_Entrada");
        if (spawnClinica == null)
            return;

        Vector2 camClinicaMin = new Vector2(-20f, 3f) + OffsetClinica;
        Vector2 camClinicaMax = new Vector2(24f, 29.5f) + OffsetClinica;

        DoorTransition puertaMetroAClinica = compuertaMetro.GetComponent<DoorTransition>();
        if (puertaMetroAClinica == null)
            puertaMetroAClinica = compuertaMetro.AddComponent<DoorTransition>();

        puertaMetroAClinica.Configurar(
            "Clínica Forense Clandestina (Sector 19)",
            spawnClinica,
            LocationID.ClinicaForense,
            camClinicaMin,
            camClinicaMax,
            false
        );

        KeypadDoorInteractable keypad = compuertaMetro.GetComponent<KeypadDoorInteractable>();
        if (keypad != null)
            keypad.EnlazarPuertaDestino(puertaMetroAClinica);
    }

    private static GameObject CrearPiezaClinica(
        Transform parent,
        string nombre,
        ClinicPropVisual.TipoPiezaClinica tipo,
        Vector2 posicion,
        Vector2 tamano,
        int orden,
        bool conColisionSolida = false)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = new Vector3(posicion.x, posicion.y, 0f);

        if (conColisionSolida)
        {
            BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
            col.size = tamano;
        }

        obj.AddComponent<ClinicPropVisual>().Configurar(tipo, tamano, orden);
        return obj;
    }

    private static void CrearMuroClinica(Transform parent, string nombre, Vector2 posicion, Vector2 tamano)
    {
        CrearPiezaClinica(parent, nombre, ClinicPropVisual.TipoPiezaClinica.MuroClinica, posicion, tamano, 1, true);
    }

    private static SubwayFlickerLight CrearLuzQuirurgica(Transform parent, string nombre, Vector2 posicion, Color colorHalo, float semilla)
    {
        GameObject tubo = new GameObject(nombre + "_Tubo");
        tubo.transform.SetParent(parent);
        tubo.transform.position = new Vector3(posicion.x, posicion.y + 1.4f, 0f);
        tubo.AddComponent<SubwayPropVisual>().Configurar(SubwayPropVisual.TipoPieza.TuboFluorescente, new Vector2(2.0f, 0.24f), 4);

        GameObject halo = new GameObject(nombre);
        halo.transform.SetParent(parent);
        halo.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        halo.AddComponent<SubwayPropVisual>().Configurar(SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(8.2f, 6.8f), -3, colorHalo);
        SubwayFlickerLight flicker = halo.AddComponent<SubwayFlickerLight>();
        flicker.Configurar(colorHalo, semilla);
        return flicker;
    }

    private static void CrearHaloPista(Transform parent, string nombre, Vector2 posicion, Color color)
    {
        GameObject halo = new GameObject(nombre);
        halo.transform.SetParent(parent);
        halo.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        halo.AddComponent<SubwayPropVisual>().Configurar(SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(2.8f, 2.8f), 3, color);
    }

    private static SecurityCameraLaser CrearCamaraLaser(
        Transform parent,
        string nombre,
        Vector2 posicion,
        float anguloCentro,
        float amplitud,
        float velocidad,
        float alcance,
        float desfase)
    {
        GameObject camObj = new GameObject(nombre);
        camObj.transform.SetParent(parent);
        camObj.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        SecurityCameraLaser cam = camObj.AddComponent<SecurityCameraLaser>();
        cam.Configurar(anguloCentro, amplitud, velocidad, alcance, desfase);
        return cam;
    }

    private static void CrearMejoraPermanente(
        Transform parent,
        string nombre,
        Vector3 posicion,
        PermanentUpgradeInteractable.TipoMejora tipo,
        string tituloMejora,
        int valorMaximo,
        Color colorHalo,
        string etiquetaTexto)
    {
        CrearHaloPista(parent, nombre + "_Halo", new Vector2(posicion.x, posicion.y), colorHalo);

        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = posicion;
        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.7f, 1.7f);
        col.isTrigger = true;

        PermanentUpgradeInteractable upg = obj.AddComponent<PermanentUpgradeInteractable>();
        upg.Configurar(tipo, tituloMejora, valorMaximo);

        CrearEtiquetaMundo(parent, nombre + "_Label", new Vector2(posicion.x, posicion.y + 1.15f), etiquetaTexto, new Color(colorHalo.r, colorHalo.g, colorHalo.b, 0.95f), 2.15f, 8);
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

        pista.AddComponent<SolidSprite>().Configurar(color, new Vector2(1.2f, 0.85f), false, 5);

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

        obj.AddComponent<SolidSprite>().Configurar(colorVisual, new Vector2(0.85f, 0.75f), false, 6);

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

        enemigo.AddComponent<SolidSprite>().Configurar(colorVisual, new Vector2(1.25f, 1.25f), true, 10);

        EnemySimple enemigoComp = enemigo.AddComponent<EnemySimple>();
        enemigoComp.Configurar(vida, vel, daño, nombre);
        return enemigo;
    }

    private static void CrearDecor(Transform parent, string nombre, Vector2 posicion, Vector2 tamano, Color color, int orden, bool circular = false)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        obj.AddComponent<SolidSprite>().Configurar(color, tamano, circular, orden);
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
            rect.sizeDelta = new Vector2(14f, 2f);
    }
}
