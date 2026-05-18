using GerenciadorWorkshopsMvc.Application.DTOs;
using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorWorkshopsMvc.Controllers;

[Authorize]
public class WorkshopsController : Controller
{
    private readonly IWorkshopService _workshopService;
    private readonly IColaboradorService _colaboradorService;

    public WorkshopsController(IWorkshopService workshopService, IColaboradorService colaboradorService)
    {
        _workshopService = workshopService;
        _colaboradorService = colaboradorService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? nome, DateTime? data, int page = 1, int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is 10 or 20 or 30 or 50 ? pageSize : 10;

        var resposta = await _workshopService.ListarWorkshops(nome, data, page, pageSize);
        ViewBag.Nome = nome;
        ViewBag.Data = data?.ToString("yyyy-MM-dd");
        ViewBag.PageSize = pageSize;
        return View(resposta);
    }

    [HttpGet]
    public IActionResult Create() => View(new WorkshopCreateDto { DataRealizacao = DateTime.Today });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WorkshopCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resposta = await _workshopService.CriarWorkshop(model);
        if (!resposta.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resposta.Mensagem);
            return View(model);
        }

        TempData["Success"] = "Workshop criado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var workshop = await _workshopService.GetWorkshopById(id);
        if (!workshop.Sucesso || workshop.Dados is null)
        {
            TempData["Error"] = workshop.Mensagem;
            return RedirectToAction(nameof(Index));
        }

        var colaboradores = await _colaboradorService.GetTodosColaboradores(1, 200);
        ViewBag.ColaboradoresDisponiveis = colaboradores.Dados ?? [];
        return View(workshop.Dados);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarColaborador(int workshopId, int colaboradorId)
    {
        var resposta = await _colaboradorService.AdicionarColaboradorEmWorkshop(colaboradorId, workshopId);
        TempData[resposta.Sucesso ? "Success" : "Error"] = resposta.Mensagem;
        return RedirectToAction(nameof(Details), new { id = workshopId });
    }
}


