
namespace BlueGate.Common.Models;

public class BehaviourNetworkEvent
{
    public long EventRecordId { get; set; }

    public string ProcessGuid { get; set; } = string.Empty;

    public int? ProcessId { get; set; }

    public string ProcessName { get; set; } = string.Empty;

    public DateTime EventTime { get; set; }

    public string? DestinationIp { get; set; }

    public int? DestinationPort { get; set; }

    public string? Protocol { get; set; }
}