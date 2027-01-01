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
public ProcessCreationDetails? GetProcessCreationByProcessGuid(
    string processGuid)
{
    if (string.IsNullOrWhiteSpace(processGuid))
    {
        return null;
    }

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
            EventTime,
            ProcessGuid,
            ProcessId,
            ProcessName,
            Image,
            CommandLine,
            CurrentDirectory,
            User,
            IntegrityLevel,
            Hashes,
            ParentProcessGuid,
            ParentProcessId,
            ParentImage,
            ParentCommandLine,
            ParentUser
        FROM ProcessCreationEvents
        WHERE ProcessGuid = $processGuid
        ORDER BY EventRecordId DESC
        LIMIT 1;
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

    return new ProcessCreationDetails
    {
        EventRecordId = reader.GetInt64(0),

        EventTime = DateTimeOffset.Parse(
            reader.GetString(1),
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.AssumeUniversal)
            .ToUniversalTime(),

        ProcessGuid = reader.GetString(2),

        ProcessId = reader.IsDBNull(3)
            ? null
            : reader.GetInt32(3),

        ProcessName = reader.GetString(4),

        Image = reader.IsDBNull(5)
            ? null
            : reader.GetString(5),

        CommandLine = reader.IsDBNull(6)
            ? null
            : reader.GetString(6),

        CurrentDirectory = reader.IsDBNull(7)
            ? null
            : reader.GetString(7),

        User = reader.IsDBNull(8)
            ? null
            : reader.GetString(8),

        IntegrityLevel = reader.IsDBNull(9)
            ? null
            : reader.GetString(9),

        Hashes = reader.IsDBNull(10)
            ? null
            : reader.GetString(10),

        ParentProcessGuid = reader.IsDBNull(11)
            ? null
            : reader.GetString(11),

        ParentProcessId = reader.IsDBNull(12)
            ? null
            : reader.GetInt32(12),

        ParentImage = reader.IsDBNull(13)
            ? null
            : reader.GetString(13),

        ParentCommandLine = reader.IsDBNull(14)
            ? null
            : reader.GetString(14),

        ParentUser = reader.IsDBNull(15)
            ? null
            : reader.GetString(15)
    };
}

}