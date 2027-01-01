using BlueGate.Common.Models;
using BlueGate.Server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlueGate.Server.Pages.Process;

public class DetailsModel : PageModel
{
    private readonly IBehaviourRepository _behaviourRepository;
    private readonly ILogger<DetailsModel> _logger;

    public DetailsModel(
        IBehaviourRepository behaviourRepository,
        ILogger<DetailsModel> logger)
    {
        _behaviourRepository = behaviourRepository;
        _logger = logger;
    }

    public ProcessContext? Process { get; private set; }

    public ProcessCreationDetails? ProcessCreation
        { get; private set; }

    public bool ProcessCreationReadFailed
        { get; private set; }

    public IReadOnlyList<BehaviourNetworkEvent> NetworkEvents
        { get; private set; } = new List<BehaviourNetworkEvent>();

    public IActionResult OnGet(string processGuid)
    {
        if (string.IsNullOrWhiteSpace(processGuid))
        {
            return BadRequest();
        }

        Process = _behaviourRepository.GetByProcessGuid(
            processGuid);

        if (Process is null)
        {
            return NotFound();
        }

        try
        {
            ProcessCreation =
                _behaviourRepository.GetProcessCreationByProcessGuid(
                    processGuid);
        }
        catch (Exception ex)
        {
            ProcessCreationReadFailed = true;

            _logger.LogError(
                ex,
                "Unable to retrieve process creation details for {ProcessGuid}.",
                processGuid);
        }

        NetworkEvents = _behaviourRepository.GetEventsByProcessGuid(
            processGuid,
            100);

        return Page();
    }
}