using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using GerenciadorWorkshopsMvc.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorWorkshopsMvc.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;

    public HomeController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        var stats = await _dashboardService.GetStatsAsync();
        var model = new DashboardViewModel
        {
            TotalWorkshops = stats.TotalWorkshops,
            TotalColaboradores = stats.TotalColaboradores,
            TotalAtas = stats.TotalAtas,
            WorkshopsHoje = stats.WorkshopsHoje
        };

        return View(model);
    }
}
