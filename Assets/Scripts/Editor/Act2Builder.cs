using UnityEditor;
using UnityEngine;

// Automatizador de Editor para construir el juego completo incluyendo el Acto 2 desde un único botón en Unity.
public static class Act2Builder
{
    [MenuItem("ARTUR/Construir Acto 2")]
    public static void ConstruirActo2()
    {
        Phase2Builder.Construir();
        Debug.Log("ARTUR: Acto 2 construido con éxito.");
    }
}
