namespace BlueGate.Agent.Models;

public class SysmonProcessCreationEvent
{
    public long EventRecordId { get; set; }

    public DateTime TimeCreated { get; set; }

    public string ProcessGuid { get; set; } = string.Empty;

    public int? ProcessId { get; set; }

    public string ProcessName { get; set; } = string.Empty;

    public string? Image { get; set; }

    public string? FileVersion { get; set; }

    public string? Description { get; set; }

    public string? Product { get; set; }

    public string? Company { get; set; }

    public string? OriginalFileName { get; set; }

    public string? CommandLine { get; set; }

    public string? CurrentDirectory { get; set; }

    public string? User { get; set; }

    public string? LogonGuid { get; set; }

    public string? LogonId { get; set; }

    public int? TerminalSessionId { get; set; }

    public string? IntegrityLevel { get; set; }

    public string? Hashes { get; set; }

    public string? ParentProcessGuid { get; set; }

    public int? ParentProcessId { get; set; }

    public string? ParentImage { get; set; }

    public string? ParentCommandLine { get; set; }

    public string? ParentUser { get; set; }
}