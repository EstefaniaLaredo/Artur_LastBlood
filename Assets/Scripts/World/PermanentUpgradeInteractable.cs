using UnityEngine;

// Objeto interactuable de Mejora Permanente de Artur (Acto II - Clínica Forense):
// - ChalecoKevlar: Sube la Vida Máxima de Artur de 5 a 7 permanentemente (y +40% de resistencia en peleas 1vs1 Tekken).
// - CargadorTactico9mm: Sube la capacidad del cargador de la pistola 9mm de 8 a 12 balas permanentemente (+12 balas de reserva).
// Dibuja su propio icono pixel-art nítido en Awake() tanto en Play Mode como al guardar Main.unity.
public class PermanentUpgradeInteractable : MonoBehaviour, IInteractable
{
    public enum TipoMejora
    {
        ChalecoKevlar = 0,
        CargadorTactico9mm = 1
    }

    [SerializeField] private TipoMejora tipo = TipoMejora.ChalecoKevlar;
    [SerializeField] private string nombreMejora = "Chaleco Kevlar Subdérmico";
    [SerializeField] private int nuevoValorMaximo = 7;

    private bool yaEquipada = false;

    public void Configurar(TipoMejora tipoMejora, string nombre, int valorObjetivo)
    {
        tipo = tipoMejora;
        nombreMejora = nombre;
        nuevoValorMaximo = valorObjetivo;
        GenerarIconoPixelArt();
    }

    private void Awake()
    {
        GenerarIconoPixelArt();
    }

    private void Update()
    {
        // Flotación suave para destacar el equipo táctico
        float pulso = 1f + Mathf.Sin(Time.time * 3.2f) * 0.05f;
        transform.localScale = new Vector3(pulso, pulso, 1f);
    }

    public string ObtenerTextoInteraccion()
    {
        if (tipo == TipoMejora.ChalecoKevlar)
            return $"[E] Equipar {nombreMejora} (Mejora Permanente: Vida Máxima 5 → {nuevoValorMaximo})";
        return $"[E] Equipar {nombreMejora} (Mejora Permanente: Cargador 9mm 8 → {nuevoValorMaximo} balas)";
    }

    public bool PuedeInteractuar()
    {
        return !yaEquipada && gameObject.activeInHierarchy;
    }

    public void Interactuar()
    {
        if (yaEquipada)
            return;

        PlayerMovement artur = FindAnyObjectByType<PlayerMovement>();
        if (artur == null)
            return;

        yaEquipada = true;
        ProceduralAudioManager.AsegurarInstancia().ReproducirMejoraPermanente();

        PlayerResources recursos = artur.GetComponent<PlayerResources>();
        if (recursos == null)
            recursos = PlayerResources.Instancia != null ? PlayerResources.Instancia : FindAnyObjectByType<PlayerResources>();

        EvidenceJournal diario = FindAnyObjectByType<EvidenceJournal>();

        if (tipo == TipoMejora.ChalecoKevlar)
        {
            Health salud = artur.GetComponent<Health>();
            if (salud != null)
                salud.MejorarVidaMaximaPermanente(nuevoValorMaximo, true);

            if (recursos != null)
                recursos.MarcarChalecoKevlarEquipado();

            CheckpointManager.AsegurarInstancia().MostrarAvisoPersonalizado(
                $"★ MEJORA PERMANENTE: CHALECO KEVLAR EQUIPADO (VIDA MÁXIMA 5 → {nuevoValorMaximo})",
                new Color(0.45f, 0.94f, 1f, 1f),
                3.6f
            );

            if (diario != null)
            {
                diario.AgregarPista(
                    "Equipo Táctico: Chaleco Kevlar Oculto",
                    $"Blindaje balístico ligero recuperado del quirófano del Dr. Kael. Artur lo lleva oculto bajo su gabardina: Vida Máxima aumentada permanentemente a {nuevoValorMaximo}/{nuevoValorMaximo} y mayor aguante en combate cuerpo a cuerpo.",
                    "Clínica Forense Clandestina",
                    "Mejora Permanente"
                );
            }
        }
        else
        {
            if (recursos != null)
                recursos.MejorarCargadorPermanente(nuevoValorMaximo, 12);

            CheckpointManager.AsegurarInstancia().MostrarAvisoPersonalizado(
                $"★ MEJORA PERMANENTE: CARGADOR TÁCTICO 9MM (8 → {nuevoValorMaximo} BALAS + MUNICIÓN)",
                new Color(1f, 0.84f, 0.28f, 1f),
                3.6f
            );

            if (diario != null)
            {
                diario.AgregarPista(
                    "Equipo Táctico: Cargador Extendido 9mm",
                    $"Cargador militar de doble hilera incautado a los sicarios de Salazar en la morgue. La pistola 9mm de Artur amplía permanentemente su capacidad de 8 a {nuevoValorMaximo} disparos por cargador.",
                    "Morgue — Clínica Forense",
                    "Mejora Permanente"
                );
            }
        }

        // Animación de agacharse a recoger equipo táctico
        WorldCharacterVisual vis = artur.GetComponent<WorldCharacterVisual>();
        if (vis != null)
            vis.ReproducirGestoRecoger(transform.position, 0.55f, false);

        Destroy(gameObject);
    }

    private void GenerarIconoPixelArt()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = gameObject.AddComponent<SpriteRenderer>();

        sr.sortingOrder = 7;

        const int res = 48;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

        if (tipo == TipoMejora.ChalecoKevlar)
            PintarChalecoKevlar(tex, res);
        else
            PintarCargadorExtendido(tex, res);

        tex.Apply();
        Sprite sp = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), 38f);
        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
        sr.sprite = sp;
        sr.color = Color.white;
    }

    private static void PintarChalecoKevlar(Texture2D tex, int res)
    {
        Color kevlarBase = new Color(0.16f, 0.21f, 0.27f, 1f);
        Color placaTrauma = new Color(0.24f, 0.31f, 0.39f, 1f);
        Color bordeOsc = new Color(0.07f, 0.09f, 0.12f, 1f);
        Color acentoCian = new Color(0.32f, 0.86f, 0.98f, 1f);
        Color hebilla = new Color(0.75f, 0.80f, 0.86f, 1f);

        int cx = res / 2;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                tex.SetPixel(x, y, Color.clear);

                int dx = Mathf.Abs(x - cx);

                // Hombreras tácticas superiores (y = 31..42)
                bool enHombrera = (y >= 31 && y <= 42 && dx >= 6 && dx <= 14);
                // Torso blindado del chaleco (y = 7..32)
                bool enTorso = (y >= 7 && y <= 32 && dx <= 15);
                // Escote en V del cuello
                if (y >= 29 && dx < (y - 26))
                    enTorso = false;

                if (!enHombrera && !enTorso)
                    continue;

                bool borde = (y == 7 || y == 42 || dx == 15 || (enHombrera && (dx == 6 || dx == 14)));
                if (borde)
                {
                    tex.SetPixel(x, y, bordeOsc);
                    continue;
                }

                // Placa balística central y cinchas MOLLE
                if (y >= 13 && y <= 26 && dx <= 9)
                {
                    bool ribete = (y == 13 || y == 26 || dx == 9);
                    tex.SetPixel(x, y, ribete ? acentoCian : placaTrauma);
                }
                else if (y == 35 && dx >= 8 && dx <= 12)
                {
                    tex.SetPixel(x, y, hebilla);
                }
                else if (y % 4 == 0)
                {
                    tex.SetPixel(x, y, bordeOsc);
                }
                else
                {
                    tex.SetPixel(x, y, kevlarBase);
                }
            }
        }
    }

    private static void PintarCargadorExtendido(Texture2D tex, int res)
    {
        Color aceroNegro = new Color(0.16f, 0.18f, 0.22f, 1f);
        Color aceroBrillo = new Color(0.32f, 0.36f, 0.42f, 1f);
        Color zapata = new Color(0.08f, 0.09f, 0.11f, 1f);
        Color latonBala = new Color(0.98f, 0.78f, 0.22f, 1f);
        Color cobrePunta = new Color(0.88f, 0.46f, 0.20f, 1f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                tex.SetPixel(x, y, Color.clear);

                // Ligera inclinación táctica del cargador largo
                int desplazamientoX = (y - 20) / 5;
                int cx = 23 + desplazamientoX;

                // Bala 9mm asomando en los labios superiores del cargador (y = 36..41)
                if (y >= 36 && y <= 41 && x >= cx - 5 && x <= cx + 6)
                {
                    tex.SetPixel(x, y, x > cx + 2 ? cobrePunta : latonBala);
                    continue;
                }

                // Zapata reforzada inferior (y = 5..9)
                if (y >= 5 && y <= 9 && x >= cx - 8 && x <= cx + 8)
                {
                    tex.SetPixel(x, y, y == 9 ? latonBala : zapata);
                    continue;
                }

                // Cuerpo metálico del cargador extendido de 12 balas (y = 10..36)
                if (y >= 10 && y <= 36 && x >= cx - 6 && x <= cx + 6)
                {
                    bool borde = (x == cx - 6 || x == cx + 6 || y == 36);
                    if (borde)
                    {
                        tex.SetPixel(x, y, zapata);
                    }
                    else if (x == cx - 4)
                    {
                        tex.SetPixel(x, y, aceroBrillo);
                    }
                    // Ventanillas laterales testigo dejando ver las balas doradas dentro
                    else if (x >= cx + 1 && x <= cx + 3 && y >= 14 && y <= 32 && (y % 4 != 0))
                    {
                        tex.SetPixel(x, y, latonBala);
                    }
                    else
                    {
                        tex.SetPixel(x, y, aceroNegro);
                    }
                }
            }
        }
    }
}
