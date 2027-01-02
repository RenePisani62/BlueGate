using BlueGate.Common.Models;
using BlueGate.Agent.Models;
using BlueGate.Agent.Data;
using Microsoft.Data.Sqlite;

namespace BlueGate.Agent.Services;

public class BehaviourEngine
{
    private readonly BehaviourRepository _behaviourRepository;

    private readonly Dictionary<string, ProcessContext> _processes =
        new(StringComparer.OrdinalIgnoreCase);

    public BehaviourEngine(
        BehaviourRepository behaviourRepository)
    {
        _behaviourRepository = behaviourRepository
            ?? throw new ArgumentNullException(
                nameof(behaviourRepository));
    }

    public IReadOnlyCollection<ProcessContext> Processes
    {
        get
        {
            return _processes.Values;
        }
    }

    public ProcessContext? GetOrCreate(
    SysmonNetworkEvent networkEvent,
    SqliteConnection? connection = null,
    SqliteTransaction? transaction = null)
    {
        ArgumentNullException.ThrowIfNull(networkEvent);

        if (string.IsNullOrWhiteSpace(networkEvent.ProcessGuid))
        {
            return null;
        }

        // Check the in-memory cache first.
        if (!_processes.TryGetValue(
            networkEvent.ProcessGuid,
            out var context))
        {
            // Restore persistent state from SQLite.
context = connection is not null
    ? _behaviourRepository.GetByProcessGuid(
        networkEvent.ProcessGuid,
        connection,
        transaction)
    : _behaviourRepository.GetByProcessGuid(
        networkEvent.ProcessGuid);

            if (context is not null)
            {
                Console.WriteLine(
                    $"[Behaviour] Restored {context.ProcessName} " +
                    $"({context.ProcessGuid}) " +
                    $"Network Events: {context.NetworkEventCount}");
            }
            else
            {
                // No historical record exists.
                context = new ProcessContext
                {
                    ProcessGuid = networkEvent.ProcessGuid,
                    ProcessId = networkEvent.ProcessId,
                    ProcessName =
                        networkEvent.ProcessName
                        ?? networkEvent.Image
                        ?? string.Empty,
                    StartTime = networkEvent.TimeCreated,
                    LastSeen = networkEvent.TimeCreated,
                    NetworkEventCount = 0
                };

                if (IsPowerShell(context.ProcessName))
                {
                    Console.WriteLine(
                        $"[Behaviour] New Process " +
                        $"{context.ProcessName} " +
                        $"({context.ProcessGuid})");
                }
            }

            // Cache the restored or newly created context.
            _processes[networkEvent.ProcessGuid] = context;
        }

        // Process the current network event.
        context.NetworkEventCount++;

        if (networkEvent.TimeCreated.ToUniversalTime() <
    context.StartTime.ToUniversalTime())
{
    context.StartTime = networkEvent.TimeCreated;
}

if (networkEvent.TimeCreated.ToUniversalTime() >
    context.LastSeen.ToUniversalTime())
{
    context.LastSeen = networkEvent.TimeCreated;
}

        UpdateConfidence(context);

        if (IsPowerShell(context.ProcessName))
        {
            Console.WriteLine(
                $"[Behaviour] {context.ProcessName} " +
                $"({context.ProcessGuid}) " +
                $"Network Events: {context.NetworkEventCount}");
        }

        return context;
    }

    public ProcessContext? ObserveProcessCreation(
    SysmonProcessCreationEvent processEvent,
    SqliteConnection connection,
    SqliteTransaction? transaction)
{
    ArgumentNullException.ThrowIfNull(processEvent);

    if (string.IsNullOrWhiteSpace(processEvent.ProcessGuid))
    {
        return null;
    }

    if (!_processes.TryGetValue(
        processEvent.ProcessGuid,
        out var context))
    {
        context = _behaviourRepository.GetByProcessGuid(
            processEvent.ProcessGuid,
            connection,
            transaction);
    }

    var processName =
        !string.IsNullOrWhiteSpace(processEvent.ProcessName)
            ? processEvent.ProcessName
            : processEvent.Image ?? string.Empty;

    if (context is null)
    {
        context = new ProcessContext
        {
            ProcessGuid = processEvent.ProcessGuid,
            ProcessId = processEvent.ProcessId,
            ProcessName = processName,
            StartTime = processEvent.TimeCreated,
            LastSeen = processEvent.TimeCreated,
            NetworkEventCount = 0,
            Confidence = 0
        };
    }
    else
    {
        context.ProcessId =
            processEvent.ProcessId ?? context.ProcessId;

        if (!string.IsNullOrWhiteSpace(processName))
        {
            context.ProcessName = processName;
        }

        if (processEvent.TimeCreated.ToUniversalTime() <
            context.StartTime.ToUniversalTime())
        {
            context.StartTime = processEvent.TimeCreated;
        }

        if (processEvent.TimeCreated.ToUniversalTime() >
            context.LastSeen.ToUniversalTime())
        {
            context.LastSeen = processEvent.TimeCreated;
        }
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

    private static void UpdateConfidence(ProcessContext context)
    {
        context.Confidence = 0;
        context.ConfidenceReasons.Clear();

        var processName = Path.GetFileName(context.ProcessName);

        if (processName.Equals(
            "powershell.exe",
            StringComparison.OrdinalIgnoreCase))
        {
            context.Confidence += 10;

            context.ConfidenceReasons.Add(
                "PowerShell detected (+10)");
        }

        if (context.NetworkEventCount >= 25)
        {
            context.Confidence += 5;

            context.ConfidenceReasons.Add(
                "High network activity (+5)");
        }
    }

    public IReadOnlyCollection<ProcessContext> GetTrackedProcesses()
    {
        return _processes.Values.ToList();
    }
}