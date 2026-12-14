using System;
using UnityEngine;

// Puerta blindada o Caja Fuerte protegida por un Teclado Numérico de 4 Dígitos.
// Antes de introducir el código correcto, pulsar [E] abre el KeypadUI; una vez desbloqueada, permite cruzar la puerta o abrir el contenedor.
public class KeypadDoorInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string nombreCerradura = "Compuerta Blindada — Túnel Clínico";
    [SerializeField] private string pistaSinSpoiler = "Seguridad de 4 dígitos — Deduce la clave leyendo los documentos del Metro [J]";
    [SerializeField] private string codigoSecreto = "0419";
    [SerializeField] private string mensajeTrasDesbloquear = "Compuerta desbloqueada (Acceso al Sector 19: Clínica Forense listo).";

    [SerializeField] private DoorTransition puertaVinculada;
    [SerializeField] private SpriteRenderer indicadorLuz;
    [SerializeField] private SubwayFlickerLight haloAlarmaPuerta;
    [SerializeField] private TMPro.TextMeshPro etiquetaPuertaMundo;
    [SerializeField] private GameObject objetoReveladoAlAbrir;
    [SerializeField] private string pistaRecompensaTitulo = "";
    [SerializeField] private string pistaRecompensaDescripcion = "";
    [SerializeField] private string pistaRecompensaLugar = "";
    private bool desbloqueada = false;
    private Action callbackExito;

    public bool EstaDesbloqueada => desbloqueada;

    public void ConfigurarRecompensaCajaFuerte(
        string tituloPista,
        string descripcionPista,
        string lugarPista,
        GameObject objetoExtraActivar = null)
    {
        pistaRecompensaTitulo = tituloPista;
        pistaRecompensaDescripcion = descripcionPista;
        pistaRecompensaLugar = lugarPista;
        objetoReveladoAlAbrir = objetoExtraActivar;
        if (objetoReveladoAlAbrir != null)
            objetoReveladoAlAbrir.SetActive(false);
    }

    private void Start()
    {
        if (indicadorLuz != null)
        {
            indicadorLuz.color = desbloqueada
                ? new Color(0.18f, 1.0f, 0.48f, 1f)
                : new Color(0.98f, 0.16f, 0.16f, 1f);
        }
    }

    public void Configurar(
        string tituloCerradura,
        string pistaContextual,
        string clave4Digitos,
        DoorTransition puertaAsociada = null,
        SpriteRenderer luzLed = null,
        Action alDesbloquear = null,
        string textoAbiertaSinPuerta = "",
        SubwayFlickerLight haloAlarma = null,
        TMPro.TextMeshPro etiquetaMundo = null)
    {
        nombreCerradura = tituloCerradura;
        pistaSinSpoiler = pistaContextual;
        codigoSecreto = clave4Digitos;
        puertaVinculada = puertaAsociada;
        indicadorLuz = luzLed;
        haloAlarmaPuerta = haloAlarma;
        etiquetaPuertaMundo = etiquetaMundo;
        callbackExito = alDesbloquear;
        if (!string.IsNullOrEmpty(textoAbiertaSinPuerta))
            mensajeTrasDesbloquear = textoAbiertaSinPuerta;

        if (puertaVinculada != null)
            puertaVinculada.enabled = false; // Ocultar la interacción directa de DoorTransition hasta acertar la clave
    }

    // Permite a etapas futuras (como Etapa 2: Clínica Forense) enlazar el destino real de esta compuerta
    public void EnlazarPuertaDestino(DoorTransition puerta)
    {
        puertaVinculada = puerta;
        if (puertaVinculada != null)
        {
            puertaVinculada.enabled = desbloqueada;
            if (desbloqueada)
                puertaVinculada.Desbloquear();
        }
    }

    public string ObtenerTextoInteraccion()
    {
        if (!desbloqueada)
            return $"[E] Introducir código de 4 dígitos ({nombreCerradura})";

        if (puertaVinculada != null)
            return puertaVinculada.ObtenerTextoInteraccion();

        return $"✓ {mensajeTrasDesbloquear}";
    }

    public bool PuedeInteractuar()
    {
        return gameObject.activeInHierarchy;
    }

    public void Interactuar()
    {
        if (desbloqueada)
        {
            if (puertaVinculada != null)
                puertaVinculada.Interactuar();
            return;
        }

        KeypadUI keypad = KeypadUI.AsegurarInstancia();
        if (keypad != null)
        {
            keypad.Abrir(nombreCerradura, pistaSinSpoiler, codigoSecreto, AlAcertarClave);
        }
    }

    private void AlAcertarClave()
    {
        desbloqueada = true;

        if (indicadorLuz != null)
            indicadorLuz.color = new Color(0.18f, 1.0f, 0.48f, 1f);

        if (haloAlarmaPuerta != null)
            haloAlarmaPuerta.Configurar(new Color(0.18f, 0.96f, 0.48f, 0.26f), 1.2f);

        if (etiquetaPuertaMundo != null)
        {
            if (puertaVinculada != null)
                etiquetaPuertaMundo.text = "✓ [E] ENTRAR A CLÍNICA FORENSE (SECTOR 19)";
            else if (!string.IsNullOrEmpty(pistaRecompensaTitulo))
                etiquetaPuertaMundo.text = "✓ CAJA FUERTE ABIERTA — DOCUMENTOS RECUPERADOS";
            else
                etiquetaPuertaMundo.text = "✓ TÚNEL A CLÍNICA FORENSE DESBLOQUEADO";
            etiquetaPuertaMundo.color = new Color(0.35f, 1f, 0.58f, 0.98f);
        }

        if (objetoReveladoAlAbrir != null)
            objetoReveladoAlAbrir.SetActive(true);

        if (!string.IsNullOrEmpty(pistaRecompensaTitulo))
        {
            EvidenceJournal diario = FindAnyObjectByType<EvidenceJournal>();
            if (diario != null)
                diario.AgregarPista(pistaRecompensaTitulo, pistaRecompensaDescripcion, pistaRecompensaLugar, "Incautado en Caja Fuerte VIP");

            Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
            if (mm != null)
                mm.NotificarPistaRecogida(pistaRecompensaTitulo);

            CheckpointManager.AsegurarInstancia().MostrarAvisoPersonalizado(
                $"★ CAJA FUERTE ABIERTA — {pistaRecompensaTitulo.ToUpperInvariant()}",
                new Color(1f, 0.84f, 0.28f, 1f),
                3.6f
            );
        }

        if (puertaVinculada != null)
        {
            puertaVinculada.enabled = true;
            puertaVinculada.Desbloquear();
        }

        if (callbackExito != null)
        {
            callbackExito.Invoke();
        }
        else if (gameObject.name.Contains("Clinica"))
        {
            Phase2MissionManager mm = FindAnyObjectByType<Phase2MissionManager>();
            if (mm != null)
                mm.NotificarCompuertaForenseDesbloqueada();
        }
    }
}
