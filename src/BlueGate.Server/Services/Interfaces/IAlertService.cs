using BlueGate.Common.Models;

namespace BlueGate.Server.Services.Interfaces;

public interface IAlertService
{
    int GetAlertCount();

    AlertSummary? GetLatestAlert();

    AlertSummary? GetAlertById(string id);
}