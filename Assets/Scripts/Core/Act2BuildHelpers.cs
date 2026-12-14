using TMPro;
using UnityEngine;

// Utilidades compartidas para construir por código los escenarios del Acto II (Comisaría y Matadero).
public static class Act2BuildHelpers
{
    public static GameObject Pieza(Transform parent, string nombre, DistrictPropVisual.Tipo tipo, Vector2 pos, Vector2 tam, int orden, bool solido = false)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        if (solido)
        {
            BoxCollider2D c = o.AddComponent<BoxCollider2D>();
            c.size = tam;
        }
        o.AddComponent<DistrictPropVisual>().Configurar(tipo, tam, orden);
        return o;
    }

    public static void Muro(Transform parent, string nombre, DistrictPropVisual.Tipo tipoMuro, Vector2 pos, Vector2 tam)
    {
        Pieza(parent, nombre, tipoMuro, pos, tam, 1, true);
    }

    public static void Halo(Transform parent, string nombre, Vector2 pos, Vector2 tam, Color color)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        o.AddComponent<SubwayPropVisual>().Configurar(SubwayPropVisual.TipoPieza.HaloLuzRadial, tam, -3, color);
    }

    public static SubwayFlickerLight LuzParpadeante(Transform parent, string nombre, Vector2 pos, Color color, float semilla)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        o.AddComponent<SubwayPropVisual>().Configurar(SubwayPropVisual.TipoPieza.HaloLuzRadial, new Vector2(8f, 6.5f), -3, color);
        SubwayFlickerLight f = o.AddComponent<SubwayFlickerLight>();
        f.Configurar(color, semilla);
        return f;
    }

    public static void Decor(Transform parent, string nombre, Vector2 pos, Vector2 tam, Color color, int orden)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        o.AddComponent<SolidSprite>().Configurar(color, tam, false, orden);
    }

    public static TextMeshPro Etiqueta(Transform parent, string nombre, Vector2 pos, string texto, Color color, float size = 2.5f, int orden = 5)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        TextMeshPro t = o.AddComponent<TextMeshPro>();
        t.text = texto; t.fontSize = size; t.color = color;
        t.alignment = TextAlignmentOptions.Center; t.fontStyle = FontStyles.Bold; t.sortingOrder = orden;
        RectTransform r = o.GetComponent<RectTransform>();
        if (r != null) r.sizeDelta = new Vector2(15f, 2f);
        return t;
    }

    public static void Pista(Transform parent, string nombre, Vector2 pos, string titulo, string desc, string lugar, string fecha, Color color)
    {
        Halo(parent, nombre + "_Halo", pos, new Vector2(2.8f, 2.8f), new Color(color.r, color.g, color.b, 0.30f));
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        BoxCollider2D c = o.AddComponent<BoxCollider2D>();
        c.size = new Vector2(2f / 1.2f, 1.8f / 0.85f);
        c.isTrigger = true;
        o.AddComponent<SolidSprite>().Configurar(color, new Vector2(1.2f, 0.85f), false, 5);
        o.AddComponent<EvidenceInteractable>().ConfigurarCompleto(titulo, desc, lugar, fecha);
    }

    public static ResourcePickup Recurso(Transform parent, string nombre, Vector2 pos, ResourcePickup.TipoRecurso tipo, int cant, string etiqueta)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        BoxCollider2D c = o.AddComponent<BoxCollider2D>();
        c.size = new Vector2(1.5f, 1.5f);
        c.isTrigger = true;
        Color col = tipo == ResourcePickup.TipoRecurso.Botiquin ? new Color(0.22f, 0.88f, 0.42f) : new Color(0.95f, 0.72f, 0.20f);
        o.AddComponent<SolidSprite>().Configurar(col, new Vector2(0.85f, 0.75f), false, 6);
        ResourcePickup p = o.AddComponent<ResourcePickup>();
        p.Configurar(tipo, cant, etiqueta);
        return p;
    }

    public static EnemySimple Enemigo(Transform parent, string nombre, Vector2 pos, int vida, float vel, int dano)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        CircleCollider2D c = o.AddComponent<CircleCollider2D>();
        c.radius = 0.48f;
        o.AddComponent<SolidSprite>().Configurar(new Color(0.70f, 0.16f, 0.18f), new Vector2(1.25f, 1.25f), true, 10);
        EnemySimple e = o.AddComponent<EnemySimple>();
        e.Configurar(vida, vel, dano, nombre);
        return e;
    }

    public static SecurityCameraLaser CamaraLaser(Transform parent, string nombre, Vector2 pos, float angulo, float amplitud, float vel, float alcance, float desfase)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        SecurityCameraLaser cam = o.AddComponent<SecurityCameraLaser>();
        cam.Configurar(angulo, amplitud, vel, alcance, desfase);
        return cam;
    }

    public static DoorTransition Puerta(Transform parent, string nombre, Vector2 pos, Vector2 colTam, Color color, Vector2 visTam,
        string destino, Transform spawn, LocationID lugar, Vector2 camMin, Vector2 camMax, bool bloqueada = false, string motivo = "")
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(parent);
        o.transform.position = new Vector3(pos.x, pos.y, 0f);
        BoxCollider2D c = o.AddComponent<BoxCollider2D>();
        c.size = colTam;
        c.isTrigger = true;
        o.AddComponent<SolidSprite>().Configurar(color, visTam, false, 3);
        DoorTransition d = o.AddComponent<DoorTransition>();
        d.Configurar(destino, spawn, lugar, camMin, camMax, bloqueada, motivo);
        return d;
    }

    public static void Destruir(GameObject g)
    {
        if (g == null) return;
        g.transform.SetParent(null);
        if (Application.isPlaying) Object.Destroy(g); else Object.DestroyImmediate(g);
    }
}
