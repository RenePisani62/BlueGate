using BlueGate.Common.Models;
using BlueGate.Server.Services.Interfaces;
using Microsoft.Data.Sqlite;
using System.Text.Json;

namespace BlueGate.Server.Services;

public class BehaviourRepository : IBehaviourRepository
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<BehaviourRepository> _logger;

    public BehaviourRepository(
        IConfiguration configuration,
        ILogger<BehaviourRepository> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public IReadOnlyList<ProcessContext> GetAll()
    {
        var processes = new List<ProcessContext>();

        try
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "BlueGateDatabase");

            using var connection =
                new SqliteConnection(connectionString);

            connection.Open();

            using var command =
                connection.CreateCommand();

            command.CommandText =
"""
SELECT
    ProcessGuid,
    ProcessId,
    ProcessName,
    NetworkEventCount,
    Confidence,
    ConfidenceReasons,
    FirstSeen,
    LastSeen
FROM Behaviour
ORDER BY LastSeen DESC;
""";

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
               processes.Add(new ProcessContext
{
    ProcessGuid = reader.GetString(0),

    ProcessId = reader.IsDBNull(1)
        ? null
        : reader.GetInt32(1),

    ProcessName = reader.IsDBNull(2)
        ? string.Empty
        : reader.GetString(2),

    NetworkEventCount = reader.GetInt32(3),

    Confidence = reader.GetInt32(4),

    ConfidenceReasons =
        reader.IsDBNull(5)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(
                reader.GetString(5))
              ?? new List<string>(),

    StartTime = DateTime.Parse(
        reader.GetString(6)),

    LastSeen = DateTime.Parse(
        reader.GetString(7))
});
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unable to retrieve behavioural state.");
        }

        return processes;
    }
    public ProcessContext? GetByProcessGuid(string processGuid)
{
    try
    {
        var connectionString =
            _configuration.GetConnectionString(
                "BlueGateDatabase");

        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        using var command =
            connection.CreateCommand();

        command.CommandText =
"""
SELECT
    ProcessGuid,
    ProcessId,
    ProcessName,
    NetworkEventCount,
    Confidence,
    ConfidenceReasons,
    FirstSeen,
    LastSeen
FROM Behaviour
WHERE ProcessGuid = $processGuid;
""";
        command.Parameters.AddWithValue(
            "$processGuid",
            processGuid);

        using var reader =
            command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

       return new ProcessContext
{
    ProcessGuid = reader.GetString(0),

    ProcessId = reader.IsDBNull(1)
        ? null
        : reader.GetInt32(1),

    ProcessName = reader.IsDBNull(2)
        ? string.Empty
        : reader.GetString(2),

    NetworkEventCount = reader.GetInt32(3),

    Confidence = reader.GetInt32(4),

    ConfidenceReasons =
        reader.IsDBNull(5)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(
                reader.GetString(5))
              ?? new List<string>(),

    StartTime = DateTime.Parse(
        reader.GetString(6)),

    LastSeen = DateTime.Parse(
        reader.GetString(7))
};
    }
    catch (Exception ex)
    {
        _logger.LogError(
            ex,
            "Unable to retrieve process {ProcessGuid}.",
            processGuid);

        return null;
    }
}

public IReadOnlyList<BehaviourNetworkEvent> GetEventsByProcessGuid(
    string processGuid,
    int limit = 100)
{
    var events = new List<BehaviourNetworkEvent>();

    if (string.IsNullOrWhiteSpace(processGuid))
    {
        return events;
    }

    limit = Math.Clamp(limit, 1, 500);

    try
    {
        var connectionString =
            _configuration.GetConnectionString(
                "BlueGateDatabase");

        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        using var command =
            connection.CreateCommand();

        command.CommandText = """
            SELECT
                EventRecordId,
                ProcessGuid,
                ProcessId,
                ProcessName,
                EventTime,
                DestinationIp,
                DestinationPort,
                Protocol
            FROM BehaviourEvents
            WHERE ProcessGuid = $processGuid
            ORDER BY EventTime DESC, EventRecordId DESC
            LIMIT $limit;
            """;

        command.Parameters.AddWithValue(
            "$processGuid", processGuid);

        command.Parameters.AddWithValue(
            "$limit", limit);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            events.Add(new BehaviourNetworkEvent
            {
                EventRecordId = reader.GetInt64(0),

                ProcessGuid = reader.GetString(1),

                ProcessId = reader.IsDBNull(2)
                    ? null
                    : reader.GetInt32(2),

                ProcessName = reader.IsDBNull(3)
                    ? string.Empty
                    : reader.GetString(3),

                EventTime = DateTime.Parse(
                    reader.GetString(4)),

                DestinationIp = reader.IsDBNull(5)
                    ? null
                    : reader.GetString(5),

                DestinationPort = reader.IsDBNull(6)
                    ? null
                    : reader.GetInt32(6),

                Protocol = reader.IsDBNull(7)
                    ? null
                    : reader.GetString(7)
            });
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(
            ex,
            "Unable to retrieve network events for {ProcessGuid}.",
            processGuid);
    }

    return events;
}

}