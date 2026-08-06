using BlueGate.Agent.Data;
using BlueGate.Agent.Readers;
namespace BlueGate.Agent.Health;
using BlueGate.Common.Models;


    public class HealthMonitor
{
 private readonly AlertRepository _alertRepository;
private readonly SysmonReader _sysmonReader;

public HealthMonitor(
    AlertRepository alertRepository,
    SysmonReader sysmonReader)
{
    _alertRepository = alertRepository;
    _sysmonReader = sysmonReader;
}
    public HealthStatus GetStatus()
    {
        var pollTime = DateTime.Now;
       return new HealthStatus
{
    DatabaseConnected = _alertRepository.TestConnection(),
    SysmonAvailable = _sysmonReader.IsAvailable(),
    MonitoringActive = true,

    LastSuccessfulPoll = pollTime,
    LastProcessedEventTime = pollTime,
    TelemetryLag = TimeSpan.Zero,

    LastError = "None",
};
    }
    
}