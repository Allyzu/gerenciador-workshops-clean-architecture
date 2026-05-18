using GerenciadorWorkshopsMvc.Application.Contracts.Repositories;
using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using GerenciadorWorkshopsMvc.Application.DTOs;
using GerenciadorWorkshopsMvc.Domain;
using Microsoft.Extensions.Logging;

namespace GerenciadorWorkshopsMvc.Application.Services;

public class WorkshopService : IWorkshopService
{
    private readonly IWorkshopRepository _workshopRepository;
    private readonly ILogger<WorkshopService> _logger;

    public WorkshopService(IWorkshopRepository workshopRepository, ILogger<WorkshopService> logger)
    {
        _workshopRepository = workshopRepository;
        _logger = logger;
    }

    public async Task<ResponseModel<WorkshopDto>> CriarWorkshop(WorkshopCreateDto workshop)
    {
        var resposta = new ResponseModel<WorkshopDto>();

        try
        {
            var novoWorkshop = new WorkshopModels
            {
                Nome = workshop.Nome,
                DataRealizacao = workshop.DataRealizacao,
                Descricao = workshop.Descricao
            };

            await _workshopRepository.AddAsync(novoWorkshop);
            await _workshopRepository.SaveChangesAsync();

            resposta.Dados = new WorkshopDto
            {
                Id = novoWorkshop.Id,
                Nome = novoWorkshop.Nome,
                DataRealizacao = novoWorkshop.DataRealizacao,
                Descricao = novoWorkshop.Descricao
            };
            resposta.Mensagem = "Workshop criado com sucesso.";
            resposta.Sucesso = true;
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar workshop");
            resposta.Mensagem = "Erro ao criar workshop.";
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<WorkshopDto>>> ListarWorkshops(string? nome, DateTime? data, int page, int pageSize)
    {
        var resposta = new ResponseModel<List<WorkshopDto>> { Page = page, PageSize = pageSize };

        try
        {
            resposta.Total = await _workshopRepository.CountAsync(nome, data);
            var workshops = await _workshopRepository.ListAsync(nome, data, page, pageSize);

            resposta.Dados = workshops.Select(w => new WorkshopDto
            {
                Id = w.Id,
                Nome = w.Nome,
                DataRealizacao = w.DataRealizacao,
                Descricao = w.Descricao
            }).ToList();

            resposta.Mensagem = "Workshops listados com sucesso.";
            resposta.Sucesso = true;
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar workshops");
            resposta.Mensagem = "Erro ao listar workshops.";
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            return resposta;
        }
    }

    public async Task<ResponseModel<WorkshopDetailDto>> GetWorkshopById(int id)
    {
        var resposta = new ResponseModel<WorkshopDetailDto>();

        try
        {
            var workshop = await _workshopRepository.GetByIdWithColaboradoresAsync(id);
            if (workshop == null)
            {
                resposta.Mensagem = "Workshop nao encontrado.";
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                return resposta;
            }

            resposta.Dados = new WorkshopDetailDto
            {
                Id = workshop.Id,
                Nome = workshop.Nome,
                DataRealizacao = workshop.DataRealizacao,
                Descricao = workshop.Descricao,
                Colaboradores = workshop.Colaboradores
                    .Select(c => new ColaboradorDto { Id = c.Id, Nome = c.Nome })
                    .OrderBy(c => c.Nome)
                    .ToList()
            };

            resposta.Mensagem = "Workshop encontrado.";
            resposta.Sucesso = true;
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar workshop {WorkshopId}", id);
            resposta.Mensagem = "Erro ao buscar workshop.";
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            return resposta;
        }
    }

    public async Task<ResponseModel<WorkshopComColaboradoresDto>> GetWorkshopColaboradores(int workshopId)
    {
        var resposta = new ResponseModel<WorkshopComColaboradoresDto>();

        try
        {
            var workshop = await _workshopRepository.GetByIdWithColaboradoresAsync(workshopId);
            if (workshop == null)
            {
                resposta.Mensagem = "Workshop nao encontrado.";
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                return resposta;
            }

            resposta.Dados = new WorkshopComColaboradoresDto
            {
                Workshop = workshop.Nome,
                Data = workshop.DataRealizacao,
                Colaboradores = workshop.Colaboradores
                    .Select(c => new ColaboradorDto { Id = c.Id, Nome = c.Nome })
                    .OrderBy(c => c.Nome)
                    .ToList()
            };

            resposta.Mensagem = "Colaboradores listados com sucesso.";
            resposta.Sucesso = true;
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar colaboradores do workshop {WorkshopId}", workshopId);
            resposta.Mensagem = "Erro ao buscar colaboradores.";
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            return resposta;
        }
    }
}
