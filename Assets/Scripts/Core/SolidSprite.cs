using UnityEngine;

// Generador procedural de Pixel Art 2D top-down y cargador automático de sprites externos.
// Si colocas un PNG en Assets/Resources/Sprites/ con el nombre del objeto (ej. Artur.png, Muro.png, Pista.png),
// lo usará automáticamente; si no existe, dibuja pixel art detallado por código.
public class SolidSprite : MonoBehaviour
{
    [SerializeField] private Color color = Color.white;
    [SerializeField] private Vector2 tamaño = Vector2.one;
    [SerializeField] private bool circular;
    [SerializeField] private int ordenCapa = 0;
    [SerializeField] private Sprite spritePersonalizado;

    private void Awake()
    {
        GenerarSprite();
    }

    public void Configurar(Color nuevoColor, Vector2 nuevoTamaño, bool formaCircular)
    {
        Configurar(nuevoColor, nuevoTamaño, formaCircular, DeterminarOrdenPorDefecto());
    }

    public void Configurar(Color nuevoColor, Vector2 nuevoTamaño, bool formaCircular, int nuevoOrden)
    {
        color = nuevoColor;
        tamaño = nuevoTamaño;
        circular = formaCircular;
        ordenCapa = nuevoOrden;

        GenerarSprite();
    }

    private int DeterminarOrdenPorDefecto()
    {
        if (gameObject.name.StartsWith("Suelo") || gameObject.name.StartsWith("Zona"))
            return -10;
        if (gameObject.name == "Artur")
            return 10;
        if (gameObject.name.StartsWith("Documento") || gameObject.name.StartsWith("Pista") || gameObject.name.StartsWith("Evidencia"))
            return 5;
        if (gameObject.name.StartsWith("Muro") || gameObject.name.StartsWith("Mueble"))
            return 1;
        return 0;
    }

    public static Texture2D CargarTexturaNPCPixelArt(string nombreObj)
    {
        string clave = null;
        if (nombreObj.Contains("Cuervo")) clave = "Cuervo";
        else if (nombreObj.Contains("Valeria")) clave = "Valeria";
        else if (nombreObj.Contains("Kael")) clave = "DrKael";
        else if (nombreObj.Contains("Salazar") || nombreObj.Contains("Vibora")) clave = "Salazar";
        else if (nombreObj.Contains("Elena") || nombreObj.Contains("Vega")) clave = "ElenaVega";
        else if (nombreObj.Contains("Krov")) clave = "Krov";

        if (string.IsNullOrEmpty(clave))
            return null;

        Texture2D resTex = Resources.Load<Texture2D>("NPCSprites/" + clave);
        if (resTex != null)
        {
            resTex.filterMode = FilterMode.Point;
            resTex.wrapMode = TextureWrapMode.Clamp;
            return resTex;
        }

        string rutaStream = System.IO.Path.Combine(Application.streamingAssetsPath, "NPCSprites/" + clave + ".png");
        if (System.IO.File.Exists(rutaStream))
        {
            byte[] bytes = System.IO.File.ReadAllBytes(rutaStream);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (tex.LoadImage(bytes))
            {
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                return tex;
            }
        }
        return null;
    }

    public static float ObtenerAlturaMundoNPC(string nombreObj)
    {
        if (nombreObj.Contains("Krov")) return 1.98f;
        if (nombreObj.Contains("Salazar") || nombreObj.Contains("Vibora")) return 1.90f;
        if (nombreObj.Contains("Valeria") || nombreObj.Contains("Elena") || nombreObj.Contains("Vega")) return 1.80f;
        return 1.86f;
    }

    private Sprite IntentarCargarSpriteExterno(string nombre)
    {
        if (spritePersonalizado != null)
            return spritePersonalizado;

        // 1. Buscar por nombre exacto en Assets/Resources/Sprites/
        Sprite exacto = Resources.Load<Sprite>("Sprites/" + nombre);
        if (exacto != null)
            return exacto;

        // 2. Buscar por categoría general
        if (nombre.StartsWith("Guardia") || nombre.StartsWith("Maton") || nombre.StartsWith("Seguridad"))
            return Resources.Load<Sprite>("Sprites/Enemigo");
        if (nombre.StartsWith("Pista") || nombre.StartsWith("Documento") || nombre.StartsWith("Evidencia"))
            return Resources.Load<Sprite>("Sprites/Pista");
        if (nombre.StartsWith("Puerta"))
            return Resources.Load<Sprite>("Sprites/Puerta");
        if (nombre.StartsWith("Muro") || nombre.StartsWith("Fachada"))
            return Resources.Load<Sprite>("Sprites/Muro");

        return null;
    }

    private void GenerarSprite()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer == null)
            renderer = gameObject.AddComponent<SpriteRenderer>();

        renderer.sortingOrder = ordenCapa != 0 ? ordenCapa : DeterminarOrdenPorDefecto();

        string n = gameObject.name;

        // Si es Artur o un enemigo del mundo, usar su sprite 2D real de cuerpo completo (gabardina, cabello, barba y caminata)
        bool esArtur = (n == "Artur");
        bool esEnemigoMundo = circular && (n.StartsWith("Guardia") || n.StartsWith("Maton") || n.StartsWith("Seguridad") || n.StartsWith("Perseguidor") || n.StartsWith("Defensivo") || n.StartsWith("Jefe") || n.StartsWith("Encapuchado") || n.StartsWith("Trajeado") || n.StartsWith("Escolta"));
        if (esArtur || esEnemigoMundo)
        {
            WorldCharacterVisual visualReal = GetComponent<WorldCharacterVisual>();
            if (visualReal == null)
                visualReal = gameObject.AddComponent<WorldCharacterVisual>();

            bool esAgilVibora = n.Contains("Salazar") || n.Contains("Vibora") || n.StartsWith("Encapuchado");
            bool esPesado = !esAgilVibora && (n.Contains("Elite") || n.Contains("Seguridad") || n.Contains("Defensivo") || n.Contains("Trajeado") || n.Contains("Jefe"));
            WorldCharacterVisual.TipoVisualMundo tipoVis = esArtur
                ? WorldCharacterVisual.TipoVisualMundo.Artur
                : (esPesado ? WorldCharacterVisual.TipoVisualMundo.EnemigoPesado : WorldCharacterVisual.TipoVisualMundo.EnemigoLigero);

            visualReal.Configurar(tipoVis, esArtur ? 12 : 11);
            return;
        }

        Sprite externo = IntentarCargarSpriteExterno(n);
        if (externo != null)
        {
            renderer.sprite = externo;
            renderer.color = Color.white;
            Vector2 bounds = externo.bounds.size;
            float sx = bounds.x > 0.001f ? tamaño.x / bounds.x : tamaño.x;
            float sy = bounds.y > 0.001f ? tamaño.y / bounds.y : tamaño.y;
            transform.localScale = new Vector3(sx, sy, 1f);
        }
        else
        {
            bool esNPC = circular && n.StartsWith("NPC_");
            Texture2D npcTex = esNPC ? CargarTexturaNPCPixelArt(n) : null;
            if (npcTex != null)
            {
                float alturaMundo = ObtenerAlturaMundoNPC(n);
                float ppuNpc = npcTex.height / Mathf.Max(0.5f, alturaMundo);
                renderer.sprite = Sprite.Create(npcTex, new Rect(0, 0, npcTex.width, npcTex.height), new Vector2(0.5f, 0.08f), ppuNpc);
                renderer.color = Color.white;
                transform.localScale = Vector3.one;
            }
            else
            {
                Texture2D texture = GenerarTexturaPixelArt(n);
                float ppu = esNPC ? 42f : (float)texture.width;
                renderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, esNPC ? 0.14f : .5f), ppu);
                renderer.color = Color.white;
                transform.localScale = esNPC ? Vector3.one : new Vector3(tamaño.x, tamaño.y, 1f);
            }
        }

        // El sprite mide 1x1 y el objeto se escala a "tamaño": un collider sólido debe medir 1x1 local
        // (así coincide exactamente con lo que se ve). Los triggers (puertas, pistas) conservan su tamaño.
        BoxCollider2D caja = GetComponent<BoxCollider2D>();
        if (caja != null && !caja.isTrigger)
        {
            caja.size = Vector2.one;
            caja.offset = Vector2.zero;
        }
    }

    private Texture2D GenerarTexturaPixelArt(string n)
    {
        const int res = 48;
        Texture2D tex = new Texture2D(res, res);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        bool esPersonaje = circular && (n == "Artur" || n.StartsWith("Guardia") || n.StartsWith("Maton") || n.StartsWith("Seguridad") || n.StartsWith("NPC_"));
        bool esBotiquin = n.StartsWith("Botiquin");
        bool esMunicion = n.StartsWith("Municion");
        bool esPista = n.StartsWith("Pista") || n.StartsWith("Documento") || n.StartsWith("Evidencia");
        bool esPuerta = n.StartsWith("Puerta");
        bool esMuro = n.StartsWith("Muro") || n.StartsWith("Fachada") || n.StartsWith("Columna");
        bool esCaja = n.StartsWith("Cajas") || n.StartsWith("Cajon");
        bool esPlanta = n.Contains("Planta");
        bool esSofa = n.Contains("Sofa") || n.Contains("Sillon");
        bool esMesa = n.Contains("Escritorio") || n.Contains("Mesa") || n.Contains("Mostrador") || n.Contains("Estanteria");
        bool esArchivador = n.Contains("Archivador");
        bool esSuelo = n.StartsWith("Suelo") || n.StartsWith("Asfalto") || n.StartsWith("Acera") || n.StartsWith("Parquet") || n.StartsWith("Baldosa") || n.StartsWith("Alfombra");

        if (esPersonaje)
        {
            Texture2D texNpc = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            texNpc.filterMode = FilterMode.Point;
            texNpc.wrapMode = TextureWrapMode.Clamp;
            PintarPersonajeTopDown(texNpc, 64, n);
            texNpc.Apply();
            return texNpc;
        }
        else if (esBotiquin)
        {
            PintarBotiquinMedico(tex, res);
        }
        else if (esMunicion)
        {
            PintarCajaMunicion9mm(tex, res);
        }
        else if (esPista)
        {
            PintarCarpetaPista(tex, res);
        }
        else if (esPuerta)
        {
            PintarPuerta(tex, res);
        }
        else if (esMuro)
        {
            PintarMuroBiselado(tex, res);
        }
        else if (esCaja)
        {
            PintarCajaMadera(tex, res);
        }
        else if (esPlanta)
        {
            PintarPlantaMaceta(tex, res);
        }
        else if (esSofa)
        {
            PintarSofa(tex, res);
        }
        else if (esMesa)
        {
            PintarMesaMadera(tex, res, n.Contains("Escritorio"));
        }
        else if (esArchivador)
        {
            PintarArchivador(tex, res);
        }
        else if (circular)
        {
            PintarCirculoSuave(tex, res);
        }
        else if (esSuelo)
        {
            PintarSueloTexturizado(tex, res, n);
        }
        else
        {
            PintarRectanguloBiselado(tex, res);
        }

        tex.Apply();
        return tex;
    }

    // Personaje NPC 2D de cuerpo entero (64x64) con proporciones estilizadas, brazos, chaqueta/gabardina/bata,
    // piernas separadas, botas, cuello y detalles únicos (gorro de El Cuervo, bob de Valeria, lentes/bata de Kael, placa de Elena).
    private void PintarPersonajeTopDown(Texture2D tex, int res, string n)
    {
        bool esValeria = n.Contains("Valeria");
        bool esKael = n.Contains("Kael");
        bool esElena = n.Contains("Elena") || n.Contains("Vega");
        bool esCuervo = n.Contains("Cuervo");

        Color sombra = new Color(0f, 0f, 0f, 0.45f);
        Color contorno = new Color(0.05f, 0.05f, 0.07f, 1f);
        Color ropa = esKael ? new Color(0.84f, 0.89f, 0.92f, 1f)
            : (esValeria ? new Color(0.58f, 0.12f, 0.24f, 1f)
            : (esElena ? new Color(0.14f, 0.24f, 0.42f, 1f)
            : new Color(0.36f, 0.26f, 0.18f, 1f)));
        Color ropaSombra = MultiplicarColor(ropa, 0.62f);
        Color camisa = esValeria ? new Color(0.10f, 0.09f, 0.12f, 1f)
            : (esElena ? new Color(0.55f, 0.66f, 0.78f, 1f)
            : (esKael ? new Color(0.12f, 0.14f, 0.18f, 1f)
            : new Color(0.16f, 0.18f, 0.22f, 1f)));
        Color pantalon = esValeria ? new Color(0.10f, 0.09f, 0.12f, 1f) : new Color(0.13f, 0.15f, 0.20f, 1f);
        Color piel = esKael ? new Color(0.84f, 0.77f, 0.72f, 1f) : new Color(0.86f, 0.70f, 0.56f, 1f);
        Color pielSombra = MultiplicarColor(piel, 0.76f);
        Color pelo = esKael ? new Color(0.28f, 0.31f, 0.36f, 1f)
            : (esElena ? new Color(0.24f, 0.14f, 0.11f, 1f)
            : new Color(0.14f, 0.11f, 0.11f, 1f));

        int cx = res / 2;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                tex.SetPixel(x, y, Color.clear);

                // Sombra ovalada en el suelo
                float sx = (x - cx) / 14f;
                float sy = (y - 6f) / 3.8f;
                if (sx * sx + sy * sy <= 1f)
                    tex.SetPixel(x, y, sombra);

                // Piernas separadas y botas (y = 6..23)
                bool piernaIzq = (x >= cx - 7 && x <= cx - 2);
                bool piernaDer = (x >= cx + 2 && x <= cx + 7);
                if (y >= 6 && y <= 23 && (piernaIzq || piernaDer))
                {
                    bool bota = y <= 10;
                    bool bordeP = (x == cx - 7 || x == cx - 2 || x == cx + 2 || x == cx + 7 || y == 6);
                    tex.SetPixel(x, y, bordeP ? contorno : (bota ? new Color(0.08f, 0.08f, 0.10f, 1f) : pantalon));
                }

                // Gabardina / bata / abrigo (y = 18..43) + brazos separados a los lados
                int yAbrigoMin = (esValeria || esKael || esElena || esCuervo) ? 18 : 22;
                int semiAnchoTorso = (y >= 36) ? 10 : 8;
                bool enTorso = (y >= yAbrigoMin && y <= 43 && Mathf.Abs(x - cx) <= semiAnchoTorso);
                bool brazoIzq = (y >= 24 && y <= 41 && x >= cx - 12 && x <= cx - 8);
                bool brazoDer = (y >= 24 && y <= 41 && x >= cx + 8 && x <= cx + 12);

                if (enTorso)
                {
                    bool bordeT = Mathf.Abs(x - cx) == semiAnchoTorso || y == yAbrigoMin || y == 43;
                    if (bordeT)
                    {
                        tex.SetPixel(x, y, contorno);
                    }
                    else if (Mathf.Abs(x - cx) <= 2 && y >= 24)
                    {
                        tex.SetPixel(x, y, (y == 24 || y == 25) ? new Color(0.55f, 0.45f, 0.25f, 1f) : camisa); // Camisa + cinturón
                    }
                    else if (Mathf.Abs(x - cx) == 3 && y >= 32 && y <= 42)
                    {
                        tex.SetPixel(x, y, ropaSombra); // Solapa del abrigo
                    }
                    else
                    {
                        Color ct = ropa;
                        if (esKael && ((x >= cx + 4 && x <= cx + 6 && y >= 22 && y <= 26) || (x == cx - 5 && y == 28)))
                            ct = new Color(0.68f, 0.10f, 0.12f, 1f); // Sangre en bata
                        if (esElena && x >= cx + 4 && x <= cx + 6 && y >= 35 && y <= 38)
                            ct = new Color(0.95f, 0.78f, 0.22f, 1f); // Placa dorada
                        tex.SetPixel(x, y, ct);
                    }
                }
                else if (brazoIzq || brazoDer)
                {
                    bool mano = y <= 27;
                    bool bordeB = (x == cx - 12 || x == cx + 12 || y == 24 || y == 41);
                    tex.SetPixel(x, y, bordeB ? contorno : (mano ? piel : ropaSombra));
                }

                // Cuello (y = 43..46)
                if (y >= 43 && y <= 46 && Mathf.Abs(x - cx) <= 2)
                    tex.SetPixel(x, y, pielSombra);

                // Cabeza ovalada (y = 45..59)
                float hx = (x - cx) / 6.8f;
                float hy = (y - 51.5f) / 7.2f;
                float dh = hx * hx + hy * hy;
                if (dh <= 1f)
                {
                    if (dh >= 0.80f)
                    {
                        tex.SetPixel(x, y, contorno);
                    }
                    else if (y >= 54 || (esValeria && y >= 47 && Mathf.Abs(x - cx) >= 4))
                    {
                        // Gorro de lana para El Cuervo, cabello para el resto
                        tex.SetPixel(x, y, esCuervo ? new Color(0.15f, 0.16f, 0.19f, 1f) : pelo);
                    }
                    else
                    {
                        Color cf = piel;
                        if (y == 51 && (x == cx - 2 || x == cx + 2))
                            cf = esKael ? new Color(0.45f, 0.94f, 1f, 1f) : contorno; // Ojos / gafas
                        else if (esCuervo && y <= 48 && Mathf.Abs(x - cx) <= 4)
                            cf = pielSombra; // Barba de El Cuervo
                        else if (y == 48 && Mathf.Abs(x - cx) <= 1)
                            cf = esValeria ? new Color(0.65f, 0.12f, 0.18f, 1f) : pielSombra; // Boca
                        tex.SetPixel(x, y, cf);
                    }
                }
            }
        }
    }

    // Maletín de Botiquín Médico 2D con asa superior, cierres metálicos y cruz roja/blanca central
    public static void PintarBotiquinMedico(Texture2D tex, int res)
    {
        Color blancoMaletin = new Color(0.93f, 0.95f, 0.96f, 1f);
        Color sombraMaletin = new Color(0.70f, 0.75f, 0.80f, 1f);
        Color bordeMetal = new Color(0.18f, 0.22f, 0.26f, 1f);
        Color cruzRoja = new Color(0.90f, 0.14f, 0.18f, 1f);
        Color brocheVerde = new Color(0.20f, 0.85f, 0.45f, 1f);

        int cx = res / 2;
        int cy = res / 2 - 2;

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                tex.SetPixel(x, y, Color.clear);

                // Asa superior del maletín (y = 35..41, x = 16..31)
                if (y >= 35 && y <= 41 && x >= 16 && x <= 31)
                {
                    bool huecoAsa = (y >= 35 && y <= 38 && x >= 19 && x <= 28);
                    if (!huecoAsa)
                        tex.SetPixel(x, y, bordeMetal);
                }

                // Cuerpo rectangular del botiquín (x = 6..41, y = 8..35)
                if (x >= 6 && x <= 41 && y >= 8 && y <= 35)
                {
                    bool borde = (x <= 8 || x >= 39 || y <= 10 || y >= 33);
                    if (borde)
                    {
                        tex.SetPixel(x, y, bordeMetal);
                        continue;
                    }

                    tex.SetPixel(x, y, y < 14 ? sombraMaletin : blancoMaletin);

                    // Broches superiores
                    if (y >= 31 && y <= 33 && ((x >= 12 && x <= 15) || (x >= 32 && x <= 35)))
                        tex.SetPixel(x, y, brocheVerde);

                    // Cruz médica roja nítida en el centro
                    bool brazoVert = Mathf.Abs(x - cx) <= 3 && Mathf.Abs(y - cy) <= 8;
                    bool brazoHoriz = Mathf.Abs(x - cx) <= 8 && Mathf.Abs(y - cy) <= 3;
                    if (brazoVert || brazoHoriz)
                        tex.SetPixel(x, y, cruzRoja);
                }
            }
        }
    }

    // Caja táctica abierta con 3 balas doradas 9mm visibles (punta de cobre + casquillo de latón brillante)
    public static void PintarCajaMunicion9mm(Texture2D tex, int res)
    {
        Color cajaMilitar = new Color(0.16f, 0.20f, 0.15f, 1f);
        Color bordeCaja = new Color(0.08f, 0.10f, 0.08f, 1f);
        Color latonCasquillo = new Color(0.96f, 0.78f, 0.22f, 1f);
        Color latonSombra = new Color(0.72f, 0.54f, 0.12f, 1f);
        Color puntaCobre = new Color(0.88f, 0.45f, 0.20f, 1f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                tex.SetPixel(x, y, Color.clear);

                // Base de la caja táctica (x = 5..42, y = 6..26)
                if (x >= 5 && x <= 42 && y >= 6 && y <= 26)
                {
                    bool borde = (x <= 7 || x >= 40 || y <= 8 || y >= 24);
                    tex.SetPixel(x, y, borde ? bordeCaja : cajaMilitar);
                }

                // 3 Balas 9mm verticales sobresaliendo (centros en x = 14, 24, 34)
                int[] centrosBalas = { 14, 24, 34 };
                for (int b = 0; b < 3; b++)
                {
                    int bx = centrosBalas[b];
                    // Culote y casquillo de latón (y = 11..29)
                    if (y >= 11 && y <= 29 && Mathf.Abs(x - bx) <= 3)
                    {
                        if (y == 12)
                            tex.SetPixel(x, y, bordeCaja); // Ranura del culote
                        else
                            tex.SetPixel(x, y, (x > bx) ? latonSombra : latonCasquillo);
                    }
                    // Ojiva / Punta redondeada de cobre (y = 30..39)
                    else if (y >= 30 && y <= 39)
                    {
                        float anchoPunta = Mathf.Lerp(3.2f, 0.6f, (y - 30f) / 9f);
                        if (Mathf.Abs(x - bx) <= anchoPunta)
                            tex.SetPixel(x, y, puntaCobre);
                    }
                }
            }
        }
    }

    // Dossier / Carpeta confidencial con hoja blanca, texto y sello rojo
    private void PintarCarpetaPista(Texture2D tex, int res)
    {
        Color carpeta = color;
        Color bordeCarpeta = MultiplicarColor(color, 0.55f);
        Color papel = new Color(0.95f, 0.94f, 0.88f, 1f);
        Color lineaTexto = new Color(0.22f, 0.24f, 0.28f, 1f);
        Color selloRojo = new Color(0.85f, 0.18f, 0.18f, 1f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                if (x < 4 || x >= res - 4 || y < 5 || y >= res - 5)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                // Borde exterior de la carpeta
                if (x < 7 || x >= res - 7 || y < 8 || y >= res - 8)
                {
                    tex.SetPixel(x, y, bordeCarpeta);
                    continue;
                }

                tex.SetPixel(x, y, carpeta);

                // Hoja de papel interior
                if (x >= 11 && x < res - 10 && y >= 10 && y < res - 10)
                {
                    tex.SetPixel(x, y, papel);

                    // Renglones de texto simulados
                    if (y % 5 == 0 && x >= 14 && x < res - 14 && y < res - 14)
                        tex.SetPixel(x, y, lineaTexto);

                    // Sello rojo "CONFIDENCIAL" en esquina inferior derecha
                    if (x >= res - 21 && x < res - 12 && y >= 12 && y < 19)
                        tex.SetPixel(x, y, selloRojo);
                }
            }
        }
    }

    // Puerta con marco metálico, paneles dobles y franja luminosa
    private void PintarPuerta(Texture2D tex, int res)
    {
        Color marco = MultiplicarColor(color, 0.45f);
        Color hoja = MultiplicarColor(color, 0.85f);
        Color brillo = MultiplicarColor(color, 1.35f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                if (x < 3 || x >= res - 3 || y < 3 || y >= res - 3)
                    tex.SetPixel(x, y, marco);
                else if (Mathf.Abs(x - res / 2) <= 1)
                    tex.SetPixel(x, y, marco); // Junta central de puerta doble
                else if (y >= res - 9 && y < res - 5 && x > 8 && x < res - 8)
                    tex.SetPixel(x, y, brillo); // Indicador luminoso de entrada
                else
                    tex.SetPixel(x, y, hoja);
            }
        }
    }

    // Muro 3D top-down con bisel iluminado arriba, sombra abajo y juntas de ladrillo/hormigón
    private void PintarMuroBiselado(Texture2D tex, int res)
    {
        Color bordeOscuro = MultiplicarColor(color, 0.42f);
        Color biselLuz = MultiplicarColor(color, 1.30f);
        Color junta = MultiplicarColor(color, 0.78f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                if (x < 2 || x >= res - 2 || y < 2 || y >= res - 2)
                    tex.SetPixel(x, y, bordeOscuro);
                else if (y >= res - 6 || x < 5)
                    tex.SetPixel(x, y, biselLuz);
                else if (y < 6 || x >= res - 5)
                    tex.SetPixel(x, y, MultiplicarColor(color, 0.65f));
                else if (y % 12 == 0 || ((x + (y / 12) * 16) % 24 == 0))
                    tex.SetPixel(x, y, junta);
                else
                    tex.SetPixel(x, y, color);
            }
        }
    }

    // Caja de madera industrial con refuerzos diagonales
    private void PintarCajaMadera(Texture2D tex, int res)
    {
        Color borde = MultiplicarColor(color, 0.50f);
        Color tablon = MultiplicarColor(color, 1.12f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                bool marco = x < 5 || x >= res - 5 || y < 5 || y >= res - 5;
                bool diagonal = Mathf.Abs(x - y) <= 2 || Mathf.Abs(x - (res - 1 - y)) <= 2;

                if (x < 2 || x >= res - 2 || y < 2 || y >= res - 2)
                    tex.SetPixel(x, y, MultiplicarColor(color, 0.35f));
                else if (marco || diagonal)
                    tex.SetPixel(x, y, tablon);
                else if (y % 8 == 0)
                    tex.SetPixel(x, y, borde);
                else
                    tex.SetPixel(x, y, color);
            }
        }
    }

    // Planta decorativa vista desde arriba con maceta de terracota
    private void PintarPlantaMaceta(Texture2D tex, int res)
    {
        Vector2 c = new Vector2(res * 0.5f, res * 0.5f);
        Color maceta = new Color(0.55f, 0.26f, 0.14f, 1f);
        Color hojaClara = MultiplicarColor(color, 1.35f);
        Color hojaOscura = MultiplicarColor(color, 0.65f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c);
                if (d > 21f)
                    tex.SetPixel(x, y, Color.clear);
                else if (d > 17.5f)
                    tex.SetPixel(x, y, maceta);
                else if ((x + y) % 5 == 0 || d < 6f)
                    tex.SetPixel(x, y, hojaClara);
                else if ((x * y) % 7 == 0)
                    tex.SetPixel(x, y, hojaOscura);
                else
                    tex.SetPixel(x, y, color);
            }
        }
    }

    // Sofá acolchado con reposabrazos y costuras
    private void PintarSofa(Texture2D tex, int res)
    {
        Color borde = MultiplicarColor(color, 0.50f);
        Color cojin = MultiplicarColor(color, 1.15f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                if (x < 2 || x >= res - 2 || y < 2 || y >= res - 2)
                    tex.SetPixel(x, y, borde);
                else if (y >= res - 10 || x < 7 || x >= res - 7)
                    tex.SetPixel(x, y, MultiplicarColor(color, 0.80f)); // Respaldo y apoyabrazos
                else if (x == res / 2 || x == res / 3 || x == (res * 2) / 3)
                    tex.SetPixel(x, y, borde); // Costura entre cojines
                else
                    tex.SetPixel(x, y, cojin);
            }
        }
    }

    // Escritorio o mesa de madera con veta y carpeta de trabajo
    private void PintarMesaMadera(Texture2D tex, int res, bool conCarpeta)
    {
        Color borde = MultiplicarColor(color, 0.48f);
        Color veta = MultiplicarColor(color, 0.88f);
        Color tapete = new Color(0.14f, 0.24f, 0.18f, 1f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                if (x < 3 || x >= res - 3 || y < 3 || y >= res - 3)
                    tex.SetPixel(x, y, borde);
                else if (conCarpeta && x > 14 && x < res - 14 && y > 10 && y < res - 12)
                    tex.SetPixel(x, y, tapete);
                else if (y % 6 == 0)
                    tex.SetPixel(x, y, veta);
                else
                    tex.SetPixel(x, y, color);
            }
        }
    }

    // Archivador metálico con tiradores
    private void PintarArchivador(Texture2D tex, int res)
    {
        Color borde = MultiplicarColor(color, 0.50f);
        Color metalClaro = MultiplicarColor(color, 1.25f);
        Color tirador = new Color(0.78f, 0.80f, 0.84f, 1f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                if (x < 2 || x >= res - 2 || y < 2 || y >= res - 2 || y == res / 2)
                    tex.SetPixel(x, y, borde);
                else if (x > res / 2 - 5 && x < res / 2 + 5 && (y == 6 || y == res / 2 + 6))
                    tex.SetPixel(x, y, tirador);
                else if (x < 5 || y > res - 5)
                    tex.SetPixel(x, y, metalClaro);
                else
                    tex.SetPixel(x, y, color);
            }
        }
    }

    // Suelos con textura sutil de asfalto, parquet, hormigón o alfombra
    private void PintarSueloTexturizado(Texture2D tex, int res, string n)
    {
        Color variacionOscura = MultiplicarColor(color, 0.90f);
        Color variacionClara = MultiplicarColor(color, 1.10f);
        bool esBaldosa = n.StartsWith("Baldosa") || n.StartsWith("Acera");

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                if (esBaldosa && (x == 0 || y == 0 || x == res - 1 || y == res - 1))
                {
                    tex.SetPixel(x, y, variacionOscura);
                    continue;
                }

                int hash = ((x * 73856093) ^ (y * 19349663)) & 0xFF;
                if (hash < 22)
                    tex.SetPixel(x, y, variacionOscura);
                else if (hash > 238)
                    tex.SetPixel(x, y, variacionClara);
                else
                    tex.SetPixel(x, y, color);
            }
        }
    }

    private void PintarCirculoSuave(Texture2D tex, int res)
    {
        Vector2 c = new Vector2((res - 1) * 0.5f, (res - 1) * 0.5f);
        float radio = res * 0.46f;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c);
                tex.SetPixel(x, y, d <= radio ? color : Color.clear);
            }
        }
    }

    private void PintarRectanguloBiselado(Texture2D tex, int res)
    {
        Color borde = MultiplicarColor(color, 0.72f);
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                bool enBorde = color.a > 0.5f && (x == 0 || y == 0 || x == res - 1 || y == res - 1);
                tex.SetPixel(x, y, enBorde ? borde : color);
            }
        }
    }

    private static Color MultiplicarColor(Color baseColor, float factor)
    {
        return new Color(
            Mathf.Clamp01(baseColor.r * factor),
            Mathf.Clamp01(baseColor.g * factor),
            Mathf.Clamp01(baseColor.b * factor),
            baseColor.a
        );
    }
}
