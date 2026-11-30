using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Ferramentas para rodar o construtor e gerar o build sem abrir o Unity (modo batch).
/// Uso pela linha de comando (com o Unity fechado), via tools/unity.ps1:
///   -executeMethod BatchTools.BuildProject   → roda o construtor do projeto
///   -executeMethod BatchTools.BuildWindows   → gera o build para Windows em Build_Windows/
/// No modo batch, termina com código 0 (sucesso) ou 1 (erro), para o script saber o resultado.
/// O build para Windows também fica no menu Coletor de Cristais > Gerar Build Windows.
/// </summary>
public static class BatchTools
{
    const string BuildFolderName = "Build_Windows";
    const string ExeName = "ColetorDeCristais.exe";

    static readonly List<string> errors = new List<string>();

    /// <summary>Roda o construtor (equivalente ao menu Construir Projeto Completo).</summary>
    public static void BuildProject()
    {
        bool ok = RunWatchingErrors(ProjectBuilder.RunBuild);
        Finish(ok, "Construção do projeto");
    }

    /// <summary>Gera o build para Windows a partir das cenas já construídas.</summary>
    public static void BuildWindows()
    {
        bool ok = RunWatchingErrors(BuildWindowsPlayer);
        Finish(ok, "Build para Windows");
    }

    [MenuItem("Coletor de Cristais/Gerar Build Windows")]
    static void BuildWindowsMenu()
    {
        bool ok = BuildWindowsPlayer();
        string folder = BuildFolder();
        if (ok)
        {
            EditorUtility.DisplayDialog("Coletor de Cristais", "Build gerado em:\n" + folder, "OK");
            EditorUtility.RevealInFinder(Path.Combine(folder, ExeName));
        }
        else
        {
            EditorUtility.DisplayDialog("Erro no build", "O build falhou. Veja o Console para detalhes.", "OK");
        }
    }

    static string BuildFolder()
    {
        // Pasta ao lado de Assets (fora do projeto Unity; ignorada pelo git).
        return Path.Combine(Directory.GetParent(Application.dataPath).FullName, BuildFolderName);
    }

    static bool BuildWindowsPlayer()
    {
        List<string> scenes = new List<string>();
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            if (s.enabled) scenes.Add(s.path);
        }
        if (scenes.Count == 0)
        {
            Debug.LogError("[BatchTools] Nenhuma cena nas Build Settings. Rode o construtor antes do build.");
            return false;
        }

        string folder = BuildFolder();
        if (Directory.Exists(folder)) Directory.Delete(folder, true);   // build limpo a cada vez
        Directory.CreateDirectory(folder);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes.ToArray(),
            locationPathName = Path.Combine(folder, ExeName),
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("[BatchTools] Build falhou: " + report.summary.result + " (" + report.summary.totalErrors + " erros).");
            return false;
        }

        // Pastas de depuração que o Unity cria e que não devem ir para o jogador ("DontShip").
        foreach (string dir in Directory.GetDirectories(folder))
        {
            string name = Path.GetFileName(dir);
            if (name.Contains("DontShip") || name.Contains("DoNotShip")) Directory.Delete(dir, true);
        }

        // As licenças das fontes (DejaVu e Rajdhani) precisam acompanhar o jogo distribuído.
        foreach (string file in new[] { "LICENSE_DejaVu.txt", "LICENSE_Rajdhani_OFL.txt" })
            File.Copy(Path.Combine(Application.dataPath, "_Project/Fonts/" + file), Path.Combine(folder, file), true);

        // LEIA-ME com controles, como jogar e créditos, ao lado do .exe.
        string readme = Path.Combine(Application.dataPath, "../docs/LEIA-ME_BUILD.txt");
        if (File.Exists(readme)) File.Copy(readme, Path.Combine(folder, "LEIA-ME.txt"), true);

        Debug.Log("[BatchTools] Build gerado em " + folder + " (" + (report.summary.totalSize / (1024 * 1024)) + " MB).");
        return true;
    }

    /// <summary>Executa a ação e considera falha se ela retornar false ou se aparecer erro no log.</summary>
    static bool RunWatchingErrors(System.Func<bool> action)
    {
        errors.Clear();
        Application.logMessageReceived += OnLog;
        bool ok;
        try
        {
            ok = action();
        }
        catch (System.Exception e)
        {
            Debug.LogError("[BatchTools] Exceção: " + e);
            ok = false;
        }
        finally
        {
            Application.logMessageReceived -= OnLog;
        }
        return ok && errors.Count == 0;
    }

    static void OnLog(string message, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message);
    }

    static void Finish(bool ok, string what)
    {
        if (ok)
        {
            Debug.Log("[BatchTools] " + what + ": SUCESSO");
        }
        else
        {
            Debug.LogError("[BatchTools] " + what + ": FALHOU (" + errors.Count + " erro(s) no log)");
            foreach (string e in errors) Debug.LogError("[BatchTools]   - " + e);
        }
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
    }
}
