using BlueGate.Common.Models;
using BlueGate.Server.Services;
using BlueGate.Server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlueGate.Server.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IHealthStatusProvider _healthStatusProvider;
    private readonly IBehaviourRepository _behaviourRepository;

    public IndexModel(
        ILogger<IndexModel> logger,
        IHealthStatusProvider healthStatusProvider,
        IBehaviourRepository behaviourRepository)
    {
        _logger = logger;
        _healthStatusProvider = healthStatusProvider;
        _behaviourRepository = behaviourRepository;
    }

    public HealthStatus? Health { get; private set; }

    public IReadOnlyList<ProcessContext> Processes
    {
        get;
        private set;
    } = Array.Empty<ProcessContext>();

    public int? Pid { get; private set; }

public IReadOnlyList<ProcessContext> VisibleProcesses
{
    get;
    private set;
} = Array.Empty<ProcessContext>();

   public void OnGet(int? pid)
{
    Pid = pid;

    Health = _healthStatusProvider.GetStatus();

    Processes = _behaviourRepository.GetAll();

    VisibleProcesses = Processes
        .Where(process =>
            !Pid.HasValue ||
            process.ProcessId == Pid.Value)
        .Take(20)
        .ToList();
}
}