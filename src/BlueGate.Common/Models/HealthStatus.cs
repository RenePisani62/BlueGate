namespace BlueGate.Common.Models;

public class HealthStatus
{
    public bool DatabaseConnected { get; set; }

    public bool SysmonAvailable { get; set; }
    public AlertSummary? LatestAlert { get; init; }
    public bool MonitoringActive { get; set; }
    public int AlertCount { get; init; }

    public DateTime LastSuccessfulPoll { get; set; }

    public string LastError { get; set; } = "None";
    public DateTime? LastProcessedEventTime { get; set; }
    public TimeSpan? TelemetryLag { get; set; }
}