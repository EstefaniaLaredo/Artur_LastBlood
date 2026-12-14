using System.Collections;
using UnityEngine;

// Representa una pista o documento interactuable en el escenario.
// Al pulsar [E], Artur se agacha con su animación real para recoger la pista y sostenerla antes de registrarla.
public class EvidenceInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string titulo = "Una pista sobre Mila";
    [SerializeField] private string descripcion = "Un documento relacionado con la muerte de Mila Jones.";
    [SerializeField] private string lugar = "Oficina de Artur";
    [SerializeField] private string fecha = "Noche del 14 de octubre";

    private bool recogida = false;

    public string Titulo => titulo;
    public string Descripcion => descripcion;
    public string Lugar => lugar;
    public string Fecha => fecha;
    public bool Recogida => recogida;

    public void Configurar(string nuevoTitulo, string nuevaDescripcion)
    {
        titulo = nuevoTitulo;
        descripcion = nuevaDescripcion;
    }

    public void ConfigurarCompleto(string nuevoTitulo, string nuevaDescripcion, string nuevoLugar, string nuevaFecha)
    {
        titulo = nuevoTitulo;
        descripcion = nuevaDescripcion;
        lugar = nuevoLugar;
        fecha = nuevaFecha;
    }

    public string ObtenerTextoInteraccion()
    {
        return "[E] Examinar: " + titulo;
    }

    public bool PuedeInteractuar()
    {
        return !recogida && gameObject.activeInHierarchy;
    }

    public void Interactuar()
    {
        if (recogida)
            return;

        recogida = true;
        ProceduralAudioManager.AsegurarInstancia().ReproducirPista();

        // Activar el gesto de Artur agachándose para tomar la pista con la mano y sostener la carpeta/maletín
        PlayerMovement arturMov = FindAnyObjectByType<PlayerMovement>();
        if (arturMov != null)
        {
            WorldCharacterVisual vis = arturMov.GetComponent<WorldCharacterVisual>();
            if (vis != null)
                vis.ReproducirGestoRecoger(transform.position, 0.62f, true);
        }

        StartCoroutine(CorrutinaCompletarRecogidaPista());
    }

    private IEnumerator CorrutinaCompletarRecogidaPista()
    {
        // Mantener la pista visible en el suelo 0.34s hasta el fotograma exacto en que la mano de Artur la agarra
        yield return new WaitForSeconds(0.34f);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.enabled = false;

        // Esperar los 0.28s restantes mientras Artur se incorpora sosteniendo el documento en sus manos
        yield return new WaitForSeconds(0.28f);

        EvidenceJournal diario = FindAnyObjectByType<EvidenceJournal>();
        if (diario != null)
            diario.AgregarPista(titulo, descripcion, lugar, fecha);

        if (titulo.Contains("Mila"))
        {
            MilaMemoryCutsceneUI recuerdoUI = MilaMemoryCutsceneUI.AsegurarInstancia();
            if (recuerdoUI != null)
                recuerdoUI.MostrarRecuerdo(titulo, descripcion);
        }

        MissionProgression progresion = FindAnyObjectByType<MissionProgression>();
        if (progresion != null)
            progresion.NotificarPista(titulo);

        Phase2MissionManager misionFase2 = FindAnyObjectByType<Phase2MissionManager>();
        if (misionFase2 != null)
            misionFase2.NotificarPistaRecogida(titulo);

        Debug.Log("PISTA ENCONTRADA: " + titulo);
        gameObject.SetActive(false);
    }
}
