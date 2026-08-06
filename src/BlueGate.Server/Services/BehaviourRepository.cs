using BlueGate.Common.Models;
using BlueGate.Server.Services.Interfaces;
using Microsoft.Data.Sqlite;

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

                    StartTime = DateTime.Parse(
                        reader.GetString(5)),

                    LastSeen = DateTime.Parse(
                        reader.GetString(6))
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
}