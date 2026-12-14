using UnityEditor;
using UnityEngine;

// Automatizador de Editor para construir la Fase 3 completa con un solo clic desde el menú superior de Unity.
public static class Phase3Builder
{
    [MenuItem("ARTUR/Construir Fase 3")]
    public static void ConstruirFase3()
    {
        Phase2Builder.Construir();
        Debug.Log("ARTUR: Fase 3 (Combate Táctico, Pistola 9mm, Sigilo con Cono de Visión, Recursos, Bóveda del Muelle y Jefe Marcus) construida con éxito.");
    }
}
