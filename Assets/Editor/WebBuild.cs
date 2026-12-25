using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Web sürümünü Builds/Web klasörüne alır. Menüden ya da komut satırından çalışır.</summary>
public static class WebBuild
{
    [MenuItem("Sudoku/Web sürümünü al")]
    public static void Build()
    {
        // GitHub Pages sıkıştırılmış dosyaların başlığını göndermez, bu yüzden dosyaları sayfa kendisi açar.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.SplashScreen.backgroundColor = new Color32(0xFC, 0xF4, 0xF2, 0xFF);
        PlayerSettings.SplashScreen.unityLogoStyle = PlayerSettings.SplashScreen.UnityLogoStyle.DarkOnLight;

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = "Builds/Web",
            target = BuildTarget.WebGL,
        });
        bool ok = report.summary.result == BuildResult.Succeeded;
        Debug.Log($"Web build: {report.summary.result}, {report.summary.totalSize / 1048576} MB");
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
    }
}
