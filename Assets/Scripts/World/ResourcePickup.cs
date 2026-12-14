using UnityEngine;

// Objeto recolectable del escenario en Fase 3: Caja de Munición 9mm, Botiquín Médico o Credencial/Llave de Acceso.
// Se puede recoger pulsando [E] o pasando directamente por encima.
public class ResourcePickup : MonoBehaviour, IInteractable
{
    public enum TipoRecurso
    {
        Municion,
        Botiquin,
        LlaveAcceso
    }

    [SerializeField] private TipoRecurso tipo = TipoRecurso.Municion;
    [SerializeField] private int cantidad = 8;
    [SerializeField] private string nombreRecurso = "Caja de Munición 9mm";
    [SerializeField] private string idLlave = "";
    private bool recogido = false;

    public void Configurar(TipoRecurso tipoRecurso, int cant, string nombre, string llaveId = "")
    {
        tipo = tipoRecurso;
        cantidad = cant;
        nombreRecurso = nombre;
        idLlave = llaveId;
    }

    public string ObtenerTextoInteraccion()
    {
        switch (tipo)
        {
            case TipoRecurso.Municion:
                return $"[E] Recoger {nombreRecurso} (+{cantidad} balas)";
            case TipoRecurso.Botiquin:
                return $"[E] Recoger {nombreRecurso} (+{cantidad} botiquín)";
            case TipoRecurso.LlaveAcceso:
                return $"[E] Tomar credencial: {nombreRecurso}";
            default:
                return $"[E] Recoger {nombreRecurso}";
        }
    }

    public bool PuedeInteractuar()
    {
        return !recogido && gameObject.activeInHierarchy;
    }

    public void Interactuar()
    {
        InterpoladoRecoger(true);
    }

    private void InterpoladoRecoger(bool conGestoAgacharse)
    {
        if (recogido)
            return;

        PlayerResources recursos = PlayerResources.Instancia;
        if (recursos == null)
            recursos = FindAnyObjectByType<PlayerResources>();
        if (recursos == null)
            return;

        recogido = true;

        if (conGestoAgacharse && recursos != null)
        {
            WorldCharacterVisual vis = recursos.GetComponent<WorldCharacterVisual>();
            if (vis != null)
                vis.ReproducirGestoRecoger(transform.position, 0.45f, false);
        }

        switch (tipo)
        {
            case TipoRecurso.Municion:
                recursos.AgregarMunicion(cantidad);
                break;
            case TipoRecurso.Botiquin:
                recursos.AgregarBotiquin(cantidad);
                break;
            case TipoRecurso.LlaveAcceso:
                recursos.RegistrarLlave(idLlave);
                ProceduralAudioManager.AsegurarInstancia().ReproducirPista();
                break;
        }

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (recogido || other == null)
            return;

        if (other.GetComponent<PlayerMovement>() != null && tipo != TipoRecurso.LlaveAcceso)
        {
            InterpoladoRecoger(false);
        }
    }
}
