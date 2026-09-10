using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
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
                var args = BuildArguments(projectDirectory, filePath, line, column, windowBehavior);

                using (var process = StartZed(zedPath, projectDirectory, args))
                {
                    // 仅释放进程句柄；窗口生命周期及项目匹配交给 Zed 管理。
                }

                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Failed to launch Zed: {ex.Message}");
                EditorUtility.DisplayDialog(
                    "Failed to Launch Zed",
                    $"Failed to start Zed at path '{zedPath}'. Please check the path in Edit > Project Settings > Zed Editor.\n\nError: {ex.Message}",
                    "OK");
                return false;
            }
        }

        internal static string BuildArguments(
            string projectDirectory,
            string filePath,
            int line,
            int column,
            ZedWindowBehavior windowBehavior)
        {
            var argsBuilder = new StringBuilder();

            AppendWindowBehaviorArgument(argsBuilder, windowBehavior);
            AppendArgument(argsBuilder, projectDirectory);
            AppendArgument(argsBuilder, BuildFileArgument(projectDirectory, filePath, line, column));

            return argsBuilder.ToString();
        }

        private static void AppendWindowBehaviorArgument(StringBuilder builder, ZedWindowBehavior windowBehavior)
        {
            switch (windowBehavior)
            {
                case ZedWindowBehavior.Smart:
                    // 始终按路径交给 Zed 匹配项目，兼容手动打开的窗口和 Unity 脚本域重载。
                    // --new 会强制创建窗口；CLI 的存活状态也不能代表项目是否已打开。
                    break;

                case ZedWindowBehavior.ReuseCurrentWindow:
                    AppendArgument(builder, "--existing");
                    break;

                case ZedWindowBehavior.AlwaysNewWorkspace:
                    AppendArgument(builder, "--new");
                    break;
            }
        }

        private static string BuildFileArgument(string projectDirectory, string filePath, int line, int column)
        {
            if (string.IsNullOrEmpty(filePath))
                return null;

            var relativePath = GetRelativePath(projectDirectory, filePath);
            var fileArg = relativePath.Replace('\\', '/');
            if (line > 0)
            {
                fileArg += $":{line}";
                if (column > 0)
                    fileArg += $":{column}";
            }

            return fileArg;
        }

        private static void AppendArgument(StringBuilder builder, string argument)
        {
            if (string.IsNullOrEmpty(argument))
                return;

            if (builder.Length > 0)
                builder.Append(' ');

            builder.Append(QuoteArgument(argument));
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
            //Debug.Log($"[ZedEditor] {zedPath} {args}");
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

        private static string GetRelativePath(string basePath, string fullPath)
        {
            if (string.IsNullOrEmpty(basePath) || string.IsNullOrEmpty(fullPath))
                return fullPath;

            basePath = Path.GetFullPath(basePath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            fullPath = Path.GetFullPath(fullPath);

            if (!fullPath.StartsWith(basePath + Path.DirectorySeparatorChar, System.StringComparison.OrdinalIgnoreCase) &&
                !fullPath.StartsWith(basePath + Path.AltDirectorySeparatorChar, System.StringComparison.OrdinalIgnoreCase))
            {
                return fullPath;
            }

            return fullPath[(basePath.Length + 1)..];
        }
    }
}
