using GerenciadorWorkshopsMvc.Application.DTOs;
using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorWorkshopsMvc.Controllers;

[Authorize]
public class ColaboradoresController : Controller
{
    private readonly IColaboradorService _colaboradorService;
    private readonly IWorkshopService _workshopService;

    public ColaboradoresController(IColaboradorService colaboradorService, IWorkshopService workshopService)
    {
        _colaboradorService = colaboradorService;
        _workshopService = workshopService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is 10 or 20 or 30 or 50 ? pageSize : 10;

        var resposta = await _colaboradorService.GetTodosColaboradores(page, pageSize);
        ViewBag.PageSize = pageSize;
        return View(resposta);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var workshops = await _workshopService.ListarWorkshops(null, null, 1, 200);
        ViewBag.Workshops = workshops.Dados ?? [];
        return View(new ColaboradorCreateDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ColaboradorCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            var workshops = await _workshopService.ListarWorkshops(null, null, 1, 200);
            ViewBag.Workshops = workshops.Dados ?? [];
            return View(model);
        }

        var resposta = await _colaboradorService.CriarColaborador(model);
        if (!resposta.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resposta.Mensagem);
            var workshops = await _workshopService.ListarWorkshops(null, null, 1, 200);
            ViewBag.Workshops = workshops.Dados ?? [];
            return View(model);
        }

        TempData["Success"] = resposta.Mensagem;
        return RedirectToAction(nameof(Index));
    }
}


