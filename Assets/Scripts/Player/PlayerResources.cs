using System;
using System.Collections.Generic;
using UnityEngine;

// Gestiona el inventario y recursos tácticos de Artur en la Fase 3:
// Munición 9mm (cargador + reserva), Botiquines médicos (curación con tecla Q) y Llaves / Credenciales de acceso.
public class PlayerResources : MonoBehaviour
{
    public static PlayerResources Instancia { get; private set; }

    [Header("Munición 9mm")]
    [SerializeField] private int capacidadCargador = 8;
    [SerializeField] private int balasEnCargador = 8;
    [SerializeField] private int balasReserva = 16;

    [Header("Supervivencia")]
    [SerializeField] private int botiquines = 2;
    [SerializeField] private int curacionPorBotiquin = 2;

    private readonly HashSet<string> llavesObtenidas = new HashSet<string>();
    private Health saludJugador;

    public int CapacidadCargador => capacidadCargador;
    public int BalasEnCargador => balasEnCargador;
    public int BalasReserva => balasReserva;
    public int Botiquines => botiquines;
    public bool TieneChalecoKevlar { get; private set; }
    public bool TieneCargadorTactico { get; private set; }

    public event Action OnRecursosCambiados;

    private void Awake()
    {
        Instancia = this;
        saludJugador = GetComponent<Health>();
    }

    private void Update()
    {
        if (DialogueUI.EstaEnDialogo || MilaMemoryCutsceneUI.EstaEnRecuerdo || StartMenuUI.EstaEnMenuInicio || TekkenFightManager.EstaEnPelea || KeypadUI.EstaAbierto)
            return;

        // Tecla Q: Usar botiquín para curar a Artur
        if (Input.GetKeyDown(KeyCode.Q))
        {
            IntentarUsarBotiquin();
        }
    }

    public bool ConsumirBala()
    {
        if (balasEnCargador <= 0)
            return false;

        balasEnCargador--;
        OnRecursosCambiados?.Invoke();
        return true;
    }

    public bool RecargarArma()
    {
        if (balasEnCargador >= capacidadCargador || balasReserva <= 0)
            return false;

        int faltantes = capacidadCargador - balasEnCargador;
        int aCargar = Mathf.Min(faltantes, balasReserva);
        balasEnCargador += aCargar;
        balasReserva -= aCargar;

        ProceduralAudioManager.AsegurarInstancia().ReproducirRecarga();
        OnRecursosCambiados?.Invoke();
        return true;
    }

    public void AgregarMunicion(int cantidad)
    {
        if (cantidad <= 0)
            return;

        balasReserva += cantidad;
        ProceduralAudioManager.AsegurarInstancia().ReproducirRecarga();
        OnRecursosCambiados?.Invoke();
    }

    public void AgregarBotiquin(int cantidad = 1)
    {
        if (cantidad <= 0)
            return;

        botiquines += cantidad;
        ProceduralAudioManager.AsegurarInstancia().ReproducirCuracion();
        OnRecursosCambiados?.Invoke();
    }

    public bool IntentarUsarBotiquin()
    {
        if (botiquines <= 0)
            return false;

        if (saludJugador == null)
            saludJugador = GetComponent<Health>();

        if (saludJugador == null || !saludJugador.EstaVivo || saludJugador.VidaActual >= saludJugador.VidaMaxima)
            return false;

        if (saludJugador.Curar(curacionPorBotiquin))
        {
            botiquines--;
            ProceduralAudioManager.AsegurarInstancia().ReproducirCuracion();
            OnRecursosCambiados?.Invoke();
            return true;
        }
        return false;
    }

    public void RegistrarLlave(string idLlave)
    {
        if (string.IsNullOrEmpty(idLlave))
            return;

        llavesObtenidas.Add(idLlave);
        OnRecursosCambiados?.Invoke();
    }

    public bool TieneLlave(string idLlave)
    {
        return !string.IsNullOrEmpty(idLlave) && llavesObtenidas.Contains(idLlave);
    }

    public void NotificarActualizacion()
    {
        OnRecursosCambiados?.Invoke();
    }

    public void MarcarChalecoKevlarEquipado()
    {
        TieneChalecoKevlar = true;
        OnRecursosCambiados?.Invoke();
    }

    public void MejorarCargadorPermanente(int nuevaCapacidad, int balasExtraReserva = 12)
    {
        if (nuevaCapacidad > capacidadCargador)
            capacidadCargador = nuevaCapacidad;

        TieneCargadorTactico = true;
        if (balasExtraReserva > 0)
            balasReserva += balasExtraReserva;

        // Llenar el nuevo cargador extendido inmediatamente
        int faltantes = Mathf.Max(0, capacidadCargador - balasEnCargador);
        int deReserva = Mathf.Min(faltantes, balasReserva);
        balasEnCargador = capacidadCargador;
        balasReserva = Mathf.Max(0, balasReserva - deReserva);

        OnRecursosCambiados?.Invoke();
    }
}
