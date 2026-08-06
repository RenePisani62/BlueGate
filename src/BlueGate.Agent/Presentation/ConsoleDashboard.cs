using BlueGate.Agent.Models;
namespace BlueGate.Agent.Presentation;
using BlueGate.Common.Models;

public class ConsoleDashboard
{
    public void DisplayCycle(AgentCycleResult result)
    {
        Console.Clear();
        Console.WriteLine("====================================================");
        Console.WriteLine("             BlueGate Security Monitor");
        Console.WriteLine("====================================================");
        Console.WriteLine();
        // Console.WriteLine("Status              : Monitoring");
        
        WriteValue(
            "Status",
            result.Health.MonitoringActive
                ? "Monitoring"
                : "Stopped",
            result.Health.MonitoringActive
                 ? ConsoleColor.Green
                    : ConsoleColor.Red);
        
        // Console.WriteLine(
        //     $"Database            : " +
        //    $"{(result.DatabaseAvailable ? "Connected" : "Unavailable")}");
        
        WriteValue(
             "Database",
                 result.DatabaseAvailable
                ? "Connected"
                : "Unavailable",
                    result.DatabaseAvailable
            ? ConsoleColor.Green
            : ConsoleColor.Red);

             WriteValue(
                 "Sysmon",
                 result.Health.SysmonAvailable
                     ? "Available"
                     : "Unavailable",
                 result.Health.SysmonAvailable
                     ? ConsoleColor.Green
                     : ConsoleColor.Red);    
        
        // Console.WriteLine($"Checkpoint          : {result.Checkpoint}");
        
        WriteValue(
            "Checkpoint",
                result.Checkpoint.ToString(),
        ConsoleColor.Cyan);


        WriteValue(
            "Last Error",
                result.Health.LastError,
                 result.Health.LastError == "None"
                ? ConsoleColor.Green
                 : ConsoleColor.Red);

        // Console.WriteLine($"Events Read         : {result.EventsRead}");
        
        WriteValue(
         "Events Read",
            result.EventsRead.ToString(),
         ConsoleColor.Cyan);
        
        // Console.WriteLine($"Alerts Generated    : {result.AlertsGenerated}");
        
        WriteValue(
            "Alerts Generated",
                result.AlertsGenerated.ToString(),
                result.AlertsGenerated == 0
            ? ConsoleColor.Green
            : ConsoleColor.Yellow);
        
        // Console.WriteLine($"Alerts Saved        : {result.AlertsSaved}");
        
        WriteValue(
            "Alerts Saved",
                result.AlertsSaved.ToString(),
                result.AlertsSaved == 0
            ? ConsoleColor.Green
            : ConsoleColor.Yellow);

        WriteValue(
            "Running Time",
             FormatUptime(result.Uptime),
              ConsoleColor.Cyan);
        
        Console.WriteLine(
            $"Cycle Duration      : {result.Duration.TotalMilliseconds:F0} ms");
        Console.WriteLine(
    $"Last Updated        : {result.CompletedAt:yyyy-MM-dd HH:mm:ss}");
        
        WriteValue(
            "Last Successful Poll",
            result.LastSuccessfulPoll
            .ToString("yyyy-MM-dd HH:mm:ss"),
         ConsoleColor.Green);
        
        Console.WriteLine("Next Poll           : 5 seconds");
        Console.WriteLine();
        Console.WriteLine("====================================================");
        Console.WriteLine();
    }
public void DisplayBehaviour(IEnumerable<ProcessContext> processes)
{
    var trackedProcesses = processes
        .OrderByDescending(process => process.LastSeen)
        .ToList();

    var displayedAt = DateTime.Now;

    Console.WriteLine(
        "================ Behaviour Engine ================");

    Console.WriteLine();

    Console.WriteLine(
        $"Current Time       : {DateTime.Now:HH:mm:ss}");

    Console.WriteLine(
        $"Processes Tracked  : {trackedProcesses.Count}");

    if (trackedProcesses.Count == 0)
    {
        Console.WriteLine(
            "No processes are currently being tracked.");

        Console.WriteLine();

        return;
    }

    Console.WriteLine(
        $"Newest Activity    : " +
        $"{trackedProcesses.First().LastSeen:HH:mm:ss}");

    Console.WriteLine(
        $"Oldest Activity    : " +
        $"{trackedProcesses.Last().LastSeen:HH:mm:ss}");

    Console.WriteLine(
        "Displaying         : 10 most recently active processes");

    Console.WriteLine();
    Console.WriteLine(
        "----------------------------------------------------");

    foreach (var process in trackedProcesses.Take(10))
    {
        var displayName = Path.GetFileName(process.ProcessName);

        Console.WriteLine(
            string.IsNullOrWhiteSpace(displayName)
                ? process.ProcessName
                : displayName);

        Console.WriteLine(
            "-----------------------------------------");

        Console.WriteLine(
            $"Process GUID   : {process.ProcessGuid}");

        Console.WriteLine(
            $"Process ID     : {process.ProcessId}");

        Console.WriteLine(
            $"Network Events : {process.NetworkEventCount}");

       Console.WriteLine(
    $"Confidence     : {process.Confidence}");

if (process.ConfidenceReasons.Count > 0)
{
    Console.WriteLine("Reasons");

    foreach (var reason in process.ConfidenceReasons)
    {
        Console.WriteLine($"  • {reason}");
    }
}
else
{
    Console.WriteLine("Reasons");
    Console.WriteLine("  • None");
}

    Console.WriteLine();

    Console.WriteLine(
        $"Displayed At   : {displayedAt:HH:mm:ss}");

        Console.WriteLine(
            $"First Seen     : {process.StartTime:HH:mm:ss}");

        Console.WriteLine(
            $"Last Seen      : {process.LastSeen:HH:mm:ss}");

        Console.WriteLine();
    }
}    private static void WriteValue(
    string label,
    string value,
    ConsoleColor valueColor)
{
    Console.Write($"{label,-20}: ");

    var originalColor = Console.ForegroundColor;

    Console.ForegroundColor = valueColor;
    Console.WriteLine(value);

    Console.ForegroundColor = originalColor;
}
private static string FormatUptime(TimeSpan uptime)
{
    return
        $"{(int)uptime.TotalDays}d " +
        $"{uptime.Hours:00}h " +
        $"{uptime.Minutes:00}m " +
        $"{uptime.Seconds:00}s";
}
}