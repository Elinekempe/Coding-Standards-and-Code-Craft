using UnityEditor;
using UnityEngine;
using System.IO;

public class MultiPlatformBuilder
{
    [MenuItem("Build/Bouw Windows en Linux")]
    public static void BuildWindowsAndLinux()
    {
        // Vraag de gebruiker waar de builds opgeslagen moeten worden
        string rootBuildPath = EditorUtility.OpenFolderPanel("Kies hoofdmap voor de builds", "", "");
        if (string.IsNullOrEmpty(rootBuildPath)) return;

        // Haal alle actieve scènes op uit je Build Settings
        string[] scenes = GetActiveScenes();

        // 1. Bouw voor Windows
        Debug.Log("🔨 Starten met Windows build...");
        string windowsPath = Path.Combine(rootBuildPath, "Windows", "Game.exe");
        BuildPipeline.BuildPlayer(scenes, windowsPath, BuildTarget.StandaloneWindows64, BuildOptions.None);
        Debug.Log("✅ Windows build klaar!");

        // 2. Bouw voor Linux
        Debug.Log("🔨 Starten met Linux build...");
        string linuxPath = Path.Combine(rootBuildPath, "Linux", "Game.x86_64");
        BuildPipeline.BuildPlayer(scenes, linuxPath, BuildTarget.StandaloneLinux64, BuildOptions.None);
        Debug.Log("✅ Linux build klaar!");
        
        Debug.Log("🎉 Allebei de builds zijn succesvol afgerond!");
    }

    private static string[] GetActiveScenes()
    {
        var scenes = EditorBuildSettings.scenes;
        System.Collections.Generic.List<string> activeScenes = new System.Collections.Generic.List<string>();
        foreach (var scene in scenes)
        {
            if (scene.enabled) activeScenes.Add(scene.path);
        }
        return activeScenes.ToArray();
    }
}
