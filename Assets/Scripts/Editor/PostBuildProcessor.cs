#if UNITY_EDITOR
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using Debug = UnityEngine.Debug;

public class PostBuildProcessor
{
    private static string ScriptsFolderPath = "../../scripts";

    [PostProcessBuild]
    public static void OnPostprocessBuild(BuildTarget target, string pathToBuiltProject)
    {
#if UNITY_IOS
        FixPlist();
#endif
    }

    public static void FixPlist()
    {
        RunScript("fixPlist.py");
    }

    private static void RunScript(string scriptPath)
    {
        var commandName = "python3";
        var arguments = Path.Combine(ScriptsFolderPath, scriptPath);

        Debug.Log($"Running: {arguments}");

        var startInfo = new ProcessStartInfo()
        {
            FileName = commandName,
            Arguments = arguments,
        };
        var proc = new Process()
        {
            StartInfo = startInfo,
        };

        proc.Start();
    }
}
#endif
