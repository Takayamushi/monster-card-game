using System.Collections.Generic;
using System.Linq;

namespace Game.Builds.Editor
{
    /// <summary>Runs checks and writes a line per check, and one per problem, into the report.</summary>
    public static class BuildCheckRunner
    {
        /// <summary>A long list of problems is cut short.</summary>
        private const int ShownProblems = 10;

        /// <summary>False when a check that was not skipped stops the build.</summary>
        public static bool Run(IEnumerable<BuildCheck> checks, BuildContext context, ICollection<string> skippedIds,
            ICollection<string> report)
        {
            var passed = true;
            foreach (var check in checks)
            {
                if (skippedIds.Contains(check.Id))
                {
                    report.Add($"SKIPPED  {check.Title} [{check.Id}]");
                    continue;
                }

                var problems = check.FindProblems(context).ToList();
                if (problems.Count == 0)
                {
                    report.Add($"PASSED   {check.Title} [{check.Id}]");
                    continue;
                }

                passed &= !check.Stops;
                report.Add($"{(check.Stops ? "FAILED " : "NOTE   ")}  {check.Title} [{check.Id}]");
                foreach (var problem in problems.Take(ShownProblems))
                    report.Add($"           {problem}");
                if (problems.Count > ShownProblems)
                    report.Add($"           and {problems.Count - ShownProblems} more");
                report.Add($"           Fix: {check.Fix}");
            }

            return passed;
        }
    }
}
