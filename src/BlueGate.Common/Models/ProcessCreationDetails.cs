namespace BlueGate.Common.Models;

public class ProcessCreationDetails
{
    public long EventRecordId { get; set; }

    public DateTimeOffset EventTime { get; set; }

    public string ProcessGuid { get; set; } = string.Empty;

    public int? ProcessId { get; set; }

    public string ProcessName { get; set; } = string.Empty;

    public string? Image { get; set; }

    public string? CommandLine { get; set; }

    public string? CurrentDirectory { get; set; }

    public string? User { get; set; }

    public string? IntegrityLevel { get; set; }

    public string? Hashes { get; set; }

    public string? ParentProcessGuid { get; set; }

    public int? ParentProcessId { get; set; }

    public string? ParentImage { get; set; }

    public string? ParentCommandLine { get; set; }

    public string? ParentUser { get; set; }
}