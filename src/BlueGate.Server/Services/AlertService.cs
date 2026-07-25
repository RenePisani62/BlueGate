using BlueGate.Common.Models;
using BlueGate.Server.Services.Interfaces;

namespace BlueGate.Server.Services;

public sealed class AlertService : IAlertService
{
    private readonly IAlertRepository _alertRepository;

    public AlertService(IAlertRepository alertRepository)
    {
        _alertRepository = alertRepository;
    }

    public int GetAlertCount()
    {
        return _alertRepository.GetAlertCount();
    }

    public AlertSummary? GetLatestAlert()
    {
        return _alertRepository.GetLatestAlert();
    }

    public AlertSummary? GetAlertById(string id)
    {
        return _alertRepository.GetAlertById(id);
    }
}