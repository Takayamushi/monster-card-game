using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace SharedEngine.PRViewer
{
    /// <summary>Runs the git program without freezing Unity.</summary>
    public static class GitCommand
    {
        public static async Task<GitResult> Run(string folder, params string[] arguments)
        {
            var startInfo = new ProcessStartInfo("git")
            {
                WorkingDirectory = folder,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            foreach (string argument in arguments)
                startInfo.ArgumentList.Add(argument);
            // Nobody can answer a question in a hidden window, so Git has to fail instead of asking.
            startInfo.Environment["GIT_TERMINAL_PROMPT"] = "0";

            using var process = new Process { StartInfo = startInfo };
            try
            {
                process.Start();
            }
            catch (Win32Exception)
            {
                return new GitResult(-1, "", "The git program could not be started. Is Git installed?");
            }

            process.StandardInput.Close();
            // Both are read at once: Git stops when one of them fills up.
            Task<string> output = process.StandardOutput.ReadToEndAsync();
            Task<string> error = process.StandardError.ReadToEndAsync();
            await Task.WhenAll(output, error);
            await Task.Run(process.WaitForExit);
            return new GitResult(process.ExitCode, output.Result, error.Result);
        }
    }
}
