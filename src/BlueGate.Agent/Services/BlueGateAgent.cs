using BlueGate.Agent.Data;
using BlueGate.Agent.Detections;
using BlueGate.Agent.Readers;
using BlueGate.Agent.Models;
using BlueGate.Agent.Presentation;
using System.Diagnostics;
using BlueGate.Agent.Health;
using BlueGate.Common.Models;


namespace BlueGate.Agent.Services;

public class BlueGateAgent
{
    private readonly SysmonReader _sysmonReader;
    private readonly DetectionEngine _detectionEngine;
    private readonly BehaviourEngine _behaviourEngine;
    private readonly AlertRepository _alertRepository;
    private readonly BehaviourRepository _behaviourRepository;
    private readonly ConsoleDashboard _dashboard;
    private readonly ConfigurationRepository _configurationRepository;
    private readonly string _databasePath;
    private readonly DateTime _startedAt = DateTime.Now;
    private readonly HealthMonitor _healthMonitor;
    private long _lastProcessedEventRecordId;
    private const int MaxEventsPerBatch = 100;

    

    public BlueGateAgent()
{
    _sysmonReader = new SysmonReader();
    _detectionEngine = new DetectionEngine();

    _databasePath = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "bluegate.db");

    _alertRepository =
        new AlertRepository(_databasePath);

    _configurationRepository =
        new ConfigurationRepository(_databasePath);

    _behaviourRepository =
        new BehaviourRepository(_databasePath);

    _alertRepository.Initialise();
    _configurationRepository.Initialise();
    _behaviourRepository.Initialise();

    _behaviourEngine =
        new BehaviourEngine(_behaviourRepository);

    _healthMonitor = new HealthMonitor(
        _alertRepository,
        _sysmonReader);

    _dashboard = new ConsoleDashboard();
}
  public void Run()
{
    var checkpoint =
        _configurationRepository.GetValue(
            "LastProcessedEventRecordId");

    if (checkpoint is null)
    {
        Console.WriteLine(
            "No previous checkpoint found.");

        _lastProcessedEventRecordId =
            _sysmonReader.GetLatestNetworkEventRecordId();

        _configurationRepository.SetValue(
            "LastProcessedEventRecordId",
            _lastProcessedEventRecordId.ToString());

        Console.WriteLine(
            $"Created baseline at EventRecordId " +
            $"{_lastProcessedEventRecordId}");
    }
    else
    {
        _lastProcessedEventRecordId =
            long.Parse(checkpoint);

        Console.WriteLine(
            $"Loaded checkpoint " +
            $"{_lastProcessedEventRecordId}");
    }

    // Keep the rest of your existing Run() method here.


    Console.WriteLine("BlueGate continuous monitoring started.");
    Console.WriteLine(
        $"Starting after Sysmon record ID: " +
        $"{_lastProcessedEventRecordId}");
    Console.WriteLine("Press Ctrl+C to stop.");
    Console.WriteLine();

    while (true)
{
    var backlogLikelyRemaining = RunOnce();

    if (!backlogLikelyRemaining)
    {
        Thread.Sleep(5000);
    }
}
}
    public bool RunOnce()
    {
        var stopwatch = Stopwatch.StartNew();
        // Console.WriteLine("BlueGate Agent Starting...");
        // Console.WriteLine();

       var events = _sysmonReader.GetNetworkEventsAfter(
    _lastProcessedEventRecordId,
    MaxEventsPerBatch);
   
   var candidateCheckpoint = _lastProcessedEventRecordId;

if (events.Count > 0)
{
    candidateCheckpoint =
        events.Max(networkEvent => networkEvent.EventRecordId);
}
foreach (var networkEvent in events)
{
    var processContext =
        _behaviourEngine.GetOrCreate(networkEvent);

    if (processContext is not null)
{
    _behaviourRepository.SaveEvent(networkEvent);

    if (!_behaviourRepository.Save(processContext))
    {
        throw new InvalidOperationException(
            $"Failed to persist behavioural state for " +
            $"{processContext.ProcessGuid}.");
    }
}
}

       //  Console.WriteLine(
    // $"Found {events.Count} new Sysmon network event(s).");
        // Console.WriteLine();

        var alerts = _detectionEngine.Analyse(events);
        var savedAlertCount = 0;

        foreach (var alert in alerts)
        {
            if (_alertRepository.Save(alert))
            {
                savedAlertCount++;
            }

            DisplayAlert(alert);
        }
       if (events.Count > 0)
{
    _configurationRepository.SetValue(
        "LastProcessedEventRecordId",
        candidateCheckpoint.ToString());

    _lastProcessedEventRecordId = candidateCheckpoint;

    Console.WriteLine(
        $"Checkpoint updated to EventRecordId " +
        $"{_lastProcessedEventRecordId}");
}

        Console.WriteLine(
            $"Generated {alerts.Count} alert(s) this run.");

        Console.WriteLine(
            $"Saved {savedAlertCount} new alert(s) to:");

        Console.WriteLine(_databasePath);
        Console.WriteLine();

        DisplayStoredAlerts();
        
        stopwatch.Stop();
var healthStatus = _healthMonitor.GetStatus();
var cycleResult = new AgentCycleResult
{
    Checkpoint = _lastProcessedEventRecordId,
    EventsRead = events.Count,
    AlertsGenerated = alerts.Count,
    AlertsSaved = savedAlertCount,
    Duration = stopwatch.Elapsed,
    DatabaseAvailable = healthStatus.DatabaseConnected,
    CompletedAt = DateTime.Now,
    Uptime = DateTime.Now - _startedAt,
    Health = healthStatus,
    LastSuccessfulPoll = DateTime.Now
};
    
_dashboard.DisplayCycle(cycleResult);
    // Console.WriteLine("BlueGate Agent Finished.");
_dashboard.DisplayBehaviour(
    _behaviourEngine.GetTrackedProcesses());

    return events.Count == MaxEventsPerBatch;
    
    }

    private void DisplayAlert(Models.Alert alert)
    {
        Console.WriteLine("===== ALERT =====");
        Console.WriteLine($"Alert ID    : {alert.Id}");
        Console.WriteLine($"Event ID    : {alert.Event.EventRecordId}");
        Console.WriteLine($"Time        : {alert.Timestamp:u}");
        Console.WriteLine($"Rule        : {alert.RuleName}");
        Console.WriteLine($"Severity    : {alert.Severity}");
        Console.WriteLine($"Description : {alert.Description}");

        Console.WriteLine(
            $"MITRE       : {alert.MitreTechniqueId} - " +
            $"{alert.MitreTechniqueName}");

        Console.WriteLine(
            $"Tactic      : {alert.MitreTacticId} - " +
            $"{alert.MitreTacticName}");

        Console.WriteLine($"Reference   : {alert.MitreReference}");
        Console.WriteLine($"Process     : {alert.Event.Image}");
        Console.WriteLine($"User        : {alert.Event.User}");

        Console.WriteLine(
            $"Destination : {alert.Event.DestinationIp}:" +
            $"{alert.Event.DestinationPort}");

        Console.WriteLine();
    }

    private void DisplayStoredAlerts()
    {
        var storedAlerts = _alertRepository.GetAll();

        Console.WriteLine("Alerts currently stored:");
        Console.WriteLine("------------------------");

        foreach (var alert in storedAlerts)
        {
            Console.WriteLine(
                $"{alert.Timestamp:u} | " +
                $"{alert.RuleName} | " +
                $"{alert.Severity}");
        }

        Console.WriteLine();
        Console.WriteLine($"Total Alerts: {storedAlerts.Count}");
        Console.WriteLine();
    }
}