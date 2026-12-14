using UnityEngine;

// ACTO II — ETAPA 5: EL MATADERO FRIGORÍFICO + JEFE 3: COMISARIO KROV
// Cámara Fría (Oeste), Sala de Faena con cinta transportadora (Este), Oficina del Capataz (Noroeste) y la Arena de Krov (Norte).
// Niebla fría, cámaras láser, caja eléctrica, guardias pesados, 3 pistas sobre las desapariciones y el Jefe con blindaje pesado.
public class Act2Stage5Expansion : MonoBehaviour
{
    private const string Marca = "Matadero_Visual_V3";
    private static readonly Vector2 OffM = new Vector2(0f, 175f);
    private static readonly Vector2 Off = new Vector2(0f, 430f);

    private static Vector2 P(float x, float y) { return new Vector2(x, y) + Off; }

    public static void AsegurarActo2Etapa5(Transform root)
    {
        if (root == null) return;
        GameObject ex = GameObject.Find("Edificio_Matadero_Acto2");
        if (ex != null)
        {
            if (ex.transform.Find(Marca) != null)
            {
                GameObject p = GameObject.Find("Puerta_Metro_A_Matadero");
                Phase2MissionManager mm0 = FindAnyObjectByType<Phase2MissionManager>();
                if (p != null && mm0 != null) mm0.RegistrarPuertaMatadero(p.GetComponent<DoorTransition>());
                return;
            }
            Act2BuildHelpers.Destruir(ex);
        }
        Construir(root);
    }

    private static void Construir(Transform root)
    {
        GameObject edificio = new GameObject("Edificio_Matadero_Acto2");
        edificio.transform.SetParent(root);
        Transform tm = edificio.transform;
        new GameObject(Marca).transform.SetParent(tm);

        Act2BuildHelpers.Decor(tm, "Fondo_Matadero", P(2f, 16.2f), new Vector2(46f, 29f), new Color(0.015f, 0.02f, 0.03f), -12);
        Act2BuildHelpers.Pieza(tm, "Suelo_Matadero", DistrictPropVisual.Tipo.SueloIndustrial, P(2f, 16.2f), new Vector2(42.4f, 25.4f), -10);

        var M = DistrictPropVisual.Tipo.MuroFrigorifico;
        Act2BuildHelpers.Muro(tm, "Muro_Mat_Norte", M, P(2f, 29.2f), new Vector2(43.2f, 0.85f));
        Act2BuildHelpers.Muro(tm, "Muro_Mat_Sur_Izq", M, P(-9.5f, 4.2f), new Vector2(19.4f, 0.85f));
        Act2BuildHelpers.Muro(tm, "Muro_Mat_Sur_Der", M, P(13.5f, 4.2f), new Vector2(19.4f, 0.85f));
        Act2BuildHelpers.Muro(tm, "Muro_Mat_Sur_Cierre", M, P(2f, 3.45f), new Vector2(43.2f, 0.75f));
        Act2BuildHelpers.Muro(tm, "Muro_Mat_Oeste", M, P(-19.3f, 16.2f), new Vector2(0.85f, 26f));
        Act2BuildHelpers.Muro(tm, "Muro_Mat_Este", M, P(23.3f, 16.2f), new Vector2(0.85f, 26f));

        // Cámara Fría (Oeste): una sola entrada sur
        Act2BuildHelpers.Muro(tm, "Camara_Fria_Sur_A", M, P(-16.9f, 11.8f), new Vector2(4.2f, 0.7f));
        Act2BuildHelpers.Muro(tm, "Camara_Fria_Sur_B", M, P(-10.15f, 11.8f), new Vector2(2.3f, 0.7f));
        Act2BuildHelpers.Muro(tm, "Camara_Fria_Este", M, P(-8.7f, 16f), new Vector2(0.7f, 8.4f));
        Act2BuildHelpers.Muro(tm, "Camara_Fria_Norte", M, P(-13.85f, 20.2f), new Vector2(10.3f, 0.7f));
        // Sala de Faena (Este)
        Act2BuildHelpers.Muro(tm, "Faena_Sur_A", M, P(20.9f, 11.8f), new Vector2(4.2f, 0.7f));
        Act2BuildHelpers.Muro(tm, "Faena_Sur_B", M, P(14.15f, 11.8f), new Vector2(2.3f, 0.7f));
        Act2BuildHelpers.Muro(tm, "Faena_Oeste", M, P(12.7f, 16f), new Vector2(0.7f, 8.4f));
        Act2BuildHelpers.Muro(tm, "Faena_Norte", M, P(17.85f, 20.2f), new Vector2(10.3f, 0.7f));
        // Oficina del Capataz (Noroeste)
        Act2BuildHelpers.Muro(tm, "Oficina_Sur_A", M, P(-16.5f, 22.4f), new Vector2(5f, 0.7f));
        Act2BuildHelpers.Muro(tm, "Oficina_Sur_B", M, P(-8f, 22.4f), new Vector2(4f, 0.7f));
        Act2BuildHelpers.Muro(tm, "Oficina_Este", M, P(-5.8f, 25.5f), new Vector2(0.7f, 6.2f));

        // Mobiliario industrial (Cinta ubicada a la derecha con pasillo libre para entrar y recoger la pista)
        Act2BuildHelpers.Pieza(tm, "Rieles_Ganchos_Pasillo", DistrictPropVisual.Tipo.RielGanchos, P(2f, 15.5f), new Vector2(14f, 1.4f), 4);
        Act2BuildHelpers.Pieza(tm, "Rieles_Ganchos_Camara", DistrictPropVisual.Tipo.RielGanchos, P(-13.8f, 18.4f), new Vector2(9f, 1.4f), 4);
        Act2BuildHelpers.Pieza(tm, "Rieles_Ganchos_Faena", DistrictPropVisual.Tipo.RielGanchos, P(17.8f, 18.4f), new Vector2(9f, 1.4f), 4);
        Act2BuildHelpers.Pieza(tm, "Cinta_Faena", DistrictPropVisual.Tipo.CintaTransportadora, P(20.6f, 15.6f), new Vector2(1.45f, 5.2f), 2, true);
        Act2BuildHelpers.Pieza(tm, "Cajas_Camara_1", DistrictPropVisual.Tipo.CajasCarne, P(-17.2f, 14f), new Vector2(2.2f, 1.6f), 2, true);
        Act2BuildHelpers.Pieza(tm, "Cajas_Camara_2", DistrictPropVisual.Tipo.CajasCarne, P(-10.4f, 18.6f), new Vector2(2f, 1.6f), 2, true);
        Act2BuildHelpers.Pieza(tm, "Cajas_Faena_1", DistrictPropVisual.Tipo.CajasCarne, P(14.5f, 18.8f), new Vector2(2.1f, 1.6f), 2, true);
        Act2BuildHelpers.Pieza(tm, "Puerta_Fria_Camara", DistrictPropVisual.Tipo.PuertaFrigorifica, P(-13.8f, 19.6f), new Vector2(2.6f, 1.0f), 3);
        Act2BuildHelpers.Pieza(tm, "Puerta_Fria_Faena", DistrictPropVisual.Tipo.PuertaFrigorifica, P(17.8f, 19.6f), new Vector2(2.6f, 1.0f), 3);
        Act2BuildHelpers.Pieza(tm, "Escritorio_Capataz", DistrictPropVisual.Tipo.EscritorioPolicia, P(-12.5f, 27.2f), new Vector2(3.8f, 1.5f), 2, true);
        Act2BuildHelpers.Pieza(tm, "Cajas_Arena_1", DistrictPropVisual.Tipo.CajasCarne, P(-3.0f, 26.8f), new Vector2(2.2f, 1.6f), 2, true);
        Act2BuildHelpers.Pieza(tm, "Cajas_Arena_2", DistrictPropVisual.Tipo.CajasCarne, P(7.4f, 26.8f), new Vector2(2.2f, 1.6f), 2, true);

        // Rejillas de drenaje y sombras ambientales en el suelo para mayor profundidad
        Act2BuildHelpers.Decor(tm, "Drenaje_Pasillo", P(2f, 13.5f), new Vector2(10f, 1.1f), new Color(0.03f, 0.04f, 0.05f, 0.72f), -8);
        Act2BuildHelpers.Decor(tm, "Drenaje_Faena", P(16.6f, 15.2f), new Vector2(1.1f, 5.2f), new Color(0.04f, 0.03f, 0.04f, 0.72f), -8);
        Act2BuildHelpers.Decor(tm, "Alfombra_Capataz", P(-12.5f, 25.8f), new Vector2(6.5f, 3.8f), new Color(0.14f, 0.09f, 0.07f, 0.55f), -8);

        // Niebla fría baja + luces
        Color niebla = new Color(0.78f, 0.92f, 1f, 0.12f);
        Act2BuildHelpers.Halo(tm, "Niebla_Entrada", P(2f, 8f), new Vector2(16f, 6f), niebla);
        Act2BuildHelpers.Halo(tm, "Niebla_Camara", P(-13.5f, 15f), new Vector2(11f, 7f), niebla);
        Act2BuildHelpers.Halo(tm, "Niebla_Faena", P(17.8f, 15f), new Vector2(11f, 7f), niebla);
        Act2BuildHelpers.Halo(tm, "Niebla_Pasillo", P(2f, 18f), new Vector2(15f, 8f), niebla);
        Act2BuildHelpers.Halo(tm, "Niebla_Arena", P(2f, 25f), new Vector2(17f, 7f), new Color(0.80f, 0.92f, 1f, 0.14f));
        Act2BuildHelpers.LuzParpadeante(tm, "Luz_Mat_Entrada", P(2f, 7f), new Color(0.60f, 0.85f, 1f, 0.20f), 0.9f);
        Act2BuildHelpers.LuzParpadeante(tm, "Luz_Mat_Camara", P(-13.5f, 15.5f), new Color(0.65f, 0.90f, 1f, 0.18f), 2.4f);
        Act2BuildHelpers.LuzParpadeante(tm, "Luz_Mat_Faena", P(17.8f, 16f), new Color(1f, 0.55f, 0.35f, 0.16f), 3.7f);
        Act2BuildHelpers.LuzParpadeante(tm, "Luz_Mat_Arena", P(2f, 25f), new Color(1f, 0.25f, 0.25f, 0.20f), 5.2f);

        Act2BuildHelpers.Etiqueta(tm, "Label_Matadero", P(2f, 5.9f), "EL MATADERO FRIGORÍFICO", new Color(0.75f, 0.90f, 1f, 0.85f), 2.9f);
        Act2BuildHelpers.Etiqueta(tm, "Label_CamaraFria", P(-13.8f, 20.9f), "CÁMARA FRÍA", new Color(0.75f, 0.92f, 1f, 0.85f), 2.3f);
        Act2BuildHelpers.Etiqueta(tm, "Label_Faena", P(17.8f, 20.9f), "SALA DE FAENA", new Color(1f, 0.75f, 0.55f, 0.85f), 2.3f);
        Act2BuildHelpers.Etiqueta(tm, "Label_Capataz", P(-12f, 29.6f), "OFICINA DEL CAPATAZ", new Color(1f, 0.85f, 0.5f, 0.85f), 2.2f);

        // Cámaras láser + caja eléctrica
        SecurityCameraLaser c1 = Act2BuildHelpers.CamaraLaser(tm, "Camara_Laser_Pasillo_Mat", P(2f, 20.8f), 180f, 38f, 1.1f, 7.5f, 0.3f);
        SecurityCameraLaser c2 = Act2BuildHelpers.CamaraLaser(tm, "Camara_Laser_Camara_Mat", P(-12.9f, 12.4f), 0f, 34f, 1.2f, 6.2f, 1.8f);
        GameObject cajaObj = new GameObject("Caja_Electrica_Matadero");
        cajaObj.transform.SetParent(tm);
        cajaObj.transform.position = new Vector3(21.5f, 5.8f + Off.y, 0f);
        BoxCollider2D cc = cajaObj.AddComponent<BoxCollider2D>();
        cc.size = new Vector2(2f, 2f); cc.isTrigger = true;
        cajaObj.AddComponent<ElectricalBoxInteractable>().Configurar("Cuadro Eléctrico — Cámaras del Matadero", new SecurityCameraLaser[] { c1, c2 });
        Act2BuildHelpers.Etiqueta(tm, "Label_Caja_Mat", P(19.6f, 7.3f), "⚡ [E] CAJA ELÉCTRICA", new Color(1f, 0.84f, 0.28f, 0.88f), 2.0f);

        // 3 pistas oscuras sobre las desapariciones
        Act2BuildHelpers.Pista(tm, "Pista_Mat_RegistroCamara", P(-13.8f, 16.2f),
            "Registro de la Cámara Fría: Cuerpos sin Nombre",
            "Libro de ingresos con 14 desaparecidos en cinco años, todos con la misma anotación: 'Orden del Consejo — sin rastro'. En la última página hay una etiqueta vacía fechada el 14/10: 'Testigo de la casa Jones — eliminado por orden del Patriarca'.",
            "Cámara Fría — Matadero", "Cinco años de registros", new Color(0.62f, 0.90f, 1f));
        Act2BuildHelpers.Pista(tm, "Pista_Mat_AlbaranCamion", P(18f, 17.2f),
            "Albarán de Transporte: Camión sin Matrícula",
            "Cada semana un camión sin matrícula retira bolsas del Matadero hacia el río. El pago mensual sale de las cuentas del Casino Sangre Real y de la Comisaría, y todas las órdenes de retirada llevan una misma firma: una 'V' rodeada de un círculo.",
            "Sala de Faena — Matadero", "Albaranes del último mes", new Color(1f, 0.62f, 0.42f));
        Act2BuildHelpers.Pista(tm, "Pista_Mat_TelegramaPatriarca", P(-16.5f, 25.8f),
            "Telegrama Cifrado del Patriarca",
            "Mensaje firmado 'V.V.' dirigido a Krov: 'Cierra el caso Jones. Que nadie sepa que la deuda de sangre la ordené yo. Si Artur llega al Matadero, elimínalo: es el único que conoce mi rostro del pasado'.",
            "Oficina del Capataz — Matadero", "Anoche", new Color(0.96f, 0.38f, 0.42f));

        // Suministros y guardias pesados
        Act2BuildHelpers.Recurso(tm, "Botiquin_Mat_Camara", P(-9.8f, 13.2f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Emergencia");
        Act2BuildHelpers.Recurso(tm, "Municion_Mat_Entrada", P(-17.4f, 9.5f), ResourcePickup.TipoRecurso.Municion, 10, "Munición 9mm del Vigilante");
        Act2BuildHelpers.Recurso(tm, "Municion_Mat_Faena", P(21.5f, 7.6f), ResourcePickup.TipoRecurso.Municion, 10, "Munición 9mm Frigorífica");
        Act2BuildHelpers.Recurso(tm, "Botiquin_Mat_PreArena", P(9.0f, 22.6f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín antes del Duelo");
        Act2BuildHelpers.Recurso(tm, "Botiquin_Mat_Arena2", P(-4.2f, 22.6f), ResourcePickup.TipoRecurso.Botiquin, 1, "Botiquín de Reserva");

        Act2BuildHelpers.Enemigo(tm, "Seguridad_Matadero_Entrada", P(2f, 8f), 6, 2.40f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(-4f, 7f), P(8f, 7f), P(8f, 11f), P(-4f, 11f) }, 0.92f);
        Act2BuildHelpers.Enemigo(tm, "Perseguidor_Matadero_Camara", P(-13.8f, 13.6f), 5, 2.55f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(-13.8f, 13.6f), P(-13.8f, 18.8f) }, 1.0f);
        Act2BuildHelpers.Enemigo(tm, "Defensivo_Matadero_Faena", P(14.5f, 16f), 6, 2.35f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(14.5f, 16f), P(20.5f, 16f) }, 0.9f);
        Act2BuildHelpers.Enemigo(tm, "Seguridad_Matadero_Capataz", P(-14f, 24.2f), 6, 2.40f, 1)
            .ConfigurarRutaPatrulla(new Vector2[] { P(-17f, 24.2f), P(-8f, 24.2f) }, 0.92f);

        // Jefe 3: Comisario Krov
        Act2BuildHelpers.Halo(tm, "Aura_Jefe_Krov", P(2f, 25.5f), new Vector2(6f, 4.6f), new Color(0.95f, 0.15f, 0.20f, 0.28f));
        EnemySimple krov = Act2BuildHelpers.Enemigo(tm, "Jefe_Comisario_Krov", P(2f, 25.5f), 9, 2.40f, 2);
        krov.ConfigurarRecompensaJefe(
            "Expediente de Krov: El Patriarca Viktor Vane",
            "En el abrigo de Krov: un expediente con el nombre completo del autor intelectual. 'El Patriarca' es Viktor Vane, el antiguo mentor de Artur, quien ordenó matar a Mila para silenciar a la única testigo de su pasado. Su torre se alza sobre la isla privada al otro lado del puente ferroviario.",
            "Arena de Krov — Matadero Frigorífico");
        Act2BuildHelpers.Etiqueta(tm, "Label_Boss_Krov", P(2f, 27.6f), "★ JEFE: COMISARIO KROV ★", new Color(1f, 0.32f, 0.36f, 0.96f), 2.7f, 14);

        // Conexión con el Hub del Metro
        GameObject spawnEntrada = new GameObject("Spawn_Matadero_Entrada");
        spawnEntrada.transform.SetParent(tm);
        spawnEntrada.transform.position = new Vector3(2f, 6.4f + Off.y, 0f);

        GameObject metro = GameObject.Find("Edificio_Estacion_Metro_Acto2");
        Transform padreMetro = metro != null ? metro.transform : root;
        Transform vieja = padreMetro.Find("Puerta_Metro_A_Matadero");
        if (vieja != null) Act2BuildHelpers.Destruir(vieja.gameObject);
        Transform spMetro = padreMetro.Find("Spawn_Metro_DesdeMatadero");
        if (spMetro == null)
        {
            GameObject s = new GameObject("Spawn_Metro_DesdeMatadero");
            s.transform.SetParent(padreMetro);
            s.transform.position = new Vector3(-17.2f, 5.4f + OffM.y, 0f);
            spMetro = s.transform;
        }

        Act2BuildHelpers.Halo(padreMetro, "Halo_Puerta_Matadero", new Vector2(-17.9f, 7.0f) + OffM, new Vector2(4.2f, 4.2f), new Color(0.55f, 0.90f, 1f, 0.24f));
        DoorTransition dMetro = Act2BuildHelpers.Puerta(padreMetro, "Puerta_Metro_A_Matadero", new Vector2(-17.9f, 7.0f) + OffM, new Vector2(2.2f, 2.4f),
            new Color(0.50f, 0.74f, 0.86f), new Vector2(1.8f, 2.2f), "El Matadero Frigorífico", spawnEntrada.transform, LocationID.MataderoFrigorifico,
            new Vector2(-20f, 3f) + Off, new Vector2(24f, 29.5f) + Off, true,
            "Túnel de servicio al distrito industrial. Aún no sabes dónde se esconde Krov: abre la Bóveda de Pruebas de la Comisaría.");
        Act2BuildHelpers.Etiqueta(padreMetro, "Label_Puerta_Matadero", new Vector2(-15.4f, 8.9f) + OffM, "🥩 [E] TÚNEL AL MATADERO FRIGORÍFICO", new Color(0.70f, 0.92f, 1f, 0.95f), 2.2f, 7);

        Act2BuildHelpers.Puerta(tm, "Puerta_Matadero_A_Metro", new Vector2(2f, 4.65f) + Off, new Vector2(2.8f, 1.6f),
            new Color(0.50f, 0.74f, 0.86f), new Vector2(2.5f, 1.55f), "Estación de Metro Abandonada", spMetro, LocationID.EstacionMetro,
            new Vector2(-20f, 3f) + OffM, new Vector2(24f, 29.5f) + OffM);
        Act2BuildHelpers.Etiqueta(tm, "Label_Salida_Matadero", P(2f, 3.15f), "[E] VOLVER AL HUB DEL METRO", new Color(0.75f, 0.92f, 1f, 0.9f), 2.5f);

        Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
        if (mm != null) mm.RegistrarPuertaMatadero(dMetro);
    }
}
