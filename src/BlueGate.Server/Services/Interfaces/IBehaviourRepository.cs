using BlueGate.Common.Models;

namespace BlueGate.Server.Services.Interfaces;

public interface IBehaviourRepository
{
    IReadOnlyList<ProcessContext> GetAll();
}