using BlueGate.Common.Models;
using Microsoft.Data.Sqlite;
using System.Text.Json;
using BlueGate.Agent.Readers;
using BlueGate.Agent.Models;

namespace BlueGate.Agent.Data;

public class BehaviourRepository
{
    private readonly string _databasePath;

    public BehaviourRepository(string databasePath)
    {
        _databasePath = databasePath;
    }

    public void Initialise()
    {
        using var connection =
            new SqliteConnection($"Data Source={_databasePath}");

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText =
        """
        CREATE TABLE IF NOT EXISTS Behaviour
        (
            ProcessGuid TEXT PRIMARY KEY,
            ProcessId INTEGER,
            ProcessName TEXT,
            NetworkEventCount INTEGER,
            Confidence INTEGER,
            ConfidenceReasons TEXT,
            FirstSeen TEXT,
            LastSeen TEXT
        );
        """;

        using var eventCommand = connection.CreateCommand();

eventCommand.CommandText =
"""
CREATE TABLE IF NOT EXISTS BehaviourEvents
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,

    EventRecordId INTEGER NOT NULL,

    ProcessGuid TEXT NOT NULL,

    ProcessId INTEGER,

    ProcessName TEXT,

    EventTime TEXT NOT NULL,

    DestinationIp TEXT,

    DestinationPort TEXT,

    Protocol TEXT
);
""";

eventCommand.ExecuteNonQuery();

command.ExecuteNonQuery();

using var indexCommand = connection.CreateCommand();

indexCommand.CommandText =
"""
CREATE UNIQUE INDEX IF NOT EXISTS
    UX_BehaviourEvents_EventRecordId
ON BehaviourEvents (EventRecordId);
""";

indexCommand.ExecuteNonQuery();
        using var schemaCommand = connection.CreateCommand();

schemaCommand.CommandText =
"""
PRAGMA table_info(Behaviour);
""";

using var reader = schemaCommand.ExecuteReader();

var hasConfidenceReasons = false;

while (reader.Read())
{
    var columnName = reader.GetString(1);

    if (columnName.Equals(
        "ConfidenceReasons",
        StringComparison.OrdinalIgnoreCase))
    {
        hasConfidenceReasons = true;
        break;
    }
}

reader.Close();

if (!hasConfidenceReasons)
{
    using var alterCommand = connection.CreateCommand();

    alterCommand.CommandText =
    """
    ALTER TABLE Behaviour
    ADD COLUMN ConfidenceReasons TEXT;
    """;

            alterCommand.ExecuteNonQuery();
        }
    }

   public bool Save(ProcessContext context)
{
    ArgumentNullException.ThrowIfNull(context);

    using var connection =
        new SqliteConnection($"Data Source={_databasePath}");

    connection.Open();

    return Save(context, connection, null);
}

public bool Save(
    ProcessContext context,
    SqliteConnection connection,
    SqliteTransaction? transaction)
{
    ArgumentNullException.ThrowIfNull(context);

    try
    {
        using var command = connection.CreateCommand();

        command.Transaction = transaction;

            command.CommandText =
            """
            INSERT INTO Behaviour
            (
                ProcessGuid,
                ProcessId,
                ProcessName,
                NetworkEventCount,
                Confidence,
                ConfidenceReasons,
                FirstSeen,
                LastSeen
            )
            VALUES
            (
                $processGuid,
                $processId,
                $processName,
                $networkEventCount,
                $confidence,
                $confidenceReasons,
                $firstSeen,
                $lastSeen
            )
            ON CONFLICT(ProcessGuid)
            DO UPDATE SET
                ProcessId = excluded.ProcessId,
                ProcessName = excluded.ProcessName,
                NetworkEventCount = excluded.NetworkEventCount,
                Confidence = excluded.Confidence,
                ConfidenceReasons = excluded.ConfidenceReasons,
                FirstSeen = excluded.FirstSeen,
                LastSeen = excluded.LastSeen;
            """;

            command.Parameters.AddWithValue(
                "$processGuid",
                context.ProcessGuid);

            command.Parameters.AddWithValue(
                "$processId",
                context.ProcessId is null
                    ? DBNull.Value
                    : context.ProcessId.Value);

            command.Parameters.AddWithValue(
                "$processName",
                context.ProcessName);

            command.Parameters.AddWithValue(
                "$networkEventCount",
                context.NetworkEventCount);

            command.Parameters.AddWithValue(
                "$confidence",
                context.Confidence);

            command.Parameters.AddWithValue(
                "$confidenceReasons",
                JsonSerializer.Serialize(
                context.ConfidenceReasons));

            command.Parameters.AddWithValue(
                "$firstSeen",
                context.StartTime.ToString("O"));

            command.Parameters.AddWithValue(
                "$lastSeen",
                context.LastSeen.ToString("O"));

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Unable to save behaviour for " +
                $"{context.ProcessGuid}: {ex.Message}");

            return false;
        }
    }

   public void SaveEvent(SysmonNetworkEvent networkEvent)
{
    using var connection =
        new SqliteConnection($"Data Source={_databasePath}");

    connection.Open();

    SaveEvent(networkEvent, connection, null);
}

public bool SaveEvent(
    SysmonNetworkEvent networkEvent,
    SqliteConnection connection,
    SqliteTransaction? transaction)
{
    using var command = connection.CreateCommand();

    command.Transaction = transaction;

    command.CommandText =
    """
    INSERT INTO BehaviourEvents
    (
        EventRecordId,
        ProcessGuid,
        ProcessId,
        ProcessName,
        EventTime,
        DestinationIp,
        DestinationPort,
        Protocol
    )
    VALUES
    (
        $eventRecordId,
        $processGuid,
        $processId,
        $processName,
        $eventTime,
        $destinationIp,
        $destinationPort,
           $protocol
)
ON CONFLICT(EventRecordId) DO NOTHING;
""";

    command.Parameters.AddWithValue(
        "$eventRecordId",
        networkEvent.EventRecordId);

    command.Parameters.AddWithValue(
        "$processGuid",
        networkEvent.ProcessGuid);

    command.Parameters.AddWithValue(
    "$processId",
    (object?)networkEvent.ProcessId
        ?? DBNull.Value);

    command.Parameters.AddWithValue(
    "$processName",
    (object?)networkEvent.ProcessName
        ?? DBNull.Value);

    command.Parameters.AddWithValue(
        "$eventTime",
        networkEvent.TimeCreated.ToString("O"));

   command.Parameters.AddWithValue(
    "$destinationIp",
    (object?)networkEvent.DestinationIp
        ?? DBNull.Value);

    command.Parameters.AddWithValue(
    "$destinationPort",
    (object?)networkEvent.DestinationPort
        ?? DBNull.Value);

   command.Parameters.AddWithValue(
    "$protocol",
    (object?)networkEvent.Protocol
        ?? DBNull.Value);

    return command.ExecuteNonQuery() > 0;
}
public ProcessContext? GetByProcessGuid(string processGuid)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(processGuid);

    using var connection =
        new SqliteConnection($"Data Source={_databasePath}");

    connection.Open();

    return GetByProcessGuid(processGuid, connection, null);
}

public ProcessContext? GetByProcessGuid(
    string processGuid,
    SqliteConnection connection,
    SqliteTransaction? transaction)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(processGuid);

    using var command = connection.CreateCommand();

    command.Transaction = transaction;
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

    using var reader = command.ExecuteReader();

    if (!reader.Read())
    {
        return null;
    }

    var context = new ProcessContext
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

        StartTime = DateTime.Parse(
            reader.GetString(6),
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.RoundtripKind),

        LastSeen = DateTime.Parse(
            reader.GetString(7),
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.RoundtripKind)
    };

    if (!reader.IsDBNull(5))
    {
        var reasons = JsonSerializer.Deserialize<List<string>>(
            reader.GetString(5));

        if (reasons is not null)
        {
            foreach (var reason in reasons)
            {
                context.ConfidenceReasons.Add(reason);
            }
        }
    }

    return context;
}
    public List<ProcessContext> GetAll()
{
    var processes = new List<ProcessContext>();

    try
    {
        using var connection =
            new SqliteConnection($"Data Source={_databasePath}");

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText =
        """
        SELECT
            ProcessGuid,
            ProcessId,
            ProcessName,
            NetworkEventCount,
            Confidence,
            FirstSeen,
            LastSeen
        FROM Behaviour
        ORDER BY LastSeen DESC;
        """;

        using var reader = command.ExecuteReader();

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

                StartTime = DateTime.Parse(
                    reader.GetString(5)),

                LastSeen = DateTime.Parse(
                    reader.GetString(6))
            });
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Unable to retrieve behavioural state: {ex.Message}");
    }

    return processes;
}
}