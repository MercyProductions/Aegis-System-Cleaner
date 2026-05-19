using System.Diagnostics;

namespace AegisCleaner.Utilities;

public sealed record CommandResult(int ExitCode, string Output);

public static class CommandRunner
{
    public static async Task<CommandResult> RunAsync(string fileName, string arguments, TimeSpan timeout)
    {
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        process.Start();
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();
        var waitTask = process.WaitForExitAsync();
        var timeoutTask = Task.Delay(timeout);
        var completed = await Task.WhenAny(waitTask, timeoutTask);
        if (completed == timeoutTask)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch
            {
                // Process may have exited between timeout and kill.
            }

            return new CommandResult(-1, "Command timed out. No changes were assumed complete.");
        }

        var output = await outputTask;
        var error = await errorTask;
        return new CommandResult(process.ExitCode, string.Join(Environment.NewLine, [output, error]).Trim());
    }
}
