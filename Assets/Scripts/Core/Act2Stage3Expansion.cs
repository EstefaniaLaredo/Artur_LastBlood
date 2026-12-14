using TMPro;
using UnityEngine;

// Expansión automática del ACTO II — ETAPA 3: CASINO & HOTEL "SANGRE REAL" + JEFE 2: SALAZAR "LA VÍBORA"
// 1. Conecta el Andén Noreste del Hub del Metro con el Ascensor Privado al "Casino & Hotel Sangre Real"
//    (desbloqueado en cuanto Artur investiga la Clínica Forense / interroga al Dr. Viktor Kael).
// 2. Construye el gran escenario de lujo Neo-Noir (52m x 30m): Gran Lobby con Alfombra Roja Imperial,
//    Salón de Ruletas y Blackjack, Máquinas Tragamonedas, Lounge Bar "Sangre Real", Despacho Financiero VIP
//    con Caja Fuerte de 4 dígitos (clave real deducible: 2784 -> Libros Contables de Sobornos Policiales) y Suite Ático.
// 3. Añade escoltas trajeados y sicarios encapuchados con rutas de patrulla avanzadas por puntos + suministros tácticos.
// 4. Ubica en la Suite Imperial del fondo al Jefe 2: "Salazar, La Víbora" (veloz, fintas, esquiva atrás y hueco tras fallar patada),
//    quien al caer entrega la "Credencial Policial Cifrada" para infiltrarse en la Comisaría del Distrito Rojo.
public class Act2Stage3Expansion : MonoBehaviour
{
    private const string MarcaVersionCasino = "Casino_Visual_V1_HD";
    private static readonly Vector2 OffsetMetro = new Vector2(0f, 175f);
    private static readonly Vector2 OffsetCasino = new Vector2(0f, 300f);

    public static void AsegurarActo2Etapa3(Transform root)
    {
        if (root == null)
            return;

        GameObject casinoExistente = GameObject.Find("Edificio_Casino_SangreReal_Acto2");
        if (casinoExistente != null)
        {
            if (casinoExistente.transform.Find(MarcaVersionCasino) != null)
            {
                RegistrarPuertaCasinoEnMisiones();
                return;
            }

            casinoExistente.transform.SetParent(null);
            if (Application.isPlaying)
                Destroy(casinoExistente);
            else
                DestroyImmediate(casinoExistente);
        }

        ConstruirCasinoYConexionMetro(root);
    }

    private static void RegistrarPuertaCasinoEnMisiones()
    {
        GameObject pObj = GameObject.Find("Puerta_Metro_A_Casino");
        if (pObj != null)
        {
            Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
            if (mm != null)
                mm.RegistrarPuertaCasino(pObj.GetComponent<DoorTransition>());
        }
    }

    private static void ConstruirCasinoYConexionMetro(Transform root)
    {
        GameObject casino = new GameObject("Edificio_Casino_SangreReal_Acto2");
        casino.transform.SetParent(root);
        Transform tk = casino.transform;

        GameObject marcador = new GameObject(MarcaVersionCasino);
        marcador.transform.SetParent(tk);

        // =====================================================================
        // 1. GRAN ESCENARIO DEL CASINO & HOTEL "SANGRE REAL" (x: -24..28, y: 302..332)
        // =====================================================================
        CrearDecor(tk, "Fondo_Oscuro_Casino", new Vector2(2f, 17f) + OffsetCasino, new Vector2(56f, 34f), new Color(0.025f, 0.015f, 0.025f), -12);
        CrearPiezaCasino(tk, "Suelo_Marmol_Casino", CasinoPropVisual.TipoPiezaCasino.SueloMarmolNegro, new Vector2(2f, 17f) + OffsetCasino, new Vector2(51.4f, 29.2f), -10);

        // Alfombras Rojas Imperiales (Pasillo central Real, Salón de Ruleta, Despacho VIP y Suite de Salazar)
        CrearPiezaCasino(tk, "Alfombra_Pasillo_Real", CasinoPropVisual.TipoPiezaCasino.AlfombraRojaReal, new Vector2(2f, 13.4f) + OffsetCasino, new Vector2(5.4f, 17.6f), -9);
        CrearPiezaCasino(tk, "Alfombra_Salon_Ruleta", CasinoPropVisual.TipoPiezaCasino.AlfombraRojaReal, new Vector2(-13.5f, 14.5f) + OffsetCasino, new Vector2(14.5f, 10.5f), -9);
        CrearPiezaCasino(tk, "Alfombra_Lounge_Bar", CasinoPropVisual.TipoPiezaCasino.AlfombraRojaReal, new Vector2(18.5f, 11.5f) + OffsetCasino, new Vector2(13.0f, 10.0f), -9);
        CrearPiezaCasino(tk, "Alfombra_Despacho_VIP", CasinoPropVisual.TipoPiezaCasino.AlfombraRojaReal, new Vector2(-15.5f, 26.5f) + OffsetCasino, new Vector2(12.0f, 6.4f), -9);
        CrearPiezaCasino(tk, "Alfombra_Suite_Salazar", CasinoPropVisual.TipoPiezaCasino.AlfombraRojaReal, new Vector2(11.5f, 26.8f) + OffsetCasino, new Vector2(24.0f, 6.8f), -9);

        // Muros perimetrales de caoba y oro (52m x 30m, entrada sur en x = 2.0)
        CrearMuroCasino(tk, "Muro_Casino_Norte", new Vector2(2f, 31.6f) + OffsetCasino, new Vector2(52.4f, 0.85f));
        CrearMuroCasino(tk, "Muro_Casino_Sur_Izq", new Vector2(-12.2f, 2.5f) + OffsetCasino, new Vector2(23.6f, 0.85f));
        CrearMuroCasino(tk, "Muro_Casino_Sur_Der", new Vector2(16.2f, 2.5f) + OffsetCasino, new Vector2(23.6f, 0.85f));
        CrearMuroCasino(tk, "Muro_Casino_Sur_Cierre", new Vector2(2f, 1.75f) + OffsetCasino, new Vector2(52.4f, 0.75f));
        CrearMuroCasino(tk, "Muro_Casino_Oeste", new Vector2(-23.8f, 17.0f) + OffsetCasino, new Vector2(0.85f, 29.8f));
        CrearMuroCasino(tk, "Muro_Casino_Este", new Vector2(27.8f, 17.0f) + OffsetCasino, new Vector2(0.85f, 29.8f));

        // Divisiones interiores amplias entre el Salón de Juego, el Despacho VIP (Noroeste) y la Suite Imperial de Salazar (Norte-Este)
        // Despacho VIP Noroeste (x: -23.5 .. -7.5, y: 22.0 .. 31.2) con entrada ancha de 4.6m en x = -13.5
        CrearMuroCasino(tk, "Tabique_VIP_Sur_Izq", new Vector2(-20.0f, 22.0f) + OffsetCasino, new Vector2(7.6f, 0.70f));
        CrearMuroCasino(tk, "Tabique_VIP_Sur_Der", new Vector2(-9.2f, 22.0f) + OffsetCasino, new Vector2(4.4f, 0.70f));
        CrearMuroCasino(tk, "Tabique_VIP_Este", new Vector2(-7.2f, 26.8f) + OffsetCasino, new Vector2(0.70f, 9.6f));

        // Suite Imperial de Salazar (x: -6.8 .. 27.4, y: 22.0 .. 31.2) con gran arco central de 6.0m en x = 2.0
        CrearMuroCasino(tk, "Tabique_Suite_Sur_Izq", new Vector2(-4.1f, 22.0f) + OffsetCasino, new Vector2(5.6f, 0.70f));
        CrearMuroCasino(tk, "Tabique_Suite_Sur_Der", new Vector2(16.4f, 22.0f) + OffsetCasino, new Vector2(22.4f, 0.70f));

        // Columnas Art-Deco de mármol y oro flanqueando la Alfombra Roja Real
        CrearPiezaCasino(tk, "Columna_Oro_1", CasinoPropVisual.TipoPiezaCasino.ColumnaMarmolOro, new Vector2(-3.2f, 8.5f) + OffsetCasino, new Vector2(1.25f, 1.50f), 2, true);
        CrearPiezaCasino(tk, "Columna_Oro_2", CasinoPropVisual.TipoPiezaCasino.ColumnaMarmolOro, new Vector2(7.2f, 8.5f) + OffsetCasino, new Vector2(1.25f, 1.50f), 2, true);
        CrearPiezaCasino(tk, "Columna_Oro_3", CasinoPropVisual.TipoPiezaCasino.ColumnaMarmolOro, new Vector2(-3.2f, 17.5f) + OffsetCasino, new Vector2(1.25f, 1.50f), 2, true);
        CrearPiezaCasino(tk, "Columna_Oro_4", CasinoPropVisual.TipoPiezaCasino.ColumnaMarmolOro, new Vector2(7.2f, 17.5f) + OffsetCasino, new Vector2(1.25f, 1.50f), 2, true);

        // =====================================================================
        // 2. MESAS DE JUEGO, TRAGAMONEDAS, BARRA DE CÓCTELES Y SUITE ÁTICO
        // =====================================================================
        // Gran Salón de Juego Oeste (2 Mesas de Ruleta Imperial + 2 Mesas de Blackjack VIP + Hilera de Tragamonedas)
        CrearPiezaCasino(tk, "Mesa_Ruleta_Imperial_1", CasinoPropVisual.TipoPiezaCasino.MesaRuleta, new Vector2(-15.5f, 16.8f) + OffsetCasino, new Vector2(4.4f, 2.2f), 2, true);
        CrearPiezaCasino(tk, "Mesa_Ruleta_Imperial_2", CasinoPropVisual.TipoPiezaCasino.MesaRuleta, new Vector2(-15.5f, 11.2f) + OffsetCasino, new Vector2(4.4f, 2.2f), 2, true);
        CrearPiezaCasino(tk, "Mesa_Blackjack_1", CasinoPropVisual.TipoPiezaCasino.MesaBlackjackVIP, new Vector2(-8.2f, 15.8f) + OffsetCasino, new Vector2(2.8f, 1.85f), 2, true);
        CrearPiezaCasino(tk, "Mesa_Blackjack_2", CasinoPropVisual.TipoPiezaCasino.MesaBlackjackVIP, new Vector2(-8.2f, 10.6f) + OffsetCasino, new Vector2(2.8f, 1.85f), 2, true);
        CrearPiezaCasino(tk, "Fila_Tragamonedas_Oeste", CasinoPropVisual.TipoPiezaCasino.MaquinaTragamonedas, new Vector2(-22.2f, 14.2f) + OffsetCasino, new Vector2(1.35f, 7.6f), 2, true);

        // Lounge Bar "Sangre Real" y Reservado Este
        CrearPiezaCasino(tk, "Barra_Coctel_SangreReal", CasinoPropVisual.TipoPiezaCasino.BarraCoctel, new Vector2(19.5f, 18.2f) + OffsetCasino, new Vector2(9.2f, 1.55f), 2, true);
        CrearPiezaCasino(tk, "Sillon_Lounge_1", CasinoPropVisual.TipoPiezaCasino.SillonTerciopelo, new Vector2(14.5f, 11.5f) + OffsetCasino, new Vector2(3.4f, 1.35f), 2, true);
        CrearPiezaCasino(tk, "Sillon_Lounge_2", CasinoPropVisual.TipoPiezaCasino.SillonTerciopelo, new Vector2(22.5f, 11.5f) + OffsetCasino, new Vector2(3.4f, 1.35f), 2, true);
        CrearPiezaCasino(tk, "Mesa_Blackjack_VIP_Este", CasinoPropVisual.TipoPiezaCasino.MesaBlackjackVIP, new Vector2(18.5f, 6.8f) + OffsetCasino, new Vector2(3.2f, 1.95f), 2, true);

        // Despacho Financiero VIP (Noroeste)
        CrearPiezaCasino(tk, "Escritorio_Financiero_VIP", CasinoPropVisual.TipoPiezaCasino.EscritorioVIP, new Vector2(-17.8f, 26.5f) + OffsetCasino, new Vector2(3.8f, 1.55f), 2, true);
        CrearPiezaCasino(tk, "Sillon_Despacho_VIP", CasinoPropVisual.TipoPiezaCasino.SillonTerciopelo, new Vector2(-11.2f, 26.5f) + OffsetCasino, new Vector2(2.8f, 1.25f), 2, true);

        // Suite Imperial de Salazar "La Víbora" (Norte-Este, con ventanales panorámicos al horizonte neón)
        CrearPiezaCasino(tk, "Ventanal_Atico_1", CasinoPropVisual.TipoPiezaCasino.VentanalAticoNeon, new Vector2(5.5f, 31.15f) + OffsetCasino, new Vector2(7.5f, 1.05f), 3);
        CrearPiezaCasino(tk, "Ventanal_Atico_2", CasinoPropVisual.TipoPiezaCasino.VentanalAticoNeon, new Vector2(17.5f, 31.15f) + OffsetCasino, new Vector2(7.5f, 1.05f), 3);
        CrearPiezaCasino(tk, "Sillon_Suite_Izq", CasinoPropVisual.TipoPiezaCasino.SillonTerciopelo, new Vector2(-1.5f, 28.5f) + OffsetCasino, new Vector2(3.6f, 1.35f), 2, true);
        CrearPiezaCasino(tk, "Sillon_Suite_Der", CasinoPropVisual.TipoPiezaCasino.SillonTerciopelo, new Vector2(23.5f, 28.5f) + OffsetCasino, new Vector2(3.6f, 1.35f), 2, true);
        CrearPiezaCasino(tk, "Escritorio_Salazar_Suite", CasinoPropVisual.TipoPiezaCasino.EscritorioVIP, new Vector2(22.5f, 24.5f) + OffsetCasino, new Vector2(3.8f, 1.50f), 2, true);

        // Luces cálidas doradas y carmesí (candelabros radiales suaves)
        CrearHaloCasino(tk, "Luz_Lobby_Oro", new Vector2(2f, 8.0f) + OffsetCasino, new Vector2(10f, 8f), new Color(1f, 0.78f, 0.28f, 0.22f));
        CrearHaloCasino(tk, "Luz_Ruletas_Carmesi", new Vector2(-14.5f, 14.2f) + OffsetCasino, new Vector2(13f, 10f), new Color(0.96f, 0.24f, 0.30f, 0.18f));
        CrearHaloCasino(tk, "Luz_Bar_Oro", new Vector2(19.0f, 14.5f) + OffsetCasino, new Vector2(12f, 9f), new Color(1f, 0.72f, 0.22f, 0.20f));
        CrearHaloCasino(tk, "Luz_Despacho_VIP", new Vector2(-15.0f, 27.0f) + OffsetCasino, new Vector2(9f, 7f), new Color(1f, 0.82f, 0.32f, 0.20f));
        CrearHaloCasino(tk, "Luz_Suite_Salazar", new Vector2(12.0f, 26.8f) + OffsetCasino, new Vector2(16f, 8.5f), new Color(0.98f, 0.20f, 0.28f, 0.22f));

        // Cámara láser protegiendo la entrada al Despacho VIP + Caja Eléctrica de servicio en el rincón Suroeste
        SecurityCameraLaser camVIP = CrearCamaraLaser(tk, "Camara_Laser_DespachoVIP", new Vector2(-13.5f, 21.3f) + OffsetCasino, 180f, 44f, 1.18f, 6.8f);
        GameObject cajaCasinoObj = new GameObject("Caja_Electrica_Casino");
        cajaCasinoObj.transform.SetParent(tk);
        cajaCasinoObj.transform.position = new Vector3(-21.8f, 5.2f + OffsetCasino.y, 0f);
        BoxCollider2D colCaja = cajaCasinoObj.AddComponent<BoxCollider2D>();
        colCaja.size = new Vector2(2.0f, 2.0f);
        colCaja.isTrigger = true;
        cajaCasinoObj.AddComponent<ElectricalBoxInteractable>().Configurar(
            "Cuadro Eléctrico — Seguridad VIP del Casino",
            new SecurityCameraLaser[] { camVIP }
        );
        CrearEtiquetaMundo(tk, "Label_CajaCasino", new Vector2(-19.5f, 6.6f) + OffsetCasino, "⚡ [E] CAJA ELÉCTRICA VIP", new Color(1f, 0.84f, 0.28f, 0.85f), 2.15f);

        CrearEtiquetaMundo(tk, "Label_Lobby_Casino", new Vector2(2f, 5.8f) + OffsetCasino, "CASINO & HOTEL \"SANGRE REAL\"", new Color(1f, 0.82f, 0.32f, 0.82f), 3.0f);
        CrearEtiquetaMundo(tk, "Label_Salon_Juego", new Vector2(-14.5f, 20.4f) + OffsetCasino, "SALÓN IMPERIAL DE RULETA", new Color(1f, 0.78f, 0.34f, 0.75f), 2.45f);
        CrearEtiquetaMundo(tk, "Label_Lounge_Bar", new Vector2(19.5f, 20.4f) + OffsetCasino, "LOUNGE BAR \"RESERVA REAL\"", new Color(1f, 0.55f, 0.58f, 0.78f), 2.45f);
        CrearEtiquetaMundo(tk, "Label_DespachoVIP", new Vector2(-13.5f, 23.2f) + OffsetCasino, "DESPACHO FINANCIERO VIP", new Color(1f, 0.85f, 0.35f, 0.82f), 2.4f);
        CrearEtiquetaMundo(tk, "Label_SuiteSalazar", new Vector2(2.0f, 23.3f) + OffsetCasino, "SUITE IMPERIAL — SALAZAR \"LA VÍBORA\"", new Color(1f, 0.35f, 0.40f, 0.90f), 2.65f);

        // =====================================================================
        // 3. PISTAS DEL ACERTIJO DE LA CAJA FUERTE VIP (CLAVE REAL: 2784)
        // =====================================================================
        // Pista 1 (en el Salón de Ruletas Oeste): explica la regla de los 4 dígitos (Número trucado de Ruleta + Año de Reserva)
        CrearHaloCasino(tk, "Halo_Pista_ReglaCaja", new Vector2(-20.5f, 18.8f) + OffsetCasino, new Vector2(2.8f, 2.8f), new Color(1f, 0.82f, 0.25f, 0.32f));
        CrearPista(
            tk,
            "Pista_Casino_NotaJefeSala",
            new Vector3(-20.5f, 18.8f + OffsetCasino.y, 0f),
            "Esquela Cifrada del Jefe de Sala",
            "Nota confidencial hallada junto a las ruletas: 'Salazar actualizó la combinación de 4 dígitos de la Caja Fuerte VIP: usa primero los 2 dígitos del Número Ganador fijo trucado esta noche en la Ruleta Imperial, seguidos de las 2 últimas cifras del Año de Reserva del vino exclusivo del Consejo'.",
            "Salón de Ruleta — Casino Sangre Real",
            "Esta misma noche",
            new Color(0.96f, 0.78f, 0.24f)
        );

        // Pista 2 (tras la Barra de Cócteles Sureste): contiene el número trucado (27) y la cosecha (1984 -> 84)
        CrearHaloCasino(tk, "Halo_Pista_BodegaRuleta", new Vector2(24.5f, 16.0f) + OffsetCasino, new Vector2(2.8f, 2.8f), new Color(0.98f, 0.38f, 0.44f, 0.32f));
        CrearPista(
            tk,
            "Pista_Casino_BitacoraRuletaYBodega",
            new Vector3(24.5f, 16.0f + OffsetCasino.y, 0f),
            "Bitácora de Trucaje y Bodega Imperial",
            "Libro privado del sumiller y croupier jefe: '1) El electroimán bajo la Ruleta Imperial queda fijado en el 27 Rojo para blanquear las apuestas de la policía. 2) Subir a la suite de Salazar únicamente botellas Gran Reserva cosecha 1984'.",
            "Lounge Bar — Casino Sangre Real",
            "Registro nocturno VIP",
            new Color(0.95f, 0.35f, 0.42f)
        );

        // Pista 3 (sobre el Escritorio VIP Noroeste): contexto narrativo hacia la Comisaría y Elena Vega
        CrearHaloCasino(tk, "Halo_Pista_AuditoriaVega", new Vector2(-17.8f, 24.4f) + OffsetCasino, new Vector2(2.6f, 2.6f), new Color(0.48f, 0.88f, 1f, 0.30f));
        CrearPista(
            tk,
            "Pista_Casino_AlertaElenaVega",
            new Vector3(-17.8f, 24.4f + OffsetCasino.y, 0f),
            "Aviso Urgente: Inspectora Elena Vega",
            "Informe interceptado por Salazar: 'Comisario Krov: su subordinada, la Inspectora Elena Vega, está rastreando nuestros pagos y el caso de la hija de Artur Jones. Relegadla a los calabozos de la Comisaría del Distrito Rojo; los libros originales siguen bajo llave en mi Caja Fuerte VIP'.",
            "Despacho Financiero VIP — Casino",
            "Hace 48 horas",
            new Color(0.48f, 0.88f, 0.98f)
        );

        // =====================================================================
        // 4. CAJA FUERTE VIP DE 4 DÍGITOS (CLAVE REAL: 2784 -> LIBROS DE SOBORNOS)
        // =====================================================================
        GameObject botinCajaFuerte = new GameObject("Botin_Interior_CajaFuerteVIP");
        botinCajaFuerte.transform.SetParent(tk);
        CrearRecurso(botinCajaFuerte.transform, "Botiquin_CajaFuerte_VIP", new Vector3(-12.2f, 29.2f + OffsetCasino.y, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Élite de Salazar");
        CrearRecurso(botinCajaFuerte.transform, "Municion_CajaFuerte_VIP", new Vector3(-18.2f, 29.2f + OffsetCasino.y, 0f), ResourcePickup.TipoRecurso.Municion, 12, "Munición 9mm Punta Hueca VIP");

        GameObject cajaFuerteObj = new GameObject("Caja_Fuerte_VIP_Casino_Keypad");
        cajaFuerteObj.transform.SetParent(tk);
        cajaFuerteObj.transform.position = new Vector3(-15.2f, 30.3f + OffsetCasino.y, 0f);
        BoxCollider2D colSafe = cajaFuerteObj.AddComponent<BoxCollider2D>();
        colSafe.size = new Vector2(2.8f, 2.0f);
        colSafe.isTrigger = true;
        cajaFuerteObj.AddComponent<CasinoPropVisual>().Configurar(CasinoPropVisual.TipoPiezaCasino.CajaFuerteVIP, new Vector2(2.5f, 1.75f), 4);

        GameObject ledSafeObj = new GameObject("LED_CajaFuerte_VIP");
        ledSafeObj.transform.SetParent(tk);
        ledSafeObj.transform.position = new Vector3(-13.6f, 30.4f + OffsetCasino.y, 0f);
        ledSafeObj.AddComponent<SolidSprite>().Configurar(Color.white, new Vector2(0.38f, 0.38f), true, 6);
        SpriteRenderer srLedSafe = ledSafeObj.GetComponent<SpriteRenderer>();
        if (srLedSafe != null)
            srLedSafe.color = new Color(0.98f, 0.16f, 0.16f, 1f);

        TextMeshPro labelSafe = CrearEtiquetaMundo(tk, "Label_CajaFuerte_VIP", new Vector2(-15.2f, 32.15f) + OffsetCasino, "[E] CAJA FUERTE VIP (TECLADO 4 DÍGITOS)", new Color(1f, 0.84f, 0.28f, 0.95f), 2.45f);

        KeypadDoorInteractable keypadSafe = cajaFuerteObj.AddComponent<KeypadDoorInteractable>();
        keypadSafe.Configurar(
            "Caja Fuerte Acorazada VIP — Salazar",
            "Combinación de 4 dígitos — Deduce la clave en las salas del Casino [J]",
            "2784",
            null,
            srLedSafe,
            null,
            "Caja Fuerte VIP abierta (Libros Contables de Sobornos Policiales recuperados)",
            null,
            labelSafe
        );
        keypadSafe.ConfigurarRecompensaCajaFuerte(
            "Libros Contables de Sobornos a la Policía",
            "Contabilidad negra original de Salazar 'La Víbora': registra pagos mensuales de 250.000$ directamente al Comisario Krov en la Comisaría del Distrito Rojo a cambio de encubrir el asalto a la casa de Artur Jones y destruir las pruebas balísticas del asesinato de Mila.",
            "Caja Fuerte VIP — Casino Sangre Real",
            botinCajaFuerte
        );

        // =====================================================================
        // 5. GUARDIAS TRAJEADOS Y ENCAPUCHADOS CON RUTAS AVANZADAS + SUMINISTROS
        // =====================================================================
        CrearRecurso(tk, "Municion_Casino_Tragamonedas", new Vector3(-21.8f, 19.8f + OffsetCasino.y, 0f), ResourcePickup.TipoRecurso.Municion, 10, "Munición 9mm de Seguridad VIP");
        CrearRecurso(tk, "Botiquin_Casino_LoungeEste", new Vector3(25.2f, 5.5f + OffsetCasino.y, 0f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Reserva VIP");

        // Guardia 1 (Encapuchado veloz): circuito rectangular alrededor de las dos Mesas de Ruleta Imperial
        EnemySimple g1 = CrearEnemigo(tk, "Encapuchado_Casino_Ruletas", new Vector3(-19.5f, 14.0f + OffsetCasino.y, 0f), 5, 2.55f, 1);
        g1.ConfigurarRutaPatrulla(new Vector2[]
        {
            new Vector2(-19.5f, 8.6f) + OffsetCasino,
            new Vector2(-11.2f, 8.6f) + OffsetCasino,
            new Vector2(-11.2f, 19.5f) + OffsetCasino,
            new Vector2(-19.5f, 19.5f) + OffsetCasino
        }, 0.98f);

        // Guardia 2 (Escolta Trajeado pesado): patrulla larga en L por la Alfombra Roja Real y puerta del Despacho VIP
        EnemySimple g2 = CrearEnemigo(tk, "Trajeado_Casino_AlfombraReal", new Vector3(2.0f, 14.0f + OffsetCasino.y, 0f), 6, 2.45f, 1);
        g2.ConfigurarRutaPatrulla(new Vector2[]
        {
            new Vector2(2.0f, 9.5f) + OffsetCasino,
            new Vector2(2.0f, 19.6f) + OffsetCasino,
            new Vector2(-12.5f, 19.6f) + OffsetCasino,
            new Vector2(2.0f, 19.6f) + OffsetCasino
        }, 0.95f);

        // Guardia 3 (Encapuchado veloz): circuito por el Lounge Bar "Sangre Real" y mesas VIP del Este
        EnemySimple g3 = CrearEnemigo(tk, "Encapuchado_Casino_LoungeBar", new Vector3(14.0f, 15.2f + OffsetCasino.y, 0f), 5, 2.55f, 1);
        g3.ConfigurarRutaPatrulla(new Vector2[]
        {
            new Vector2(11.5f, 15.2f) + OffsetCasino,
            new Vector2(25.2f, 15.2f) + OffsetCasino,
            new Vector2(25.2f, 9.2f) + OffsetCasino,
            new Vector2(11.5f, 9.2f) + OffsetCasino
        }, 1.0f);

        // Guardia 4 (Escolta Trajeado de Élite): custodia el interior del Despacho Financiero VIP sin chocar con el escritorio
        EnemySimple g4 = CrearEnemigo(tk, "Trajeado_Casino_CustodioCaja", new Vector3(-14.5f, 27.5f + OffsetCasino.y, 0f), 6, 2.40f, 1);
        g4.ConfigurarRutaPatrulla(new Vector2[]
        {
            new Vector2(-9.6f, 24.2f) + OffsetCasino,
            new Vector2(-14.6f, 24.2f) + OffsetCasino,
            new Vector2(-14.6f, 28.4f) + OffsetCasino,
            new Vector2(-14.6f, 24.2f) + OffsetCasino
        }, 0.92f);

        // =====================================================================
        // 6. JEFE DE ZONA 2 EN LA SUITE IMPERIAL: SALAZAR "LA VÍBORA"
        // =====================================================================
        CrearHaloCasino(tk, "Aura_Jefe_Salazar", new Vector2(13.5f, 26.8f) + OffsetCasino, new Vector2(5.5f, 4.2f), new Color(0.95f, 0.16f, 0.24f, 0.28f));
        EnemySimple salazar = CrearEnemigo(tk, "Jefe_Salazar_LaVibora", new Vector3(13.5f, 26.8f + OffsetCasino.y, 0f), 8, 2.75f, 2);
        salazar.ConfigurarRecompensaJefe(
            "Credencial Policial Cifrada (Comisaría Distrito Rojo)",
            "Tarjeta magnética de alto rango arrebatada a Salazar 'La Víbora' tras derrotarlo en su suite. Otorga acceso directo desde el Metro hacia la Comisaría del Distrito Rojo, donde opera el Comisario corrupto Krov y donde tienen retenida a la Inspectora Elena Vega.",
            "Suite Imperial — Casino Sangre Real"
        );
        CrearEtiquetaMundo(tk, "Label_Boss_Salazar", new Vector2(13.5f, 28.85f) + OffsetCasino, "★ JEFE: SALAZAR \"LA VÍBORA\" ★", new Color(1f, 0.32f, 0.36f, 0.96f), 2.75f, 14);

        // =====================================================================
        // 7. CONEXIÓN BIDIRECCIONAL ESTACIÓN DE METRO <-> CASINO SANGRE REAL
        // =====================================================================
        GameObject spawnCasinoEntrada = new GameObject("Spawn_Casino_Entrada");
        spawnCasinoEntrada.transform.SetParent(tk);
        spawnCasinoEntrada.transform.position = new Vector3(2f, 4.6f + OffsetCasino.y, 0f);

        Vector2 camCasinoMin = new Vector2(-24.5f, 1.5f) + OffsetCasino;
        Vector2 camCasinoMax = new Vector2(28.5f, 32.5f) + OffsetCasino;
        Vector2 camMetroMin = new Vector2(-20f, 3f) + OffsetMetro;
        Vector2 camMetroMax = new Vector2(24f, 29.5f) + OffsetMetro;

        GameObject metroObj = GameObject.Find("Edificio_Estacion_Metro_Acto2");
        Transform padreMetro = metroObj != null ? metroObj.transform : root;

        // Limpiar puerta previa en el Metro si se reconstruye
        Transform viejaPuertaMetro = padreMetro.Find("Puerta_Metro_A_Casino");
        if (viejaPuertaMetro != null)
        {
            viejaPuertaMetro.SetParent(null);
            if (Application.isPlaying) Destroy(viejaPuertaMetro.gameObject);
            else DestroyImmediate(viejaPuertaMetro.gameObject);
        }

        Transform spawnMetroDesdeCasino = padreMetro.Find("Spawn_Metro_DesdeCasino");
        if (spawnMetroDesdeCasino == null)
        {
            GameObject spM = new GameObject("Spawn_Metro_DesdeCasino");
            spM.transform.SetParent(padreMetro);
            spM.transform.position = new Vector3(19.6f, 25.0f + OffsetMetro.y, 0f);
            spawnMetroDesdeCasino = spM.transform;
        }

        // Ascensor Privado Dorado/Carmesí en el Andén Noreste del Metro (x = 22.0, y = 25.0 + OffsetMetro)
        CrearHaloCasino(padreMetro, "Halo_Ascensor_Casino_Metro", new Vector2(21.8f, 25.0f) + OffsetMetro, new Vector2(4.6f, 4.6f), new Color(0.98f, 0.24f, 0.32f, 0.26f));
        GameObject puertaMetroACasinoObj = new GameObject("Puerta_Metro_A_Casino");
        puertaMetroACasinoObj.transform.SetParent(padreMetro);
        puertaMetroACasinoObj.transform.position = new Vector3(22.1f, 25.0f + OffsetMetro.y, 0f);
        BoxCollider2D colMC = puertaMetroACasinoObj.AddComponent<BoxCollider2D>();
        colMC.size = new Vector2(2.2f, 2.4f);
        colMC.isTrigger = true;
        puertaMetroACasinoObj.AddComponent<SolidSprite>().Configurar(new Color(0.78f, 0.16f, 0.24f), new Vector2(1.8f, 2.2f), false, 4);

        DoorTransition puertaMetroACasino = puertaMetroACasinoObj.AddComponent<DoorTransition>();
        puertaMetroACasino.Configurar(
            "Casino & Hotel Sangre Real",
            spawnCasinoEntrada.transform,
            LocationID.CasinoSangreReal,
            camCasinoMin,
            camCasinoMax,
            true,
            "Ascensor VIP bloqueado. Investiga primero la Clínica Forense del Dr. Kael para descubrir el paradero de Salazar."
        );
        CrearEtiquetaMundo(padreMetro, "Label_Puerta_Metro_Casino", new Vector2(18.6f, 26.85f) + OffsetMetro, "★ [E] ASCENSOR VIP: CASINO SANGRE REAL", new Color(1f, 0.78f, 0.30f, 0.95f), 2.35f, 7);

        // Puerta de salida en el Lobby Sur del Casino -> Regreso al Hub del Metro
        GameObject puertaCasinoAMetroObj = new GameObject("Puerta_Casino_A_Metro");
        puertaCasinoAMetroObj.transform.SetParent(tk);
        puertaCasinoAMetroObj.transform.position = new Vector3(2f, 2.95f + OffsetCasino.y, 0f);
        BoxCollider2D colCM = puertaCasinoAMetroObj.AddComponent<BoxCollider2D>();
        colCM.size = new Vector2(3.0f, 1.6f);
        colCM.isTrigger = true;
        puertaCasinoAMetroObj.AddComponent<SolidSprite>().Configurar(new Color(0.82f, 0.64f, 0.18f), new Vector2(2.6f, 1.55f), false, 3);

        DoorTransition puertaCasinoAMetro = puertaCasinoAMetroObj.AddComponent<DoorTransition>();
        puertaCasinoAMetro.Configurar(
            "Estación de Metro Abandonada",
            spawnMetroDesdeCasino,
            LocationID.EstacionMetro,
            camMetroMin,
            camMetroMax,
            false
        );
        CrearEtiquetaMundo(tk, "Label_Salida_Casino", new Vector2(2f, 1.45f) + OffsetCasino, "[E] BAJAR AL HUB DE LA ESTACIÓN DE METRO", new Color(1f, 0.84f, 0.36f, 0.92f), 2.6f);

        Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
        if (mm != null)
            mm.RegistrarPuertaCasino(puertaMetroACasino);
    }

    private static GameObject CrearPiezaCasino(
        Transform parent,
        string nombre,
        CasinoPropVisual.TipoPiezaCasino tipo,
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

        obj.AddComponent<CasinoPropVisual>().Configurar(tipo, tamano, orden);
        return obj;
    }

    private static void CrearMuroCasino(Transform parent, string nombre, Vector2 posicion, Vector2 tamano)
    {
        CrearPiezaCasino(parent, nombre, CasinoPropVisual.TipoPiezaCasino.MuroCaobaOro, posicion, tamano, 1, true);
    }

    private static void CrearHaloCasino(Transform parent, string nombre, Vector2 posicion, Vector2 tamano, Color color)
    {
        GameObject halo = new GameObject(nombre);
        halo.transform.SetParent(parent);
        halo.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        halo.AddComponent<SubwayPropVisual>().Configurar(SubwayPropVisual.TipoPieza.HaloLuzRadial, tamano, -3, color);
    }

    private static SecurityCameraLaser CrearCamaraLaser(
        Transform parent,
        string nombre,
        Vector2 posicion,
        float anguloCentro,
        float amplitud,
        float velocidad,
        float alcance)
    {
        GameObject camObj = new GameObject(nombre);
        camObj.transform.SetParent(parent);
        camObj.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        SecurityCameraLaser cam = camObj.AddComponent<SecurityCameraLaser>();
        cam.Configurar(anguloCentro, amplitud, velocidad, alcance, 0.9f);
        return cam;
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

    private static EnemySimple CrearEnemigo(Transform parent, string nombre, Vector3 posicion, int vida, float vel, int daño)
    {
        GameObject enemigo = new GameObject(nombre);
        enemigo.transform.SetParent(parent);
        enemigo.transform.position = posicion;

        CircleCollider2D collider = enemigo.AddComponent<CircleCollider2D>();
        collider.radius = 0.48f;

        enemigo.AddComponent<SolidSprite>().Configurar(new Color(0.75f, 0.16f, 0.20f), new Vector2(1.25f, 1.25f), true, 10);

        EnemySimple enemigoComp = enemigo.AddComponent<EnemySimple>();
        enemigoComp.Configurar(vida, vel, daño, nombre);
        return enemigoComp;
    }

    private static void CrearDecor(Transform parent, string nombre, Vector2 posicion, Vector2 tamano, Color color, int orden)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(parent);
        obj.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        obj.AddComponent<SolidSprite>().Configurar(color, tamano, false, orden);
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
            rect.sizeDelta = new Vector2(15f, 2f);
        return tmp;
    }
}
