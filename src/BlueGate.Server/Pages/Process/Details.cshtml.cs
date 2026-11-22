
using BlueGate.Common.Models;
using BlueGate.Server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlueGate.Server.Pages.Process;

public class DetailsModel : PageModel
{
    private readonly IBehaviourRepository _behaviourRepository;

    public DetailsModel(
        IBehaviourRepository behaviourRepository)
    {
        _behaviourRepository = behaviourRepository;
    }

    public ProcessContext? Process { get; private set; }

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

        NetworkEvents = _behaviourRepository.GetEventsByProcessGuid(
            processGuid,
            100);

        return Page();
    }
}