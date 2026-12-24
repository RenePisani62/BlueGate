using Microsoft.Data.Sqlite;
using BlueGate.Agent.Models;

namespace BlueGate.Agent.Data;

public class ProcessCreationRepository
{
    private readonly string _databasePath;

    public ProcessCreationRepository(string databasePath)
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
        CREATE TABLE IF NOT EXISTS ProcessCreationEvents
        (
            EventRecordId INTEGER PRIMARY KEY,
            EventTime TEXT NOT NULL,

            ProcessGuid TEXT NOT NULL,
            ProcessId INTEGER,
            ProcessName TEXT NOT NULL,
            Image TEXT,

            FileVersion TEXT,
            Description TEXT,
            Product TEXT,
            Company TEXT,
            OriginalFileName TEXT,

            CommandLine TEXT,
            CurrentDirectory TEXT,
            User TEXT,

            LogonGuid TEXT,
            LogonId TEXT,
            TerminalSessionId INTEGER,

            IntegrityLevel TEXT,
            Hashes TEXT,

            ParentProcessGuid TEXT,
            ParentProcessId INTEGER,
            ParentImage TEXT,
            ParentCommandLine TEXT,
            ParentUser TEXT
        );

        CREATE INDEX IF NOT EXISTS
            IX_ProcessCreationEvents_ProcessGuid
        ON ProcessCreationEvents (ProcessGuid);

        CREATE INDEX IF NOT EXISTS
            IX_ProcessCreationEvents_ParentProcessGuid
        ON ProcessCreationEvents (ParentProcessGuid);
        """;

                command.ExecuteNonQuery();
    }

    public bool SaveEvent(
        SysmonProcessCreationEvent processEvent,
        SqliteConnection connection,
        SqliteTransaction? transaction)
    {
        ArgumentNullException.ThrowIfNull(processEvent);

        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText =
        """
        INSERT INTO ProcessCreationEvents
        (
            EventRecordId,
            EventTime,
            ProcessGuid,
            ProcessId,
            ProcessName,
            Image,
            FileVersion,
            Description,
            Product,
            Company,
            OriginalFileName,
            CommandLine,
            CurrentDirectory,
            User,
            LogonGuid,
            LogonId,
            TerminalSessionId,
            IntegrityLevel,
            Hashes,
            ParentProcessGuid,
            ParentProcessId,
            ParentImage,
            ParentCommandLine,
            ParentUser
        )
        VALUES
        (
            $eventRecordId,
            $eventTime,
            $processGuid,
            $processId,
            $processName,
            $image,
            $fileVersion,
            $description,
            $product,
            $company,
            $originalFileName,
            $commandLine,
            $currentDirectory,
            $user,
            $logonGuid,
            $logonId,
            $terminalSessionId,
            $integrityLevel,
            $hashes,
            $parentProcessGuid,
            $parentProcessId,
            $parentImage,
            $parentCommandLine,
            $parentUser
        )
        ON CONFLICT(EventRecordId) DO NOTHING;
        """;

        command.Parameters.AddWithValue(
            "$eventRecordId",
            processEvent.EventRecordId);

        command.Parameters.AddWithValue(
            "$eventTime",
            processEvent.TimeCreated.ToUniversalTime().ToString("O"));

        command.Parameters.AddWithValue(
            "$processGuid",
            processEvent.ProcessGuid);

        command.Parameters.AddWithValue(
            "$processId",
            (object?)processEvent.ProcessId ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$processName",
            processEvent.ProcessName);

        command.Parameters.AddWithValue(
            "$image",
            (object?)processEvent.Image ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$fileVersion",
            (object?)processEvent.FileVersion ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$description",
            (object?)processEvent.Description ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$product",
            (object?)processEvent.Product ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$company",
            (object?)processEvent.Company ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$originalFileName",
            (object?)processEvent.OriginalFileName ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$commandLine",
            (object?)processEvent.CommandLine ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$currentDirectory",
            (object?)processEvent.CurrentDirectory ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$user",
            (object?)processEvent.User ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$logonGuid",
            (object?)processEvent.LogonGuid ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$logonId",
            (object?)processEvent.LogonId ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$terminalSessionId",
            (object?)processEvent.TerminalSessionId ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$integrityLevel",
            (object?)processEvent.IntegrityLevel ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$hashes",
            (object?)processEvent.Hashes ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$parentProcessGuid",
            (object?)processEvent.ParentProcessGuid ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$parentProcessId",
            (object?)processEvent.ParentProcessId ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$parentImage",
            (object?)processEvent.ParentImage ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$parentCommandLine",
            (object?)processEvent.ParentCommandLine ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$parentUser",
            (object?)processEvent.ParentUser ?? DBNull.Value);

        return command.ExecuteNonQuery() > 0;
    }
}