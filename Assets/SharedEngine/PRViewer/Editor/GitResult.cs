namespace SharedEngine.PRViewer
{
    /// <summary>How one run of the git program ended.</summary>
    public readonly struct GitResult
    {
        public readonly int ExitCode;
        public readonly string Output;
        public readonly string Error;

        public GitResult(int exitCode, string output, string error)
        {
            ExitCode = exitCode;
            Output = output;
            Error = error;
        }

        public bool Succeeded => ExitCode == 0;

        /// <summary>What Git said, to show when it refused.</summary>
        public string Message => string.IsNullOrWhiteSpace(Error) ? Output.Trim() : Error.Trim();
    }
}
