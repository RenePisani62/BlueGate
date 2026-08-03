namespace BlueGate.Agent.Models;

public class ProcessContext
{
    public string ProcessGuid { get; init; } = string.Empty;

    public string? ParentProcessGuid { get; init; }

    public int? ProcessId { get; init; }

    public int? ParentProcessId { get; init; }

    public string ProcessName { get; init; } = string.Empty;

    public DateTime StartTime { get; init; }
    public DateTime LastSeen { get; set; }

    public List<string> Children { get; } = new();

    public int Confidence { get; set; }
    public List<string> ConfidenceReasons { get; } = new();
    public int NetworkEventCount { get; set; }

    public List<string> MitreTechniques { get; } = new();
}