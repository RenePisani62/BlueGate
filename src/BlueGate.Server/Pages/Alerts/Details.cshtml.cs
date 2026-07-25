using BlueGate.Common.Models;
using BlueGate.Server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlueGate.Server.Pages.Alerts;

public class DetailsModel : PageModel
{
    private readonly IAlertService _alertService;

    public DetailsModel(IAlertService alertService)
    {
        _alertService = alertService;
    }

    public AlertSummary? Alert { get; private set; }

    public IActionResult OnGet(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        Alert = _alertService.GetAlertById(id);

        if (Alert is null)
        {
            return NotFound();
        }

        return Page();
    }
}