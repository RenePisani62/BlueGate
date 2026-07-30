using BlueGate.Agent.Models;

namespace BlueGate.Agent.Services;

public class BehaviourEngine
{
    private readonly Dictionary<string, ProcessContext> _processes =
        new(StringComparer.OrdinalIgnoreCase);

    public ProcessContext? GetOrCreate(SysmonNetworkEvent networkEvent)
    {
        ArgumentNullException.ThrowIfNull(networkEvent);

        if (string.IsNullOrWhiteSpace(networkEvent.ProcessGuid))
        {
            return null;
        }

       if (_processes.TryGetValue(
        networkEvent.ProcessGuid,
        out var existing))
{
    existing.NetworkEventCount++;
    existing.LastSeen = networkEvent.TimeCreated;

if (existing.ProcessName.EndsWith(
        "powershell.exe",
        StringComparison.OrdinalIgnoreCase)
    || existing.ProcessName.EndsWith(
        "pwsh.exe",
        StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine(
        $"[Behaviour] {existing.ProcessName} " +
        $"({existing.ProcessGuid}) " +
        $"Network Events: {existing.NetworkEventCount}");
}

return existing;
}

        var context = new ProcessContext
        {
            ProcessGuid = networkEvent.ProcessGuid,
            ProcessId = networkEvent.ProcessId,
            ProcessName =
                networkEvent.ProcessName
                ?? networkEvent.Image
                ?? string.Empty,
            StartTime = networkEvent.TimeCreated,
            LastSeen = networkEvent.TimeCreated,
            NetworkEventCount = 1
        };

       _processes[networkEvent.ProcessGuid] = context;

if (context.ProcessName.EndsWith(
        "powershell.exe",
        StringComparison.OrdinalIgnoreCase)
    || context.ProcessName.EndsWith(
        "pwsh.exe",
        StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine(
        $"[Behaviour] New Process " +
        $"{context.ProcessName} " +
        $"({context.ProcessGuid})");
}
return context;
    }
    private static bool IsPowerShell(string processName)
{
    return processName.EndsWith(
               "powershell.exe",
               StringComparison.OrdinalIgnoreCase)
           || processName.EndsWith(
               "pwsh.exe",
               StringComparison.OrdinalIgnoreCase);
}
}