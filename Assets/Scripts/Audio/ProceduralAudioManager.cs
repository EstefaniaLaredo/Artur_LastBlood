using UnityEngine;

// Sintetizador de audio procedural en tiempo real (sin archivos MP3/WAV externos).
// Incluye efectos de alta presencia (44100 Hz, armónicos medios/agudos audibles en cualquier altavoz)
// para exploración y un banco dedicado de sonidos arcade para la pelea estilo Tekken + música de combate.
public class ProceduralAudioManager : MonoBehaviour
{
    public static ProceduralAudioManager Instancia { get; private set; }

    private AudioSource fuenteEfectos;
    private AudioSource fuenteLluvia;
    private AudioSource fuenteMusicaPelea;
    private AudioSource fuenteMusicaContexto;

    // Bandas sonoras adaptativas por estado y zona
    private AudioClip clipMusicaMenu;
    private AudioClip clipMusicaCalleNoir;
    private AudioClip clipMusicaAlmacenSigilo;
    private AudioClip clipMusicaClubVortex;
    private AudioClip clipMusicaRecuerdoMila;
    private AudioClip clipMusicaMetroSubterraneo;
    private AudioClip clipMusicaClinicaForense;
    private AudioClip clipMusicaCasinoSangreReal;
    private AudioClip clipMusicaComisaria;
    private AudioClip clipMusicaMatadero;
    private AudioClip clipSirenaAlarma;

    // Sonidos electrónicos del Teclado Numérico, Cámaras Láser, Cajas Eléctricas y Mejoras
    private AudioClip clipBeepKeypad;
    private AudioClip clipCodigoCorrecto;
    private AudioClip clipCodigoError;
    private AudioClip clipAlarmaCamara;
    private AudioClip clipCorteElectrico;
    private AudioClip clipMejoraPermanente;

    private LocationID zonaActualMusica = LocationID.Calle;
    private bool videoEnReproduccion = false;

    private AudioClip clipPaso;
    private AudioClip clipPuerta;
    private AudioClip clipPista;
    private AudioClip clipTecla;
    private AudioClip[] clipsTecladoMecanico;
    private int indiceTecla = 0;
    private AudioClip clipGolpe;
    private AudioClip clipDiario;
    private AudioClip clipTrueno;
    private AudioClip clipLluvia;
    private AudioClip clipDisparo;
    private AudioClip clipRecarga;
    private AudioClip clipCuracion;
    private AudioClip clipSigilo;
    private AudioClip clipAlerta;

    // Banco exclusivo de pelea estilo Tekken (altos, nítidos y potentes)
    private AudioClip clipWhooshAtaque;
    private AudioClip clipImpactoPuno;
    private AudioClip clipImpactoPatada;
    private AudioClip clipBloqueoGuardia;
    private AudioClip clipRageArt;
    private AudioClip clipAnuncioFight;
    private AudioClip clipKO;
    private AudioClip clipMusicaTekken;

    private float proximoPaso;

    public static ProceduralAudioManager AsegurarInstancia()
    {
        if (Instancia != null)
            return Instancia;

        ProceduralAudioManager existente = FindAnyObjectByType<ProceduralAudioManager>();
        if (existente != null)
        {
            Instancia = existente;
            return Instancia;
        }

        GameObject go = new GameObject("AudioManager_Procedural");
        Instancia = go.AddComponent<ProceduralAudioManager>();
        return Instancia;
    }

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        // Garantizar que el audio global de Unity esté activo y con volumen al 100%
        AudioListener.volume = 1f;
        AudioListener.pause = false;
        if (FindAnyObjectByType<AudioListener>() == null)
        {
            if (Camera.main != null)
                Camera.main.gameObject.AddComponent<AudioListener>();
            else
                gameObject.AddComponent<AudioListener>();
        }

        fuenteEfectos = gameObject.AddComponent<AudioSource>();
        fuenteEfectos.playOnAwake = false;
        fuenteEfectos.spatialBlend = 0f;
        fuenteEfectos.volume = 1f;

        fuenteLluvia = gameObject.AddComponent<AudioSource>();
        fuenteLluvia.playOnAwake = false;
        fuenteLluvia.loop = true;
        fuenteLluvia.spatialBlend = 0f;
        fuenteLluvia.volume = 0.16f;

        fuenteMusicaPelea = gameObject.AddComponent<AudioSource>();
        fuenteMusicaPelea.playOnAwake = false;
        fuenteMusicaPelea.loop = true;
        fuenteMusicaPelea.spatialBlend = 0f;
        fuenteMusicaPelea.volume = 0.42f;

        fuenteMusicaContexto = gameObject.AddComponent<AudioSource>();
        fuenteMusicaContexto.playOnAwake = false;
        fuenteMusicaContexto.loop = true;
        fuenteMusicaContexto.spatialBlend = 0f;
        fuenteMusicaContexto.volume = 0.28f;

        GenerarBancoDeSonidos();
        GenerarBandasSonorasContextuales();
    }

    private void Start()
    {
        if (clipLluvia != null && !fuenteLluvia.isPlaying)
        {
            fuenteLluvia.clip = clipLluvia;
            // Si estamos en el menú/prólogo inicial, mantener la lluvia en silencio hasta salir a la calle
            fuenteLluvia.volume = StartMenuUI.EstaEnMenuInicio ? 0f : 0.10f;
            fuenteLluvia.Play();
        }
    }

    private void GenerarBancoDeSonidos()
    {
        const int freq = 44100;
        System.Random rng = new System.Random(198407);

        // Pre-generar buffer largo de ruido blanco real NO periódico (evita el eco metálico de Mathf.PerlinNoise que se repite cada 256 unidades)
        int tamBufferRuido = freq * 4;
        float[] ruidoBlanco = new float[tamBufferRuido];
        for (int n = 0; n < tamBufferRuido; n++)
            ruidoBlanco[n] = (float)(rng.NextDouble() * 2.0 - 1.0);

        // 1. Paso al caminar (seco y natural, sin resonancia)
        clipPaso = CrearClip(freq, 0.07f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 48f);
            float ruido = ruidoBlanco[i % tamBufferRuido] * 0.45f;
            float toque = Mathf.Sin(2f * Mathf.PI * 210f * t) * 0.45f;
            return (ruido + toque) * env * 0.55f;
        }, "SFX_Paso");

        // 2. Puerta (clic metálico + cierre)
        clipPuerta = CrearClip(freq, 0.25f, (i, t) =>
        {
            float clic = t < 0.035f ? Mathf.Sin(2f * Mathf.PI * 760f * t) * Mathf.Exp(-t * 65f) : 0f;
            float cuerpo = Mathf.Sin(2f * Mathf.PI * 195f * t) * Mathf.Exp(-t * 14f);
            return (clic * 0.55f + cuerpo * 0.65f) * 0.80f;
        }, "SFX_Puerta");

        // 3. Pista encontrada (acorde noir limpio sin cola larga)
        clipPista = CrearClip(freq, 0.45f, (i, t) =>
        {
            float n1 = Mathf.Sin(2f * Mathf.PI * 440f * t) * Mathf.Exp(-t * 5.5f);
            float n2 = t > 0.08f ? Mathf.Sin(2f * Mathf.PI * 554.37f * (t - 0.08f)) * Mathf.Exp(-(t - 0.08f) * 5f) : 0f;
            return (n1 + n2) * 0.42f;
        }, "SFX_Pista");

        // 4. Máquina de escribir / Teclado mecánico realista (3 variaciones de percusión seca sin eco)
        clipsTecladoMecanico = new AudioClip[3];
        float[] tonosCuerpo = { 340f, 385f, 430f };
        float[] tonosSnap = { 1850f, 2100f, 2350f };
        for (int k = 0; k < 3; k++)
        {
            float fc = tonosCuerpo[k];
            float fs = tonosSnap[k];
            int offsetRuido = k * 900;
            clipsTecladoMecanico[k] = CrearClip(freq, 0.026f, (i, t) =>
            {
                // Chasquido inicial de impacto del tipo de imprenta (primeros 3 ms)
                float envSnap = Mathf.Exp(-t * 420f);
                float snap = (Mathf.Sin(2f * Mathf.PI * fs * t) * 0.55f + ruidoBlanco[(i + offsetRuido) % tamBufferRuido] * 0.65f) * envSnap;

                // Golpe seco del cuerpo de la tecla (18 ms, cero cola)
                float envThock = Mathf.Exp(-t * 155f);
                float thock = Mathf.Sin(2f * Mathf.PI * (fc * t - 1800f * t * t)) * envThock * 0.60f;

                return Mathf.Clamp((snap + thock) * 0.85f, -1f, 1f);
            }, "SFX_TeclaImprenta_" + k);
        }
        clipTecla = clipsTecladoMecanico[0];

        // 5. Abrir/Cerrar Diario (roce de papel real sin eco)
        clipDiario = CrearClip(freq, 0.12f, (i, t) =>
        {
            float env = Mathf.Sin(Mathf.Clamp01(t / 0.12f) * Mathf.PI);
            float roce = (ruidoBlanco[i % tamBufferRuido] + ruidoBlanco[(i + 1) % tamBufferRuido]) * 0.5f;
            return roce * env * 0.35f;
        }, "SFX_Diario");

        // 6. Trueno natural grave (ruido marrón filtrado sin repetición periódica ni eco metálico)
        float estadoTrueno = 0f;
        clipTrueno = CrearClip(freq, 1.05f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 3.2f);
            estadoTrueno = estadoTrueno * 0.94f + ruidoBlanco[i % tamBufferRuido] * 0.06f;
            float sub = Mathf.Sin(2f * Mathf.PI * 78f * t) * Mathf.Exp(-t * 6f) * 0.35f;
            return (estadoTrueno * 2.4f + sub) * env * 0.70f;
        }, "SFX_Trueno");

        // 7. Lluvia suave de fondo (4 segundos de ruido rosa/marrón real con crossfade continuo, CERO eco)
        int muestrasLluvia = freq * 4;
        float[] crudoLluvia = new float[muestrasLluvia];
        float lp1 = 0f;
        float lp2 = 0f;
        for (int i = 0; i < muestrasLluvia; i++)
        {
            float w = ruidoBlanco[i % tamBufferRuido];
            // Filtro paso-banda suave que imita gotas de lluvia lejanas sin zumbido ni eco
            lp1 = lp1 * 0.86f + w * 0.14f;
            lp2 = lp2 * 0.975f + w * 0.025f;
            crudoLluvia[i] = (lp1 - lp2) * 0.42f;
        }
        // Crossfade en los extremos para que el loop sea 100% imperceptible
        int ventanaFade = freq / 4;
        for (int i = 0; i < ventanaFade; i++)
        {
            float a = (float)i / ventanaFade;
            crudoLluvia[i] = Mathf.Lerp(crudoLluvia[muestrasLluvia - ventanaFade + i], crudoLluvia[i], a);
        }
        clipLluvia = AudioClip.Create("AMB_Lluvia", muestrasLluvia - ventanaFade, 1, freq, false);
        float[] datosLluviaFinal = new float[muestrasLluvia - ventanaFade];
        System.Array.Copy(crudoLluvia, 0, datosLluviaFinal, 0, datosLluviaFinal.Length);
        clipLluvia.SetData(datosLluviaFinal, 0);

        // =====================================================================
        // BANCO DE SONIDOS ARCADE TEKKEN (POTENTES Y CLAROS)
        // =====================================================================

        // A. Whoosh de puño o patada al aire (140 ms)
        clipWhooshAtaque = CrearClip(freq, 0.14f, (i, t) =>
        {
            float env = Mathf.Sin(Mathf.Clamp01(t / 0.14f) * Mathf.PI);
            float fase = 2f * Mathf.PI * (520f * t - 1200f * t * t);
            float ruido = (Mathf.PerlinNoise(i * 0.24f, 4.2f) * 2f - 1f) * 0.65f;
            return (Mathf.Sin(fase) * 0.55f + ruido) * env * 0.85f;
        }, "TEKKEN_Whoosh");

        // B. Impacto de Puño Rápido / Jab (chasquido agudo + golpe medio, 180 ms)
        clipImpactoPuno = CrearClip(freq, 0.18f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 18f);
            float fase = 2f * Mathf.PI * (420f * t - 950f * t * t);
            float snap = (Mathf.PerlinNoise(i * 0.42f, 8.5f) * 2f - 1f) * Mathf.Exp(-t * 32f);
            float cuerpo = Mathf.Sin(fase) + 0.5f * Mathf.Sin(2f * Mathf.PI * 780f * t) * Mathf.Exp(-t * 40f);
            return (cuerpo * 0.65f + snap * 0.75f) * env * 0.98f;
        }, "TEKKEN_Puno");

        // C. Impacto de Patada Fuerte / Rompe-Guardia (estallido potente, 260 ms)
        clipImpactoPatada = CrearClip(freq, 0.26f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 12f);
            float fase = 2f * Mathf.PI * (340f * t - 620f * t * t);
            float crunch = (Mathf.PerlinNoise(i * 0.30f, 15.2f) * 2f - 1f) * Mathf.Exp(-t * 18f);
            float sub = Mathf.Sin(fase) + 0.6f * Mathf.Sin(2f * Mathf.PI * 520f * t);
            return (sub * 0.65f + crunch * 0.85f) * env;
        }, "TEKKEN_Patada");

        // D. Bloqueo de Guardia (choque metálico defensivo, 190 ms)
        clipBloqueoGuardia = CrearClip(freq, 0.19f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 20f);
            float m1 = Mathf.Sin(2f * Mathf.PI * 680f * t);
            float m2 = Mathf.Sin(2f * Mathf.PI * 1040f * t) * 0.7f;
            float ruido = (Mathf.PerlinNoise(i * 0.38f, 2.1f) * 2f - 1f) * 0.35f;
            return (m1 + m2 + ruido) * env * 0.75f;
        }, "TEKKEN_Guardia");

        // E. Especial Rage Art (carga ascendente + explosión de impacto, 550 ms)
        clipRageArt = CrearClip(freq, 0.55f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 4.5f);
            float barrido = Mathf.Sin(2f * Mathf.PI * (280f * t + 650f * t * t));
            float explosion = (Mathf.PerlinNoise(i * 0.25f, 9.9f) * 2f - 1f) * 0.8f;
            float arm = Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.45f;
            return (barrido * 0.6f + explosion * 0.6f + arm) * env * 0.98f;
        }, "TEKKEN_RageArt");

        // F. Anuncio "FIGHT!" (acorde de sintetizador arcade energético, 650 ms)
        clipAnuncioFight = CrearClip(freq, 0.65f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 3.8f);
            float c1 = Mathf.Sin(2f * Mathf.PI * 220f * t);
            float c2 = Mathf.Sin(2f * Mathf.PI * 329.63f * t);
            float c3 = Mathf.Sin(2f * Mathf.PI * 440f * t);
            float c4 = Mathf.Sin(2f * Mathf.PI * 659.25f * t) * 0.7f;
            return (c1 + c2 + c3 + c4) * 0.32f * env;
        }, "TEKKEN_Fight");

        // G. Anuncio "K.O.!" (un único golpe de gong seco, sin repetición retardada que sonaba a eco, 700 ms)
        clipKO = CrearClip(freq, 0.7f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 6f);
            float gong = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.35f + Mathf.Sin(2f * Mathf.PI * 330f * t) * 0.15f;
            float impacto = (Mathf.PerlinNoise(i * 0.28f, 5.4f) * 2f - 1f) * Mathf.Exp(-t * 16f);
            return gong * env * 0.65f + impacto * 0.7f;
        }, "TEKKEN_KO");

        // H. Base rítmica electrónica estilo arcade Tekken durante el combate (bucle de 1.6 s = 150 BPM)
        clipMusicaTekken = CrearClip(freq, 1.6f, (i, t) =>
        {
            float beatTime = t % 0.4f;
            int step = Mathf.FloorToInt(t / 0.2f);
            float[] notasBajo = { 110f, 110f, 130.81f, 146.83f, 110f, 164.81f, 146.83f, 130.81f };
            float fBajo = notasBajo[step % notasBajo.Length];

            // Bombo / Kick cada 0.4 s
            float kick = Mathf.Sin(2f * Mathf.PI * (150f * beatTime - 220f * beatTime * beatTime)) * Mathf.Exp(-beatTime * 18f);
            // Hi-hat en contratiempo
            float hatTime = (t + 0.2f) % 0.4f;
            float hihat = (Mathf.PerlinNoise(i * 0.65f, 1.1f) * 2f - 1f) * Mathf.Exp(-hatTime * 45f) * 0.35f;
            // Bajo synth
            float bajo = Mathf.Sin(2f * Mathf.PI * fBajo * t) * 0.45f + Mathf.Sin(2f * Mathf.PI * (fBajo * 2f) * t) * 0.25f;

            return (kick * 0.7f + hihat + bajo * 0.6f) * 0.55f;
        }, "TEKKEN_BGM");

        clipGolpe = clipImpactoPuno;

        // =====================================================================
        // BANCO DE SONIDOS DE FASE 3 (PISTOLA 9MM, RECARGA, BOTIQUÍN, SIGILO)
        // =====================================================================
        clipDisparo = CrearClip(freq, 0.22f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 24f);
            float crack = (Mathf.PerlinNoise(i * 0.55f, 3.2f) * 2f - 1f) * Mathf.Exp(-t * 36f);
            float cuerpo = Mathf.Sin(2f * Mathf.PI * (380f * t - 750f * t * t));
            return (crack * 0.85f + cuerpo * 0.65f) * env * 0.95f;
        }, "SFX_Disparo9mm");

        clipRecarga = CrearClip(freq, 0.28f, (i, t) =>
        {
            float c1 = t < 0.08f ? Mathf.Sin(2f * Mathf.PI * 920f * t) * Mathf.Exp(-t * 45f) : 0f;
            float c2 = t > 0.14f ? Mathf.Sin(2f * Mathf.PI * 1240f * (t - 0.14f)) * Mathf.Exp(-(t - 0.14f) * 50f) : 0f;
            return (c1 + c2) * 0.85f;
        }, "SFX_Recarga");

        clipCuracion = CrearClip(freq, 0.42f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 5.5f);
            float n1 = Mathf.Sin(2f * Mathf.PI * 440f * t);
            float n2 = t > 0.12f ? Mathf.Sin(2f * Mathf.PI * 659.25f * (t - 0.12f)) : 0f;
            return (n1 * 0.5f + n2 * 0.6f) * env * 0.75f;
        }, "SFX_Botiquin");

        clipSigilo = CrearClip(freq, 0.24f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 18f);
            float thud = Mathf.Sin(2f * Mathf.PI * (220f * t - 360f * t * t));
            float tela = (Mathf.PerlinNoise(i * 0.28f, 6.1f) * 2f - 1f) * 0.5f;
            return (thud * 0.7f + tela) * env * 0.9f;
        }, "SFX_NeutralizarSigilo");

        clipAlerta = CrearClip(freq, 0.30f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 9f);
            float f = t < 0.12f ? 580f : 780f;
            return Mathf.Sin(2f * Mathf.PI * f * t) * env * 0.75f;
        }, "SFX_AlertaEnemigo");

        // Teclado numérico electrónico (beep táctil, acceso concedido y acceso denegado)
        clipBeepKeypad = CrearClip(freq, 0.055f, (i, t) =>
        {
            float env = Mathf.Exp(-t * 48f);
            return (Mathf.Sin(2f * Mathf.PI * 1180f * t) * 0.7f + Mathf.Sin(2f * Mathf.PI * 2360f * t) * 0.25f) * env * 0.65f;
        }, "SFX_KeypadBeep");

        clipCodigoCorrecto = CrearClip(freq, 0.38f, (i, t) =>
        {
            float f = t < 0.14f ? 880f : 1318.5f; // La5 -> Mi6 (desbloqueo electrónico limpio)
            float env = Mathf.Exp(-(t % 0.14f) * 12f);
            return (Mathf.Sin(2f * Mathf.PI * f * t) * 0.65f + Mathf.Sin(2f * Mathf.PI * (f * 0.5f) * t) * 0.35f) * env * 0.75f;
        }, "SFX_KeypadOK");

        clipCodigoError = CrearClip(freq, 0.34f, (i, t) =>
        {
            float pulso = (t < 0.14f || (t > 0.18f && t < 0.32f)) ? 1f : 0f;
            float onda = Mathf.Sin(2f * Mathf.PI * 165f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 233f * t);
            return onda * pulso * 0.55f;
        }, "SFX_KeypadError");

        // Alarma electrónica aguda de Cámara de Seguridad con Cono Láser
        clipAlarmaCamara = CrearClip(freq, 0.48f, (i, t) =>
        {
            float ciclo = t % 0.16f;
            float f = ciclo < 0.08f ? 1480f : 980f;
            float env = Mathf.Exp(-ciclo * 10f);
            return (Mathf.Sin(2f * Mathf.PI * f * t) * 0.7f + Mathf.Sin(4f * Mathf.PI * f * t) * 0.25f) * env * 0.75f;
        }, "SFX_AlarmaCamara");

        // Palanca pesada de Caja Eléctrica + caída de tensión del transformador
        clipCorteElectrico = CrearClip(freq, 0.65f, (i, t) =>
        {
            float clunk = t < 0.06f ? (ruidoBlanco[i % tamBufferRuido] * 0.7f + Mathf.Sin(2f * Mathf.PI * 180f * t)) * Mathf.Exp(-t * 42f) : 0f;
            float fCaida = Mathf.Lerp(260f, 42f, Mathf.Clamp01(t / 0.65f));
            float hum = t >= 0.04f ? Mathf.Sin(2f * Mathf.PI * fCaida * t) * Mathf.Exp(-(t - 0.04f) * 3.8f) * 0.65f : 0f;
            return (clunk + hum) * 0.85f;
        }, "SFX_CorteElectrico");

        // Sonido táctico al equipar una Mejora Permanente (Chaleco Kevlar / Cargador Extendido)
        clipMejoraPermanente = CrearClip(freq, 0.58f, (i, t) =>
        {
            float f = t < 0.16f ? 440f : (t < 0.32f ? 554.37f : 659.25f);
            float tl = t < 0.16f ? t : (t < 0.32f ? t - 0.16f : t - 0.32f);
            float env = Mathf.Exp(-tl * 8f);
            return (Mathf.Sin(2f * Mathf.PI * f * t) * 0.65f + Mathf.Sin(2f * Mathf.PI * (f * 0.5f) * t) * 0.35f) * env * 0.80f;
        }, "SFX_MejoraPermanente");
    }

    private AudioClip CrearClip(int sampleRate, float duracionSegundos, System.Func<int, float, float> generador, string nombre)
    {
        int totalMuestras = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duracionSegundos));
        float[] datos = new float[totalMuestras];
        for (int i = 0; i < totalMuestras; i++)
        {
            float t = (float)i / sampleRate;
            datos[i] = Mathf.Clamp(generador(i, t), -1f, 1f);
        }

        AudioClip clip = AudioClip.Create(nombre, totalMuestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }

    public void ReproducirPaso()
    {
        if (Time.unscaledTime < proximoPaso || fuenteEfectos == null || clipPaso == null)
            return;
        proximoPaso = Time.unscaledTime + 0.26f;
        fuenteEfectos.PlayOneShot(clipPaso, 0.75f);
    }

    public void ReproducirPuerta()
    {
        if (fuenteEfectos != null && clipPuerta != null)
            fuenteEfectos.PlayOneShot(clipPuerta, 0.95f);
    }

    public void ReproducirPista()
    {
        if (fuenteEfectos != null && clipPista != null)
            fuenteEfectos.PlayOneShot(clipPista, 0.95f);
    }

    public void ReproducirTecla()
    {
        if (fuenteEfectos == null)
            return;

        if (clipsTecladoMecanico != null && clipsTecladoMecanico.Length > 0)
        {
            AudioClip c = clipsTecladoMecanico[indiceTecla % clipsTecladoMecanico.Length];
            indiceTecla++;
            if (c != null)
                fuenteEfectos.PlayOneShot(c, 0.72f);
            return;
        }

        if (clipTecla != null)
            fuenteEfectos.PlayOneShot(clipTecla, 0.70f);
    }

    public void ReproducirGolpe()
    {
        if (fuenteEfectos != null && clipImpactoPuno != null)
            fuenteEfectos.PlayOneShot(clipImpactoPuno, 1f);
    }

    public void ReproducirDiario()
    {
        if (fuenteEfectos != null && clipDiario != null)
            fuenteEfectos.PlayOneShot(clipDiario, 0.85f);
    }

    public void ReproducirTrueno()
    {
        if (fuenteEfectos != null && clipTrueno != null)
            fuenteEfectos.PlayOneShot(clipTrueno, 0.9f);
    }

    // --- Métodos exclusivos para la Arena estilo Tekken ---
    public void ReproducirWhooshAtaque()
    {
        if (fuenteEfectos != null && clipWhooshAtaque != null)
            fuenteEfectos.PlayOneShot(clipWhooshAtaque, 0.9f);
    }

    public void ReproducirImpactoPuno()
    {
        if (fuenteEfectos != null && clipImpactoPuno != null)
            fuenteEfectos.PlayOneShot(clipImpactoPuno, 1f);
    }

    public void ReproducirImpactoPatada()
    {
        if (fuenteEfectos != null && clipImpactoPatada != null)
            fuenteEfectos.PlayOneShot(clipImpactoPatada, 1f);
    }

    public void ReproducirBloqueoGuardia()
    {
        if (fuenteEfectos != null && clipBloqueoGuardia != null)
            fuenteEfectos.PlayOneShot(clipBloqueoGuardia, 0.95f);
    }

    public void ReproducirRageArt()
    {
        if (fuenteEfectos != null && clipRageArt != null)
            fuenteEfectos.PlayOneShot(clipRageArt, 1f);
    }

    public void ReproducirAnuncioFight()
    {
        if (fuenteEfectos != null && clipAnuncioFight != null)
            fuenteEfectos.PlayOneShot(clipAnuncioFight, 1f);
    }

    public void ReproducirKO()
    {
        if (fuenteEfectos != null && clipKO != null)
            fuenteEfectos.PlayOneShot(clipKO, 1f);
    }

    public void ActivarMusicaPelea(bool activa)
    {
        if (fuenteMusicaPelea == null || clipMusicaTekken == null)
            return;

        if (activa)
        {
            fuenteMusicaPelea.clip = clipMusicaTekken;
            if (!fuenteMusicaPelea.isPlaying)
                fuenteMusicaPelea.Play();
        }
        else
        {
            if (fuenteMusicaPelea.isPlaying)
                fuenteMusicaPelea.Stop();
        }
    }

    public void AjustarAmbienteExterior(bool enExterior)
    {
        if (fuenteLluvia != null)
        {
            if (StartMenuUI.EstaEnMenuInicio)
                fuenteLluvia.volume = 0f;
            else
                fuenteLluvia.volume = enExterior ? 0.11f : 0.03f;
        }
    }

    public void SilenciarAmbienteTemporal(bool silenciar)
    {
        if (fuenteLluvia != null)
            fuenteLluvia.volume = silenciar ? 0f : 0.11f;
    }

    public void ReproducirDisparo()
    {
        if (fuenteEfectos != null && clipDisparo != null)
            fuenteEfectos.PlayOneShot(clipDisparo, 0.95f);
    }

    public void ReproducirRecarga()
    {
        if (fuenteEfectos != null && clipRecarga != null)
            fuenteEfectos.PlayOneShot(clipRecarga, 0.9f);
    }

    public void ReproducirCuracion()
    {
        if (fuenteEfectos != null && clipCuracion != null)
            fuenteEfectos.PlayOneShot(clipCuracion, 0.9f);
    }

    public void ReproducirNeutralizacionSigilo()
    {
        if (fuenteEfectos != null && clipSigilo != null)
            fuenteEfectos.PlayOneShot(clipSigilo, 0.95f);
    }

    public void ReproducirAlerta()
    {
        if (fuenteEfectos != null && clipAlerta != null)
            fuenteEfectos.PlayOneShot(clipAlerta, 0.85f);
    }

    // =========================================================================
    // DIRECTOR DE MÚSICA DINÁMICA POR ESCENA, PELEA, INFORMANTE Y VIDEO
    // =========================================================================
    public void EstablecerZonaMusical(LocationID nuevaZona)
    {
        zonaActualMusica = nuevaZona;
    }

    public void PausarMusicaPorVideo(bool enVideo)
    {
        videoEnReproduccion = enVideo;
        if (enVideo && fuenteMusicaContexto != null && fuenteMusicaContexto.isPlaying)
            fuenteMusicaContexto.Pause();
    }

    private void Update()
    {
        if (fuenteMusicaContexto == null)
            return;

        // 1. CORTE INMEDIATO: Durante el video Artur1.mp4, durante peleas 1vs1 (que usan su propia música de combate)
        //    o cuando Artur habla con un Informante (El Cuervo / Valeria) para crear tensión dramática en la charla.
        if (videoEnReproduccion || TekkenFightManager.EstaEnPelea || DialogueUI.EstaEnDialogo)
        {
            if (fuenteMusicaContexto.isPlaying)
                fuenteMusicaContexto.Stop();
            return;
        }

        // 2. Selección automática del tema musical según el momento exacto del juego
        AudioClip objetivo;
        float volumenObjetivo;

        if (StartMenuUI.EstaEnMenuInicio)
        {
            objetivo = clipMusicaMenu;
            volumenObjetivo = 0.25f;
        }
        else if (MilaMemoryCutsceneUI.EstaEnRecuerdo)
        {
            objetivo = clipMusicaRecuerdoMila;
            volumenObjetivo = 0.30f;
        }
        else
        {
            switch (zonaActualMusica)
            {
                case LocationID.Almacen:
                case LocationID.BovedaMuelle:
                    objetivo = clipMusicaAlmacenSigilo;
                    volumenObjetivo = 0.26f;
                    break;
                case LocationID.ClubNocturno:
                    objetivo = clipMusicaClubVortex;
                    volumenObjetivo = 0.34f;
                    break;
                case LocationID.EstacionMetro:
                    objetivo = clipMusicaMetroSubterraneo;
                    volumenObjetivo = 0.30f;
                    break;
                case LocationID.ClinicaForense:
                    objetivo = clipMusicaClinicaForense;
                    volumenObjetivo = 0.28f;
                    break;
                case LocationID.CasinoSangreReal:
                    objetivo = clipMusicaCasinoSangreReal;
                    volumenObjetivo = 0.30f;
                    break;
                case LocationID.ComisariaDistritoRojo:
                    objetivo = clipMusicaComisaria;
                    volumenObjetivo = 0.28f;
                    break;
                case LocationID.MataderoFrigorifico:
                    objetivo = clipMusicaMatadero;
                    volumenObjetivo = 0.30f;
                    break;
                default:
                    objetivo = clipMusicaCalleNoir;
                    volumenObjetivo = 0.24f;
                    break;
            }
        }

        if (objetivo == null)
            return;

        if (fuenteMusicaContexto.clip != objetivo)
        {
            fuenteMusicaContexto.Stop();
            fuenteMusicaContexto.clip = objetivo;
            fuenteMusicaContexto.volume = volumenObjetivo;
            fuenteMusicaContexto.Play();
        }
        else if (!fuenteMusicaContexto.isPlaying)
        {
            fuenteMusicaContexto.volume = volumenObjetivo;
            fuenteMusicaContexto.Play();
        }
        else
        {
            fuenteMusicaContexto.volume = Mathf.MoveTowards(fuenteMusicaContexto.volume, volumenObjetivo, Time.unscaledDeltaTime * 0.6f);
        }
    }

    private void GenerarBandasSonorasContextuales()
    {
        // Si el usuario coloca archivos propios en Assets/Resources/Music/ (Menu, Calle, Almacen, Club, Recuerdo), se cargan automáticamente
        clipMusicaMenu = Resources.Load<AudioClip>("Music/Menu");
        clipMusicaCalleNoir = Resources.Load<AudioClip>("Music/Calle");
        clipMusicaAlmacenSigilo = Resources.Load<AudioClip>("Music/Almacen");
        clipMusicaClubVortex = Resources.Load<AudioClip>("Music/Club");
        clipMusicaRecuerdoMila = Resources.Load<AudioClip>("Music/Recuerdo");

        // Usamos 22050 Hz para los bucles musicales largos para que se sinteticen en milisegundos con tono cálido y suave
        const int sr = 22050;

        // 1. TEMA MENÚ / PRÓLOGO: Piano eléctrico oscuro y violonchelo melancólico (Dm -> Bb -> Gm -> A7, 6.4s)
        if (clipMusicaMenu == null)
        {
            float[,] acordesMenu = {
                { 146.83f, 220.00f, 261.63f, 349.23f }, // Dm7
                { 116.54f, 174.61f, 220.00f, 293.66f }, // BbMaj7
                { 98.00f,  196.00f, 233.08f, 293.66f }, // Gm7
                { 110.00f, 220.00f, 277.18f, 329.63f }  // A7
            };
            clipMusicaMenu = CrearClip(sr, 6.4f, (i, t) =>
            {
                int compas = Mathf.FloorToInt(t / 1.6f) % 4;
                float tc = t % 1.6f;
                float envPad = Mathf.Sin(Mathf.Clamp01(tc / 1.6f) * Mathf.PI);
                float envPiano = Mathf.Exp(-tc * 2.1f);

                float bajo = Mathf.Sin(2f * Mathf.PI * acordesMenu[compas, 0] * t) * 0.45f;
                float n1 = Mathf.Sin(2f * Mathf.PI * acordesMenu[compas, 1] * t);
                float n2 = Mathf.Sin(2f * Mathf.PI * acordesMenu[compas, 2] * t);
                float n3 = Mathf.Sin(2f * Mathf.PI * acordesMenu[compas, 3] * t);

                return (bajo * envPad + (n1 + n2 + n3) * 0.22f * envPiano) * 0.55f;
            }, "BGM_MenuNoir");
        }

        // 2. TEMA CALLE Y OFICINA: Jazz-Noir de investigación nocturna con contrabajo caminante y acordes Rhodes (6.4s)
        if (clipMusicaCalleNoir == null)
        {
            float[] lineaBajo = { 110f, 130.81f, 146.83f, 164.81f, 87.31f, 110f, 130.81f, 123.47f };
            float[,] acordesNoir = {
                { 220.00f, 261.63f, 329.63f }, // Am
                { 174.61f, 220.00f, 261.63f }, // F
                { 146.83f, 220.00f, 261.63f }, // Dm
                { 164.81f, 207.65f, 246.94f }  // E
            };
            clipMusicaCalleNoir = CrearClip(sr, 6.4f, (i, t) =>
            {
                int pasoBajo = Mathf.FloorToInt(t / 0.8f) % 8;
                float tb = t % 0.8f;
                float envBajo = Mathf.Exp(-tb * 3.4f);
                float fB = lineaBajo[pasoBajo];
                float contrabajo = (Mathf.Sin(2f * Mathf.PI * fB * t) + 0.35f * Mathf.Sin(4f * Mathf.PI * fB * t)) * envBajo * 0.48f;

                int compas = Mathf.FloorToInt(t / 1.6f) % 4;
                float tc = t % 1.6f;
                float envRhodes = Mathf.Exp(-tc * 1.8f) * (0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * 4.5f * t));
                float rhodes = (
                    Mathf.Sin(2f * Mathf.PI * acordesNoir[compas, 0] * t) +
                    Mathf.Sin(2f * Mathf.PI * acordesNoir[compas, 1] * t) +
                    Mathf.Sin(2f * Mathf.PI * acordesNoir[compas, 2] * t)
                ) * 0.18f * envRhodes;

                return (contrabajo + rhodes) * 0.58f;
            }, "BGM_CalleInvestigacion");
        }

        // 3. TEMA ALMACÉN Y BÓVEDA: Pulso tenso de sigilo e infiltración (latido grave + tensión menor, 3.2s)
        if (clipMusicaAlmacenSigilo == null)
        {
            clipMusicaAlmacenSigilo = CrearClip(sr, 3.2f, (i, t) =>
            {
                float pulsoT = t % 0.8f;
                float latido1 = pulsoT < 0.18f ? Mathf.Sin(2f * Mathf.PI * (72f * pulsoT - 90f * pulsoT * pulsoT)) * Mathf.Exp(-pulsoT * 18f) : 0f;
                float tp2 = pulsoT - 0.24f;
                float latido2 = (tp2 > 0f && tp2 < 0.18f) ? Mathf.Sin(2f * Mathf.PI * (65f * tp2 - 80f * tp2 * tp2)) * Mathf.Exp(-tp2 * 20f) * 0.7f : 0f;

                float fTension = (t < 1.6f) ? 146.83f : 155.56f; // D -> Eb (semitono de suspenso)
                float drone = (Mathf.Sin(2f * Mathf.PI * fTension * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * (fTension * 1.5f) * t)) * 0.16f;
                float mod = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * 0.625f * t);

                return (latido1 * 0.65f + latido2 * 0.55f + drone * mod) * 0.65f;
            }, "BGM_AlmacenSigilo");
        }

        // 4. TEMA CLUB NOCTURNO VORTEX: Electrónica oscura underground / Dark Synthwave a 120 BPM (3.2s)
        if (clipMusicaClubVortex == null)
        {
            float[] bajoClub = { 65.41f, 65.41f, 77.78f, 65.41f, 87.31f, 77.78f, 65.41f, 98.00f };
            clipMusicaClubVortex = CrearClip(sr, 3.2f, (i, t) =>
            {
                float beat = t % 0.5f;
                float kick = Mathf.Sin(2f * Mathf.PI * (125f * beat - 190f * beat * beat)) * Mathf.Exp(-beat * 15f) * 0.75f;

                int step = Mathf.FloorToInt(t / 0.25f) % 8;
                float ts = t % 0.25f;
                float fSynth = bajoClub[step];
                // Bajo synth rico con armónicos filtrados estilo club nocturno
                float synth = (Mathf.Sin(2f * Mathf.PI * fSynth * t) + 0.55f * Mathf.Sin(4f * Mathf.PI * fSynth * t) + 0.25f * Mathf.Sin(6f * Mathf.PI * fSynth * t)) * Mathf.Exp(-ts * 6.5f) * 0.45f;

                return (kick + synth) * 0.62f;
            }, "BGM_ClubVortex");
        }

        // 5. TEMA RECUERDOS DE MILA: Cajita de música / celesta emotiva para los flashbacks de padre e hija (4.8s)
        if (clipMusicaRecuerdoMila == null)
        {
            float[] notasMila = { 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 698.46f, 659.25f, 493.88f };
            clipMusicaRecuerdoMila = CrearClip(sr, 4.8f, (i, t) =>
            {
                int idx = Mathf.FloorToInt(t / 0.6f) % 8;
                float tn = t % 0.6f;
                float f = notasMila[idx];
                float env = Mathf.Exp(-tn * 4.2f);
                float celesta = (Mathf.Sin(2f * Mathf.PI * f * tn) + 0.25f * Mathf.Sin(4f * Mathf.PI * f * tn)) * env * 0.42f;
                float colchon = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.12f;
                return (celesta + colchon) * 0.60f;
            }, "BGM_RecuerdoMila");
        }

        // 6. TEMA ESTACIÓN DE METRO ABANDONADA (ACTO II): Drone subterráneo oscuro + pulso metálico de vía y arpegio menor (6.4s)
        clipMusicaMetroSubterraneo = Resources.Load<AudioClip>("Music/Metro");
        if (clipMusicaMetroSubterraneo == null)
        {
            float[] arpMetro = { 130.81f, 155.56f, 196.00f, 207.65f, 196.00f, 155.56f, 146.83f, 123.47f }; // Cm -> Ab -> G
            clipMusicaMetroSubterraneo = CrearClip(sr, 6.4f, (i, t) =>
            {
                // Sub-bajo profundo de túnel subterráneo (Do1 = 65.41 Hz)
                float fSub = (t < 3.2f) ? 65.41f : 51.91f;
                float droneSub = (Mathf.Sin(2f * Mathf.PI * fSub * t) * 0.55f + Mathf.Sin(2f * Mathf.PI * (fSub * 1.5f) * t) * 0.20f) * 0.38f;

                // Golpe sordo metálico lejano como rieles cada 1.6s
                float tr = t % 1.6f;
                float riel = tr < 0.25f ? Mathf.Sin(2f * Mathf.PI * (110f * tr - 140f * tr * tr)) * Mathf.Exp(-tr * 14f) * 0.45f : 0f;

                // Arpegio synth tenso de suspenso
                int paso = Mathf.FloorToInt(t / 0.8f) % 8;
                float ta = t % 0.8f;
                float fArp = arpMetro[paso];
                float arp = (Mathf.Sin(2f * Mathf.PI * fArp * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * fArp * t)) * Mathf.Exp(-ta * 3.2f) * 0.24f;

                return (droneSub + riel + arp) * 0.65f;
            }, "BGM_MetroSubterraneo");
        }

        // 7. TEMA CLÍNICA FORENSE CLANDESTINA (ACTO II): Suspenso quirúrgico frío con pulso de monitor ECG y acordes de cristal tensos (6.4s)
        clipMusicaClinicaForense = Resources.Load<AudioClip>("Music/Clinica");
        if (clipMusicaClinicaForense == null)
        {
            float[,] acordesClinica = {
                { 130.81f, 196.00f, 246.94f }, // Cm(maj7) frío
                { 123.47f, 185.00f, 233.08f }, // Bm/F# inquietante
                { 110.00f, 174.61f, 220.00f }, // F/A
                { 103.83f, 164.81f, 207.65f }  // Abm7(#5)
            };
            clipMusicaClinicaForense = CrearClip(sr, 6.4f, (i, t) =>
            {
                int compas = Mathf.FloorToInt(t / 1.6f) % 4;
                float tc = t % 1.6f;

                // Pitido lejano y frío de monitor cardíaco de quirófano (ECG a 1046.5 Hz cada 1.6s)
                float ecg = (tc > 0.08f && tc < 0.22f)
                    ? Mathf.Sin(2f * Mathf.PI * 1046.5f * (tc - 0.08f)) * Mathf.Exp(-(tc - 0.08f) * 20f) * 0.20f
                    : 0f;

                // Latido sub-grave quirúrgico
                float latido = tc < 0.20f ? Mathf.Sin(2f * Mathf.PI * (62f * tc - 70f * tc * tc)) * Mathf.Exp(-tc * 15f) * 0.45f : 0f;

                // Colchón vítreo disonante de suspenso forense
                float envPad = Mathf.Sin(Mathf.Clamp01(tc / 1.6f) * Mathf.PI);
                float pad = (
                    Mathf.Sin(2f * Mathf.PI * acordesClinica[compas, 0] * t) * 0.42f +
                    Mathf.Sin(2f * Mathf.PI * acordesClinica[compas, 1] * t) * 0.28f +
                    Mathf.Sin(2f * Mathf.PI * acordesClinica[compas, 2] * t) * 0.22f
                ) * envPad * 0.36f;

                return (ecg + latido + pad) * 0.66f;
            }, "BGM_ClinicaForense");
        }

        // 8. TEMA CASINO & HOTEL "SANGRE REAL" (ACTO II): Lounge Jazz-Noir elegante, peligroso y aterciopelado (Cm9 -> Fm9 -> AbMaj7 -> G7b9, 6.4s)
        clipMusicaCasinoSangreReal = Resources.Load<AudioClip>("Music/Casino");
        if (clipMusicaCasinoSangreReal == null)
        {
            float[] bajoCasino = {
                65.41f, 98.00f, 130.81f, 116.54f,   // Cm9 walking groove
                87.31f, 103.83f, 130.81f, 155.56f,  // Fm9
                103.83f, 130.81f, 155.56f, 146.83f, // AbMaj7
                98.00f, 123.47f, 146.83f, 103.83f   // G7(b9) tensión carmesí
            };
            float[,] acordesVibraphone = {
                { 261.63f, 311.13f, 392.00f, 466.16f }, // Cm7/9
                { 261.63f, 349.23f, 415.30f, 523.25f }, // Fm9
                { 207.65f, 311.13f, 392.00f, 466.16f }, // AbMaj9
                { 246.94f, 349.23f, 415.30f, 493.88f }  // G7(b9)
            };
            clipMusicaCasinoSangreReal = CrearClip(sr, 6.4f, (i, t) =>
            {
                // Contrabajo elegante a 150 pasos suaves (0.4s por nota)
                int pasoBajo = Mathf.FloorToInt(t / 0.4f) % 16;
                float tb = t % 0.4f;
                float fB = bajoCasino[pasoBajo];
                float envB = Mathf.Exp(-tb * 4.8f);
                float bajo = (Mathf.Sin(2f * Mathf.PI * fB * t) * 0.65f + Mathf.Sin(4f * Mathf.PI * fB * t) * 0.28f) * envB * 0.48f;

                // Vibráfono dorado con trémolo de salón VIP
                int compas = Mathf.FloorToInt(t / 1.6f) % 4;
                float tc = t % 1.6f;
                float tremolo = 0.78f + 0.22f * Mathf.Sin(2f * Mathf.PI * 5.5f * t);
                float envVib = Mathf.Exp(-tc * 1.9f) * tremolo;
                float vib = (
                    Mathf.Sin(2f * Mathf.PI * acordesVibraphone[compas, 0] * t) +
                    Mathf.Sin(2f * Mathf.PI * acordesVibraphone[compas, 1] * t) +
                    Mathf.Sin(2f * Mathf.PI * acordesVibraphone[compas, 2] * t) +
                    Mathf.Sin(2f * Mathf.PI * acordesVibraphone[compas, 3] * t) * 0.65f
                ) * 0.14f * envVib;

                // Escobilla de jazz suave en contratiempo
                float ts = (t + 0.2f) % 0.4f;
                float escobilla = ((i * 1103515245 + 12345) & 0x7FFF) / 16384f - 1f;
                float swing = escobilla * Mathf.Exp(-ts * 32f) * 0.055f;

                return (bajo + vib + swing) * 0.64f;
            }, "BGM_CasinoSangreReal");
        }

        // 9. TEMA COMISARÍA (ACTO II): infiltración tensa — reloj de pared, bajo sordo y cuerdas disonantes (6.4s)
        clipMusicaComisaria = Resources.Load<AudioClip>("Music/Comisaria");
        if (clipMusicaComisaria == null)
        {
            float[] bajoCom = { 82.41f, 82.41f, 98.00f, 82.41f, 87.31f, 82.41f, 77.78f, 73.42f };
            clipMusicaComisaria = CrearClip(sr, 6.4f, (i, t) =>
            {
                int paso = Mathf.FloorToInt(t / 0.8f) % 8;
                float tb = t % 0.8f;
                float bajo = Mathf.Sin(2f * Mathf.PI * bajoCom[paso] * t) * Mathf.Exp(-tb * 3.2f) * 0.50f;
                float tic = t % 0.8f;
                float reloj = tic < 0.03f ? Mathf.Sin(2f * Mathf.PI * 1900f * tic) * Mathf.Exp(-tic * 160f) * 0.30f : 0f;
                float tac = (t + 0.4f) % 0.8f;
                reloj += tac < 0.03f ? Mathf.Sin(2f * Mathf.PI * 1500f * tac) * Mathf.Exp(-tac * 160f) * 0.22f : 0f;
                float envC = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * t / 6.4f);
                float cuerdas = (Mathf.Sin(2f * Mathf.PI * 293.66f * t) + Mathf.Sin(2f * Mathf.PI * 311.13f * t)) * 0.10f * envC;
                return (bajo + reloj + cuerdas) * 0.68f;
            }, "BGM_Comisaria");
        }

        // 10. TEMA MATADERO FRIGORÍFICO (ACTO II): drone helado, golpes metálicos de cadena y latido de peligro (6.4s)
        clipMusicaMatadero = Resources.Load<AudioClip>("Music/Matadero");
        if (clipMusicaMatadero == null)
        {
            clipMusicaMatadero = CrearClip(sr, 6.4f, (i, t) =>
            {
                float fDrone = t < 3.2f ? 55.0f : 51.91f;
                float drone = (Mathf.Sin(2f * Mathf.PI * fDrone * t) * 0.55f + Mathf.Sin(2f * Mathf.PI * fDrone * 2.01f * t) * 0.25f) * 0.34f;
                float tc = t % 1.6f;
                float clang = tc < 0.35f ? (Mathf.Sin(2f * Mathf.PI * 410f * tc) + 0.6f * Mathf.Sin(2f * Mathf.PI * 733f * tc)) * Mathf.Exp(-tc * 11f) * 0.22f : 0f;
                float tl = t % 1.0f;
                float latido = tl < 0.16f ? Mathf.Sin(2f * Mathf.PI * (58f * tl - 60f * tl * tl)) * Mathf.Exp(-tl * 16f) * 0.50f : 0f;
                float helado = Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.025f * (0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 0.3125f * t));
                return (drone + clang + latido + helado) * 0.70f;
            }, "BGM_MatadFrigorifico");
        }

        // Sirena de alarma policial (barrido ascendente/descendente 1.6s)
        clipSirenaAlarma = CrearClip(44100, 1.6f, (i, t) =>
        {
            float fase = (t % 1.6f) / 1.6f;
            float tri = fase < 0.5f ? fase * 2f : (1f - fase) * 2f;
            float f = Mathf.Lerp(620f, 1050f, tri);
            float ang = 2f * Mathf.PI * (620f * t + (1050f - 620f) * 0.5f * (t % 1.6f) * (fase < 0.5f ? 1f : 0.5f));
            return (Mathf.Sin(2f * Mathf.PI * f * t) * 0.55f + Mathf.Sin(2f * Mathf.PI * f * 2f * t) * 0.18f) * 0.55f;
        }, "SFX_SirenaAlarma");
    }

    public void ReproducirSirenaAlarma()
    {
        if (fuenteEfectos != null && clipSirenaAlarma != null)
            fuenteEfectos.PlayOneShot(clipSirenaAlarma, 0.55f);
    }

    public void ReproducirBeepKeypad(int digito = 5)
    {
        if (fuenteEfectos == null || clipBeepKeypad == null)
            return;

        fuenteEfectos.pitch = 0.92f + (digito % 10) * 0.02f;
        fuenteEfectos.PlayOneShot(clipBeepKeypad, 0.85f);
        fuenteEfectos.pitch = 1f;
    }

    public void ReproducirCodigoCorrecto()
    {
        if (fuenteEfectos != null && clipCodigoCorrecto != null)
            fuenteEfectos.PlayOneShot(clipCodigoCorrecto, 0.95f);
    }

    public void ReproducirCodigoIncorrecto()
    {
        if (fuenteEfectos != null && clipCodigoError != null)
            fuenteEfectos.PlayOneShot(clipCodigoError, 0.90f);
    }

    public void ReproducirAlarmaCamara()
    {
        if (fuenteEfectos != null && clipAlarmaCamara != null)
            fuenteEfectos.PlayOneShot(clipAlarmaCamara, 0.92f);
    }

    public void ReproducirCorteElectrico()
    {
        if (fuenteEfectos != null && clipCorteElectrico != null)
            fuenteEfectos.PlayOneShot(clipCorteElectrico, 0.95f);
    }

    public void ReproducirMejoraPermanente()
    {
        if (fuenteEfectos != null && clipMejoraPermanente != null)
            fuenteEfectos.PlayOneShot(clipMejoraPermanente, 0.95f);
    }
}
