using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using Debug = UnityEngine.Debug;

namespace Unity.Zed.Editor
{
    internal static class ZedProcess
    {
        public static bool Launch(string projectDirectory, string filePath, int line, int column)
        {
            var zedPath = ZedDiscovery.FindZed();
            if (string.IsNullOrEmpty(zedPath) || !File.Exists(zedPath))
            {
                Debug.LogError("Zed executable not found. Please configure the path in Edit > Project Settings > Zed Editor.");
                EditorUtility.DisplayDialog(
                    "Zed Not Found",
                    "Zed executable was not found. Please go to Edit > Project Settings > Zed Editor and specify the Zed executable path.",
                    "OK");
                return false;
            }

            try
            {
                var windowBehavior = ZedProjectSettings.instance.WindowBehavior;
                using var projectRequest = StartZed(
                    zedPath, projectDirectory, BuildProjectArguments(projectDirectory, windowBehavior));
                if (string.IsNullOrEmpty(filePath))
                    return true;

                // Wait for Zed to activate the project before opening the file in a separate request.
                projectRequest.WaitForExit();
                if (projectRequest.ExitCode != 0)
                {
                    Debug.LogError($"Zed failed to open project '{projectDirectory}' (exit code {projectRequest.ExitCode}).");
                    return false;
                }

                using var fileRequest = StartZed(zedPath, projectDirectory, BuildFileArguments(filePath, line, column));
                return true;
            }
            catch (Win32Exception ex)
            {
                Debug.LogError($"Failed to launch Zed: {ex.Message}");
                EditorUtility.DisplayDialog(
                    "Failed to Launch Zed",
                    $"Failed to start Zed at path '{zedPath}'. Please check the path in Edit > Project Settings > Zed Editor.\n\nError: {ex.Message}",
                    "OK");
                return false;
            }
        }

        internal static string BuildProjectArguments(string projectDirectory, ZedWindowBehavior windowBehavior)
        {
            var windowArgument = windowBehavior == ZedWindowBehavior.AlwaysNewWorkspace ? "--new" : "--existing";
            return $"{windowArgument} {QuoteArgument(projectDirectory)}";
        }

        internal static string BuildFileArguments(string filePath, int line, int column)
        {
            if (line > 0)
            {
                filePath += $":{line}";
                if (column > 0)
                    filePath += $":{column}";
            }

            return $"--existing {QuoteArgument(filePath)}";
        }

        private static string QuoteArgument(string argument)
        {
            var quoted = new StringBuilder();
            quoted.Append('"');

            var backslashes = 0;
            foreach (var c in argument)
            {
                if (c == '\\')
                {
                    backslashes++;
                    continue;
                }

                if (c == '"')
                {
                    quoted.Append('\\', backslashes * 2 + 1);
                    quoted.Append('"');
                    backslashes = 0;
                    continue;
                }

                if (backslashes > 0)
                {
                    quoted.Append('\\', backslashes);
                    backslashes = 0;
                }

                quoted.Append(c);
            }

            if (backslashes > 0)
                quoted.Append('\\', backslashes * 2);

            quoted.Append('"');
            return quoted.ToString();
        }

        private static Process StartZed(string zedPath, string workingDir, string args)
        {
            var psi = new ProcessStartInfo
            {
                FileName = zedPath,
                Arguments = args,
                WorkingDirectory = workingDir,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            var process = new Process { StartInfo = psi };
            process.Start();
            return process;
        }
    }
}
