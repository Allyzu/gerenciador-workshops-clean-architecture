using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorWorkshopsMvc.Controllers;

[Authorize]
public class AtasController : Controller
{
    private readonly IAtaService _ataService;
    private readonly IWorkshopService _workshopService;

    public AtasController(IAtaService ataService, IWorkshopService workshopService)
    {
        _ataService = ataService;
        _workshopService = workshopService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is 10 or 20 or 30 or 50 ? pageSize : 10;

        var resposta = await _ataService.GetAtas(page, pageSize);
        var workshops = await _workshopService.ListarWorkshops(null, null, 1, 200);
        ViewBag.Workshops = workshops.Dados ?? [];
        ViewBag.PageSize = pageSize;
        return View(resposta);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int workshopId)
    {
        var resposta = await _ataService.CriarAtaAutomaticamente(workshopId);
        TempData[resposta.Sucesso ? "Success" : "Error"] = resposta.Mensagem;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var resposta = await _ataService.GetAtaById(id);
        if (!resposta.Sucesso || resposta.Dados is null)
        {
            TempData["Error"] = resposta.Mensagem;
            return RedirectToAction(nameof(Index));
        }

        return View(resposta.Dados);
    }
}


