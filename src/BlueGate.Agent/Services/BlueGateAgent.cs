using BlueGate.Agent.Data;
using BlueGate.Agent.Detections;
using BlueGate.Agent.Readers;
using BlueGate.Agent.Models;
using BlueGate.Agent.Presentation;
using System.Diagnostics;
using BlueGate.Agent.Health;
using BlueGate.Common.Models;
using Microsoft.Data.Sqlite;


namespace BlueGate.Agent.Services;

public class BlueGateAgent
{
    private readonly SysmonReader _sysmonReader;
    private readonly DetectionEngine _detectionEngine;
    private readonly BehaviourEngine _behaviourEngine;
    private readonly AlertRepository _alertRepository;
    private readonly BehaviourRepository _behaviourRepository;
private readonly ProcessCreationRepository _processCreationRepository;
    private readonly ConsoleDashboard _dashboard;
    private readonly ConfigurationRepository _configurationRepository;
    private readonly string _databasePath;
    private readonly DateTime _startedAt = DateTime.Now;
    private readonly HealthMonitor _healthMonitor;
   private long _lastProcessedEventRecordId;
private long _lastProcessedProcessCreationEventRecordId;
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

_processCreationRepository =
    new ProcessCreationRepository(_databasePath);

    _alertRepository.Initialise();
_configurationRepository.Initialise();
_behaviourRepository.Initialise();
_processCreationRepository.Initialise();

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

    var processCreationCheckpoint =
    _configurationRepository.GetValue(
        "LastProcessedProcessCreationEventRecordId");

if (processCreationCheckpoint is null)
{
    var oldestRecordId =
        _sysmonReader.GetOldestProcessCreationEventRecordId();

    _lastProcessedProcessCreationEventRecordId =
        oldestRecordId > 0 ? oldestRecordId - 1 : 0;

    _configurationRepository.SetValue(
        "LastProcessedProcessCreationEventRecordId",
        _lastProcessedProcessCreationEventRecordId.ToString());

    Console.WriteLine(
        $"Created process creation checkpoint at EventRecordId " +
        $"{_lastProcessedProcessCreationEventRecordId}");
}
else
{
    _lastProcessedProcessCreationEventRecordId =
        long.Parse(processCreationCheckpoint);

    Console.WriteLine(
        $"Loaded process creation checkpoint " +
        $"{_lastProcessedProcessCreationEventRecordId}");
}


    Console.WriteLine("BlueGate continuous monitoring started.");
    Console.WriteLine(
        $"Starting after Sysmon record ID: " +
        $"{_lastProcessedEventRecordId}");
    Console.WriteLine("Press Ctrl+C to stop.");
    Console.WriteLine();

   while (true)
{
    var networkBacklogLikelyRemaining =
        RunOnce();

    var processCreationBacklogLikelyRemaining =
        RunProcessCreationOnce();

    if (!networkBacklogLikelyRemaining &&
        !processCreationBacklogLikelyRemaining)
    {
        Thread.Sleep(5000);
    }
}
}
    public bool RunOnce()
{
    var stopwatch = Stopwatch.StartNew();

    var events = _sysmonReader.GetNetworkEventsAfter(
        _lastProcessedEventRecordId,
        MaxEventsPerBatch);

    var candidateCheckpoint = _lastProcessedEventRecordId;

    var newEvents = new List<SysmonNetworkEvent>();
    var alerts = new List<Models.Alert>();

    var savedAlertCount = 0;
    var duplicateEventCount = 0;

    if (events.Count > 0)
    {
        candidateCheckpoint = events.Max(
            networkEvent => networkEvent.EventRecordId);

        using var connection =
            new SqliteConnection(
                $"Data Source={_databasePath}");

        connection.Open();

        using var transaction =
            connection.BeginTransaction();

        try
        {
            foreach (var networkEvent in events)
            {
                var inserted =
                    _behaviourRepository.SaveEvent(
                        networkEvent,
                        connection,
                        transaction);

                if (!inserted)
                {
                    duplicateEventCount++;
                    continue;
                }

                var processContext =
                    _behaviourEngine.GetOrCreate(
                        networkEvent,
                        connection,
                        transaction);

                if (processContext is null)
                {
                    throw new InvalidOperationException(
                        $"Unable to establish process context " +
                        $"for EventRecordId " +
                        $"{networkEvent.EventRecordId}.");
                }

                if (!_behaviourRepository.Save(
                    processContext,
                    connection,
                    transaction))
                {
                    throw new InvalidOperationException(
                        $"Failed to persist behavioural state " +
                        $"for {processContext.ProcessGuid}.");
                }

                newEvents.Add(networkEvent);
            }

            alerts.AddRange(
                _detectionEngine.Analyse(newEvents));

            foreach (var alert in alerts)
            {
                if (_alertRepository.Save(
                    alert,
                    connection,
                    transaction))
                {
                    savedAlertCount++;
                }
            }

            _configurationRepository.SetValue(
                "LastProcessedEventRecordId",
                candidateCheckpoint.ToString(),
                connection,
                transaction);

            transaction.Commit();
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"[Database] Batch transaction failed: " +
                $"{ex.Message}");

            Console.WriteLine(
                "[Database] Agent terminating to protect " +
                "behavioural state integrity.");

            throw;
        }

        _lastProcessedEventRecordId =
            candidateCheckpoint;

        Console.WriteLine(
            $"Checkpoint updated to EventRecordId " +
            $"{_lastProcessedEventRecordId}");
    }

    foreach (var alert in alerts)
    {
        DisplayAlert(alert);
    }

    Console.WriteLine(
        $"New events committed: {newEvents.Count}");

    Console.WriteLine(
        $"Duplicate events skipped: {duplicateEventCount}");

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

    _dashboard.DisplayBehaviour(
        _behaviourEngine.GetTrackedProcesses());

        return events.Count == MaxEventsPerBatch;
}

    private bool RunProcessCreationOnce()
    {
        var events = _sysmonReader.GetProcessCreationEventsAfter(
            _lastProcessedProcessCreationEventRecordId,
            MaxEventsPerBatch);

        if (events.Count == 0)
        {
            return false;
        }

        var candidateCheckpoint = events.Max(
            processEvent => processEvent.EventRecordId);

        var insertedEventCount = 0;
        var duplicateEventCount = 0;

        using var connection =
            new SqliteConnection(
                $"Data Source={_databasePath}");

        connection.Open();

        using var transaction =
            connection.BeginTransaction();

        try
        {
            foreach (var processEvent in events)
            {
                var inserted =
                    _processCreationRepository.SaveEvent(
                        processEvent,
                        connection,
                        transaction);

                if (!inserted)
{
    duplicateEventCount++;
    continue;
}

var processContext =
    _behaviourEngine.ObserveProcessCreation(
        processEvent,
        connection,
        transaction);

if (processContext is null)
{
    throw new InvalidOperationException(
        $"Unable to establish process context " +
        $"for EventRecordId {processEvent.EventRecordId}.");
}

if (!_behaviourRepository.Save(
    processContext,
    connection,
    transaction))
{
    throw new InvalidOperationException(
        $"Failed to persist behavioural state " +
        $"for {processContext.ProcessGuid}.");
}

insertedEventCount++;
            }

            _configurationRepository.SetValue(
                "LastProcessedProcessCreationEventRecordId",
                candidateCheckpoint.ToString(),
                connection,
                transaction);

            transaction.Commit();
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"[Process Creation] Batch transaction failed: " +
                $"{ex.Message}");

            Console.WriteLine(
                "[Process Creation] Agent terminating to protect " +
                "telemetry integrity.");

            throw;
        }

        _lastProcessedProcessCreationEventRecordId =
            candidateCheckpoint;

        Console.WriteLine(
            $"[Event ID 1] Events read: {events.Count}");

        Console.WriteLine(
            $"[Event ID 1] New events committed: " +
            $"{insertedEventCount}");

        Console.WriteLine(
            $"[Event ID 1] Duplicate events skipped: " +
            $"{duplicateEventCount}");

        Console.WriteLine(
            $"[Event ID 1] Checkpoint updated to: " +
            $"{_lastProcessedProcessCreationEventRecordId}");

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