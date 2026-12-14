using UnityEngine;

// Coordina la progresión narrativa y los objetivos encadenados de la ciudad y los 3 escenarios.
public class Phase2MissionManager : MonoBehaviour
{
    public enum EtapaMision
    {
        Paso1_InicioCalle,
        Paso2_InvestigarOficina,
        Paso3_SalirCalleHaciaAlmacen,
        Paso4_HablarInformante,
        Paso5_InvestigarAlmacen,
        Paso6_IrClubNocturno,
        Paso7_HablarValeria,
        Paso8_RegresarOficina,
        Paso9_InvestigarSecretoOficina,
        Fase2_Completada,
        Acto2_Paso1_IrEstacionMetro,
        Acto2_Paso2_ExplorarMetroYCodigo,
        Acto2_Paso3_TunelForenseAbierto,
        Acto2_Paso4_InfiltrarClinicaForense,
        Acto2_Paso5_PistaCasinoSangreReal,
        Acto2_Paso6_InfiltrarCasinoYAbrirCaja,
        Acto2_Paso7_DerrotarSalazarEnSuite,
        Acto2_Paso8_CredencialPolicialObtenida,
        Acto2_Paso9_InfiltrarComisaria,
        Acto2_Paso10_IrMataderoPorKrov,
        Acto2_Paso11_MataderoYFinal,
        JuegoCompletado
    }

    [Header("Estado Actual")]
    [SerializeField] private EtapaMision etapaActual = EtapaMision.Paso1_InicioCalle;

    [Header("Referencias de Puertas")]
    [SerializeField] private DoorTransition puertaCalleAOficina;
    [SerializeField] private DoorTransition puertaCalleAAlmacen;
    [SerializeField] private DoorTransition puertaCalleAClub;
    [SerializeField] private DoorTransition puertaCalleAMetro;
    [SerializeField] private DoorTransition puertaMetroACasino;
    [SerializeField] private DoorTransition puertaMetroAComisaria;
    [SerializeField] private DoorTransition puertaMetroAMatadero;

    [Header("Referencias de Pistas")]
    [SerializeField] private EvidenceInteractable pistaOficina;
    [SerializeField] private EvidenceInteractable pistaAlmacen;
    [SerializeField] private EvidenceInteractable pistaSecretaOficina;
    [SerializeField] private GameObject habitacionSecretaVisual;

    private ObjectiveHUD hud;
    private EvidenceJournal diario;

    public EtapaMision Etapa => etapaActual;

    public void Configurar(
        DoorTransition puertaOficina,
        DoorTransition puertaAlmacen,
        DoorTransition puertaClub,
        EvidenceInteractable pistaOfi,
        EvidenceInteractable pistaAlm,
        EvidenceInteractable pistaSec,
        GameObject secretoVisual = null)
    {
        puertaCalleAOficina = puertaOficina;
        puertaCalleAAlmacen = puertaAlmacen;
        puertaCalleAClub = puertaClub;
        pistaOficina = pistaOfi;
        pistaAlmacen = pistaAlm;
        pistaSecretaOficina = pistaSec;
        habitacionSecretaVisual = secretoVisual;

        if (pistaSecretaOficina != null)
            pistaSecretaOficina.gameObject.SetActive(false);
        if (habitacionSecretaVisual != null)
            habitacionSecretaVisual.SetActive(false);
    }

    public void RegistrarPuertaMetro(DoorTransition puertaMetro)
    {
        puertaCalleAMetro = puertaMetro;
        if (puertaCalleAMetro != null && etapaActual < EtapaMision.Acto2_Paso1_IrEstacionMetro)
        {
            puertaCalleAMetro.Bloquear("Reja del Metro sellada. Completa primero la investigación de Mila en el Distrito Central.");
        }
    }

    public void RegistrarPuertaCasino(DoorTransition puertaCasino)
    {
        puertaMetroACasino = puertaCasino;
        if (puertaMetroACasino != null)
        {
            if (etapaActual >= EtapaMision.Acto2_Paso5_PistaCasinoSangreReal)
                puertaMetroACasino.Desbloquear();
            else
                puertaMetroACasino.Bloquear("Ascensor VIP bloqueado. Investiga primero la Clínica Forense del Dr. Kael para descubrir el paradero de Salazar.");
        }
    }

    public void RegistrarPuertaComisaria(DoorTransition puertaComisaria)
    {
        puertaMetroAComisaria = puertaComisaria;
        if (puertaMetroAComisaria != null)
        {
            if (etapaActual >= EtapaMision.Acto2_Paso8_CredencialPolicialObtenida)
                puertaMetroAComisaria.Desbloquear();
            else
                puertaMetroAComisaria.Bloquear("Escalera a la Comisaría con lector policial. Necesitas la Credencial Policial Cifrada de Salazar (Casino).");
        }
    }

    public void RegistrarPuertaMatadero(DoorTransition puertaMatadero)
    {
        puertaMetroAMatadero = puertaMatadero;
        if (puertaMetroAMatadero != null)
        {
            if (etapaActual >= EtapaMision.Acto2_Paso10_IrMataderoPorKrov)
                puertaMetroAMatadero.Desbloquear();
            else
                puertaMetroAMatadero.Bloquear("Túnel al Matadero sellado. Abre la Bóveda de Pruebas en la Comisaría para ubicar al Comisario Krov.");
        }
    }

    private void Start()
    {
        hud = FindAnyObjectByType<ObjectiveHUD>();
        diario = FindAnyObjectByType<EvidenceJournal>();

        AvanzarEtapa(EtapaMision.Paso1_InicioCalle);
    }

    public void AvanzarEtapa(EtapaMision nuevaEtapa)
    {
        etapaActual = nuevaEtapa;
        string textoObjetivo = "";

        switch (etapaActual)
        {
            case EtapaMision.Paso1_InicioCalle:
                textoObjetivo = "Estás en la calle. Entra primero a tu OFICINA (puerta azul a la izquierda) y pulsa [E].";
                if (puertaCalleAAlmacen != null)
                    puertaCalleAAlmacen.Bloquear("Primero entra a tu OFICINA (puerta azul a la izquierda) y recoge el Informe sobre Mila.");
                if (puertaCalleAClub != null)
                    puertaCalleAClub.Bloquear("Necesitas la CREDENCIAL VIP: está en el contenedor al fondo del ALMACÉN INDUSTRIAL (puerta central).");
                break;

            case EtapaMision.Paso2_InvestigarOficina:
                textoObjetivo = "Entraste a tu oficina. Investiga tu despacho y examina el informe confidencial sobre Mila.";
                break;

            case EtapaMision.Paso3_SalirCalleHaciaAlmacen:
                textoObjetivo = "La pista apunta al muelle. Sal a la calle y entra al Almacén Industrial.";
                if (puertaCalleAAlmacen != null)
                    puertaCalleAAlmacen.Desbloquear();
                break;

            case EtapaMision.Paso4_HablarInformante:
                textoObjetivo = "Encuentra y habla con 'El Cuervo' (Informante) en los pasillos del almacén.";
                break;

            case EtapaMision.Paso5_InvestigarAlmacen:
                textoObjetivo = "Infiltra el almacén (en sigilo con [E] o a tiros con [F]), derrota al Jefe Marcus al fondo y abre la Bóveda y el contenedor con el Pase VIP.";
                break;

            case EtapaMision.Paso6_IrClubNocturno:
                textoObjetivo = "Has obtenido el Pase VIP. Sal a la calle y dirígete a la entrada del Club Nocturno Vortex.";
                if (puertaCalleAClub != null)
                    puertaCalleAClub.Desbloquear();
                break;

            case EtapaMision.Paso7_HablarValeria:
                textoObjetivo = "Entraste al club. Localiza a Valeria (Antiguo contacto) en el reservado VIP.";
                break;

            case EtapaMision.Paso8_RegresarOficina:
                textoObjetivo = "Valeria reveló que buscaban algo en tu oficina. Regresa por la calle a tu base.";
                if (LocationStateManager.Instancia != null)
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.Oficina, LocationInvestigationState.NuevaInformacion);

                if (pistaSecretaOficina != null)
                    pistaSecretaOficina.gameObject.SetActive(true);
                if (habitacionSecretaVisual != null)
                    habitacionSecretaVisual.SetActive(true);
                break;

            case EtapaMision.Paso9_InvestigarSecretoOficina:
                textoObjetivo = "Examina el compartimento secreto descubierto en la pared de tu despacho.";
                break;

            case EtapaMision.Fase2_Completada:
            case EtapaMision.Acto2_Paso1_IrEstacionMetro:
                textoObjetivo = "ACTO II — La carta de Mila reveló una ruta al Distrito Rojo. Sal a la Calle Central y baja a la ESTACIÓN DE METRO ABANDONADA (acera sur).";
                if (puertaCalleAMetro != null)
                    puertaCalleAMetro.Desbloquear();
                if (LocationStateManager.Instancia != null)
                {
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.Calle, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.Oficina, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.Almacen, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.ClubNocturno, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.BovedaMuelle, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.EstacionMetro, LocationInvestigationState.NuevaInformacion);
                }
                break;

            case EtapaMision.Acto2_Paso2_ExplorarMetroYCodigo:
                textoObjetivo = "ACTO II — Explora la Estación de Metro, recoge las 2 pistas del Consejo de Sangre y deduce el código de 4 dígitos de la compuerta norte.";
                break;

            case EtapaMision.Acto2_Paso3_TunelForenseAbierto:
                textoObjetivo = "ACTO II — ¡Código 0419 aceptado! Pulsa [E] en la Compuerta Blindada del norte para entrar a la CLÍNICA FORENSE CLANDESTINA.";
                if (LocationStateManager.Instancia != null)
                {
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.EstacionMetro, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.ClinicaForense, LocationInvestigationState.NuevaInformacion);
                }
                break;

            case EtapaMision.Acto2_Paso4_InfiltrarClinicaForense:
                textoObjetivo = "ACTO II — En la Clínica Forense: esquiva las cámaras láser (o corta la Caja Eléctrica al suroeste), recoge las 3 pistas forenses, equipa tus mejoras e interroga al Dr. Viktor Kael al norte.";
                break;

            case EtapaMision.Acto2_Paso5_PistaCasinoSangreReal:
                textoObjetivo = "ACTO II — El Dr. Kael confesó: Salazar 'La Víbora' opera en el CASINO SANGRE REAL. Vuelve al Andén Noreste del Metro y sube por el ASCENSOR VIP.";
                if (puertaMetroACasino != null)
                    puertaMetroACasino.Desbloquear();
                if (LocationStateManager.Instancia != null)
                {
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.ClinicaForense, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.CasinoSangreReal, LocationInvestigationState.NuevaInformacion);
                }
                break;

            case EtapaMision.Acto2_Paso6_InfiltrarCasinoYAbrirCaja:
                textoObjetivo = "ACTO II — En el Casino Sangre Real: busca las pistas de la Ruleta y el Bar para abrir la CAJA FUERTE VIP (Noroeste) y enfrenta a SALAZAR 'LA VÍBORA' en la Suite Imperial.";
                break;

            case EtapaMision.Acto2_Paso7_DerrotarSalazarEnSuite:
                textoObjetivo = "ACTO II — ¡Libros de sobornos policiales recuperados! Ahora entra a la Suite Imperial (Noreste) y derrota al Jefe SALAZAR 'LA VÍBORA'.";
                break;

            case EtapaMision.Acto2_Paso8_CredencialPolicialObtenida:
                textoObjetivo = "ACTO II — ¡Salazar 'La Víbora' derrotado! Obtuviste la CREDENCIAL POLICIAL CIFRADA. Baja al Metro y entra a la COMISARÍA DEL DISTRITO ROJO.";
                if (puertaMetroAComisaria != null)
                    puertaMetroAComisaria.Desbloquear();
                if (LocationStateManager.Instancia != null)
                {
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.CasinoSangreReal, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.ComisariaDistritoRojo, LocationInvestigationState.NuevaInformacion);
                }
                break;

            case EtapaMision.Acto2_Paso9_InfiltrarComisaria:
                textoObjetivo = "ACTO II — En la Comisaría: evita activar los paneles rojos de alarma, habla con la Inspectora Elena Vega en las celdas y abre la BÓVEDA DE PRUEBAS.";
                break;

            case EtapaMision.Acto2_Paso10_IrMataderoPorKrov:
                textoObjetivo = "ACTO II — ¡Pruebas recuperadas! El Comisario Krov se esconde en EL MATADERO FRIGORÍFICO. Vuelve al Metro (túnel Suroeste) para el ajuste de cuentas.";
                if (puertaMetroAMatadero != null)
                    puertaMetroAMatadero.Desbloquear();
                if (LocationStateManager.Instancia != null)
                {
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.ComisariaDistritoRojo, LocationInvestigationState.InvestigacionCompletada);
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.MataderoFrigorifico, LocationInvestigationState.NuevaInformacion);
                }
                break;

            case EtapaMision.Acto2_Paso11_MataderoYFinal:
                textoObjetivo = "CLÍMAX FINAL — En el Matadero Frigorífico: investiga las 3 pistas, rompe el blindaje del COMISARIO KROV con Patada [K] y descubre quién ordenó matar a Mila.";
                break;

            case EtapaMision.JuegoCompletado:
                textoObjetivo = "CASO CERRADO — Has vengado a Mila Jones y desmantelado al Consejo de Sangre.";
                if (LocationStateManager.Instancia != null)
                    LocationStateManager.Instancia.EstablecerEstado(LocationID.MataderoFrigorifico, LocationInvestigationState.InvestigacionCompletada);
                break;
        }

        ActualizarTextoObjetivo(textoObjetivo);
    }

    public void NotificarPistaRecogida(string tituloPista)
    {
        Debug.Log($"[MISION] Pista recogida: {tituloPista} durante etapa {etapaActual}");

        if (tituloPista.Contains("Informe"))
        {
            if (puertaCalleAAlmacen != null)
                puertaCalleAAlmacen.Desbloquear();
            if (etapaActual == EtapaMision.Paso1_InicioCalle || etapaActual == EtapaMision.Paso2_InvestigarOficina)
                AvanzarEtapa(EtapaMision.Paso3_SalirCalleHaciaAlmacen);
        }
        else if (tituloPista.Contains("Pase VIP") || tituloPista.Contains("Manifiesto"))
        {
            // Desbloquear SIEMPRE el Club Nocturno al recoger el Pase VIP, incluso si no habló antes con El Cuervo
            if (puertaCalleAClub != null)
                puertaCalleAClub.Desbloquear();
            AvanzarEtapa(EtapaMision.Paso6_IrClubNocturno);
        }
        else if (tituloPista.Contains("carta de Mila"))
        {
            if (puertaCalleAMetro != null)
                puertaCalleAMetro.Desbloquear();
            AvanzarEtapa(EtapaMision.Acto2_Paso1_IrEstacionMetro);
        }
        else if (tituloPista.Contains("Sangre Real") || tituloPista.Contains("Extracción"))
        {
            // Si recoge las pruebas forenses del Casino en la Clínica, desbloquear también el Ascensor VIP del Metro
            if (puertaMetroACasino != null)
                puertaMetroACasino.Desbloquear();
        }
        else if (tituloPista.Contains("Libros Contables de Sobornos"))
        {
            PlayerResources rec = PlayerResources.Instancia != null ? PlayerResources.Instancia : FindAnyObjectByType<PlayerResources>();
            bool yaTieneCredencial = (rec != null && rec.TieneLlave("CREDENCIAL_POLICIAL_CIFRADA")) ||
                                     etapaActual >= EtapaMision.Acto2_Paso8_CredencialPolicialObtenida;
            if (!yaTieneCredencial && etapaActual < EtapaMision.Acto2_Paso7_DerrotarSalazarEnSuite)
                AvanzarEtapa(EtapaMision.Acto2_Paso7_DerrotarSalazarEnSuite);
        }
        else if (tituloPista.Contains("Credencial Policial Cifrada"))
        {
            PlayerResources rec = PlayerResources.Instancia != null ? PlayerResources.Instancia : FindAnyObjectByType<PlayerResources>();
            if (rec != null)
                rec.RegistrarLlave("CREDENCIAL_POLICIAL_CIFRADA");

            CheckpointManager.AsegurarInstancia().MostrarAvisoPersonalizado(
                "★ SALAZAR DERROTADO — CREDENCIAL POLICIAL CIFRADA OBTENIDA",
                new Color(0.45f, 0.96f, 1f, 1f),
                3.8f
            );
            AvanzarEtapa(EtapaMision.Acto2_Paso8_CredencialPolicialObtenida);
        }
        else if (tituloPista.Contains("Pruebas del Caso Mila"))
        {
            if (puertaMetroAMatadero != null)
                puertaMetroAMatadero.Desbloquear();
            AvanzarEtapa(EtapaMision.Acto2_Paso10_IrMataderoPorKrov);
        }
        else if (tituloPista.Contains("Expediente de Krov") || tituloPista.Contains("Viktor Vane"))
        {
            AvanzarEtapa(EtapaMision.JuegoCompletado);
            DispararSecuenciaFinal();
        }
    }

    private void DispararSecuenciaFinal()
    {
        string[] tarjetasParte1 = new string[]
        {
            "MATADERO FRIGORÍFICO — 04:45 AM\n\nCon el <color=#FFD54F>Comisario Krov</color> derrotado a sus pies, Artur lee el último expediente bajo la luz fría del frigorífico.",
            "El nombre tras la firma <color=#E53935>'El Patriarca'</color> aparece al fin sin tachaduras:\n\n<b><size=42><color=#FF5252>VIKTOR VANE</color></size></b>\n\nSu antiguo mentor. Quien ordenó silenciar a <color=#81D4FA>Mila</color> por la deuda de sangre.",
            "La cúpula entera ha caído.\n\n<i>\"La deuda se pagó con sangre... pero con la sangre de todos los que le hicieron esto a mi niña.\"</i>\n\nArtur sale solo al callejón bajo la lluvia. En una mano aprieta el conejito de <color=#81D4FA>Mila</color>; en la otra, su pistola 9mm con una última bala en la recámara... comprendiendo que ni toda esa sangre arregló el vacío en su pecho."
        };

        string[] tarjetaPuente = new string[]
        {
            "<i>\"¿De qué sirve ganar una guerra si ya perdiste todo por lo que peleabas?\"</i>\n\nArtur entregó su último aliento en aquel callejón oscuro... convencido de que, si el infierno existía, al menos cruzaría cualquier puerta con tal de volver a verla sonreír."
        };

        string[] tarjetaCierre = new string[]
        {
            "<size=50><color=#FFD54F><b>FIN DE ARTUR: LAST BLOOD</b></color></size>\n\n<size=26>Descansa, Artur. La lluvia ya terminó... y ya no habrá nada que los separe de nuevo.</size>"
        };

        // 1) Tarjetas del Matadero y el vacío -> 2) Clip 1 (Artur2_Parte1.mp4) + tarjeta puente -> 3) Clip 2 (Artur2_Final.mp4) + cierre y estadísticas
        NarrativeCardsUI.Mostrar(tarjetasParte1, null, false, () =>
        {
            NarrativeCardsUI.Mostrar(tarjetaPuente, "Artur2_Parte1.mp4", false, () =>
            {
                NarrativeCardsUI.Mostrar(tarjetaCierre, "Artur2_Final.mp4", true, null);
            });
        });
    }

    public void NotificarCompuertaForenseDesbloqueada()
    {
        if (diario != null)
        {
            diario.AgregarPista(
                "Ruta desbloqueada: Clínica Forense (Sector 19)",
                "Descifraste el código de seguridad de la Línea 04 y abriste el túnel blindado hacia el quirófano clandestino del Dr. Viktor Kael.",
                "Estación de Metro Abandonada",
                "Madrugada actual"
            );
        }
        AvanzarEtapa(EtapaMision.Acto2_Paso3_TunelForenseAbierto);
    }

    public void NotificarDialogoNPC(string nombrePersonaje)
    {
        Debug.Log($"[MISION] Diálogo completado con {nombrePersonaje} en etapa {etapaActual}");

        if (etapaActual == EtapaMision.Paso4_HablarInformante && nombrePersonaje.Contains("Cuervo"))
        {
            if (diario != null)
                diario.AgregarContacto("El Cuervo: Informante del bajo mundo. Afirmó que el envío de armas contenía pases de la Organización.");
            AvanzarEtapa(EtapaMision.Paso5_InvestigarAlmacen);
        }
        else if (etapaActual == EtapaMision.Paso7_HablarValeria && nombrePersonaje.Contains("Valeria"))
        {
            if (diario != null)
            {
                diario.AgregarContacto("Valeria: Antigua socia. Confirmó que la Organización no buscaba a Mila, sino los archivos que Artur ocultó en su propia oficina.");
                diario.AgregarPista("Grabación del Club: El Encargo", "Valeria entregó la grabación que prueba que un traidor ordenó registrar la oficina de Artur.", "Club Nocturno Vortex", "Noche del 14 de octubre");
            }

            AvanzarEtapa(EtapaMision.Paso8_RegresarOficina);
        }
        else if (nombrePersonaje.Contains("Kael"))
        {
            if (diario != null)
            {
                diario.AgregarContacto("Dr. Viktor Kael: Cirujano forense clandestino del Sector 19. Operó a los sicarios que atacaron la casa de Artur y reveló que respondían ante Salazar 'La Víbora' en el Casino Sangre Real.");
            }
            AvanzarEtapa(EtapaMision.Acto2_Paso5_PistaCasinoSangreReal);
        }
        else if (nombrePersonaje.Contains("Elena Vega"))
        {
            if (diario != null)
            {
                diario.AgregarContacto("Inspectora Elena Vega: Detective honesta encerrada por Krov. Confirmó que las pruebas de Mila están en la Bóveda de la Comisaría (clave: día y mes del archivado).");
            }
        }
    }

    public void NotificarEnemigoDerrotado()
    {
        Debug.Log($"[MISION] Guardia derrotado en etapa {etapaActual}");
        if (etapaActual == EtapaMision.Paso5_InvestigarAlmacen)
        {
            ActualizarTextoObjetivo("Guardia neutralizado. Ahora registra el contenedor de contrabando al fondo.");
        }
    }

    public void NotificarCambioLugar(LocationID nuevoLugar)
    {
        Debug.Log($"[MISION] Artur entró a {nuevoLugar} en etapa {etapaActual}");

        if (nuevoLugar == LocationID.Oficina && etapaActual == EtapaMision.Paso1_InicioCalle)
        {
            AvanzarEtapa(EtapaMision.Paso2_InvestigarOficina);
        }
        else if (nuevoLugar == LocationID.Almacen && etapaActual == EtapaMision.Paso3_SalirCalleHaciaAlmacen)
        {
            AvanzarEtapa(EtapaMision.Paso4_HablarInformante);
        }
        else if (nuevoLugar == LocationID.ClubNocturno && etapaActual == EtapaMision.Paso6_IrClubNocturno)
        {
            AvanzarEtapa(EtapaMision.Paso7_HablarValeria);
        }
        else if (nuevoLugar == LocationID.Oficina && etapaActual == EtapaMision.Paso8_RegresarOficina)
        {
            AvanzarEtapa(EtapaMision.Paso9_InvestigarSecretoOficina);
        }
        else if (nuevoLugar == LocationID.EstacionMetro &&
                 (etapaActual == EtapaMision.Acto2_Paso1_IrEstacionMetro || etapaActual == EtapaMision.Fase2_Completada))
        {
            AvanzarEtapa(EtapaMision.Acto2_Paso2_ExplorarMetroYCodigo);
        }
        else if (nuevoLugar == LocationID.ClinicaForense && etapaActual < EtapaMision.Acto2_Paso5_PistaCasinoSangreReal)
        {
            AvanzarEtapa(EtapaMision.Acto2_Paso4_InfiltrarClinicaForense);
        }
        else if (nuevoLugar == LocationID.CasinoSangreReal && etapaActual < EtapaMision.Acto2_Paso7_DerrotarSalazarEnSuite)
        {
            AvanzarEtapa(EtapaMision.Acto2_Paso6_InfiltrarCasinoYAbrirCaja);
        }
        else if (nuevoLugar == LocationID.ComisariaDistritoRojo && etapaActual < EtapaMision.Acto2_Paso10_IrMataderoPorKrov)
        {
            AvanzarEtapa(EtapaMision.Acto2_Paso9_InfiltrarComisaria);
        }
        else if (nuevoLugar == LocationID.MataderoFrigorifico && etapaActual < EtapaMision.JuegoCompletado)
        {
            AvanzarEtapa(EtapaMision.Acto2_Paso11_MataderoYFinal);
        }
    }

    private void ActualizarTextoObjetivo(string texto)
    {
        if (hud != null)
            hud.EstablecerObjetivo(texto);
        if (diario != null)
            diario.EstablecerObjetivo(texto);
    }
}
