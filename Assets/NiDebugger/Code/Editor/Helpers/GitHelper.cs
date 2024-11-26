using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace NiDebugger.Editor.Helpers
{
    public static class GitHelper
    {
        #region Async
        
        public static async Task CloneOrUpdateRepositoryAsync(string repositoryUrl, string localPath)
        {
            try
            {
                var fullPath = Path.Combine(Application.dataPath, localPath);
                
                if (Directory.Exists(Path.Combine(fullPath, ".git")))
                {
                    await PullRepositoryAsync(fullPath);
                }
                else
                {
                    await CloneRepositoryAsync(repositoryUrl, fullPath);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Git operation failed: {e.Message}");
                throw;
            }
        }

        private static Task CloneRepositoryAsync(string repositoryUrl, string localPath)
        {
            Debug.Log($"Cloning repository from {repositoryUrl} to {localPath}");
            return ExecuteCommandAsync(Path.GetDirectoryName(localPath), $"clone {repositoryUrl} \"{localPath}\"");
        }

        private static Task PullRepositoryAsync(string localPath)
        {
            Debug.Log($"Pulling latest changes in {localPath}");
            return ExecuteCommandAsync(localPath, "pull");
        }

        private static async Task ExecuteCommandAsync(string workingDir, string arguments)
        {
            var processInfo = new ProcessStartInfo("git", arguments)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = workingDir
            };

            using var process = new Process();
            process.StartInfo = processInfo;

            var tcs = new TaskCompletionSource<bool>();
            
            process.EnableRaisingEvents = true;
            process.Exited += (sender, args) =>
            {
                var output = process.StandardOutput.ReadToEnd();
                var error = process.StandardError.ReadToEnd();
                
                if (process.ExitCode != 0)
                {
                    tcs.SetException(new Exception($"Git command failed: {error}"));
                }
                else
                {
                    Debug.Log($"Git command output: {output}");
                    tcs.SetResult(true);
                }
            };
            
            process.Start();
            await tcs.Task;
        }

        #endregion

        #region Common

        public static void CloneOrUpdateRepository(string repositoryUrl, string localPath)
        {
            try
            {
                var fullPath = Path.Combine(Application.dataPath, localPath);
                
                if (Directory.Exists(Path.Combine(fullPath, ".git")))
                {
                    PullRepository(fullPath);
                }
                else
                {
                    CloneRepository(repositoryUrl, fullPath);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Git operation failed: {e.Message}");
                throw;
            }
        }

        private static void CloneRepository(string repositoryUrl, string localPath)
        {
            Debug.Log($"Cloning repository from {repositoryUrl} to {localPath}");
            ExecuteCommand(Path.GetDirectoryName(localPath), $"clone {repositoryUrl} \"{localPath}\"");
        }

        private static void PullRepository(string localPath)
        {
            Debug.Log($"Pulling latest changes in {localPath}");
            ExecuteCommand(localPath, "pull");
        }

        private static void ExecuteCommand(string workingDir, string arguments)
        {
            var processInfo = new ProcessStartInfo("git", arguments)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = workingDir
            };

            using var process = Process.Start(processInfo);
            
            if (process == null)
            {
                throw new Exception("Failed to start git process");
            }
            
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            
            process.WaitForExit();
            
            if (process.ExitCode != 0)
            {
                throw new Exception($"Git command failed: {error}");
            }
            
            Debug.Log($"Git command output: {output}");
        }
        
        #endregion
    }
}