using BlueGate.Common.Models;

namespace BlueGate.Server.Services.Interfaces;

public interface IBehaviourRepository
{
    IReadOnlyList<ProcessContext> GetAll();

    ProcessContext? GetByProcessGuid(string processGuid);

    IReadOnlyList<BehaviourNetworkEvent> GetEventsByProcessGuid(
        string processGuid,
        int limit = 100);

    ProcessCreationDetails? GetProcessCreationByProcessGuid(
        string processGuid);
}