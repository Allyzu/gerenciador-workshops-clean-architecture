using GerenciadorWorkshopsMvc.Application.Contracts.Repositories;
using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using GerenciadorWorkshopsMvc.Application.DTOs;
using GerenciadorWorkshopsMvc.Domain;
using Microsoft.Extensions.Logging;

namespace GerenciadorWorkshopsMvc.Application.Services;

public class ColaboradorService : IColaboradorService
{
    private readonly IColaboradorRepository _colaboradorRepository;
    private readonly IWorkshopRepository _workshopRepository;
    private readonly IAtaRepository _ataRepository;
    private readonly ILogger<ColaboradorService> _logger;

    public ColaboradorService(
        IColaboradorRepository colaboradorRepository,
        IWorkshopRepository workshopRepository,
        IAtaRepository ataRepository,
        ILogger<ColaboradorService> logger)
    {
        _colaboradorRepository = colaboradorRepository;
        _workshopRepository = workshopRepository;
        _ataRepository = ataRepository;
        _logger = logger;
    }

    public async Task<ResponseModel<ColaboradorDto>> CriarColaborador(ColaboradorCreateDto colaboradorCreateDto)
    {
        var resposta = new ResponseModel<ColaboradorDto>();

        try
        {
            var novoColaborador = new ColaboradorModels { Nome = colaboradorCreateDto.Nome };

            if (colaboradorCreateDto.WorkshopId.HasValue)
            {
                var workshop = await _workshopRepository.GetByIdAsync(colaboradorCreateDto.WorkshopId.Value);
                if (workshop == null)
                {
                    resposta.Sucesso = false;
                    resposta.ErrorType = ErrorType.NotFound;
                    resposta.Mensagem = "Workshop nao encontrado.";
                    return resposta;
                }

                novoColaborador.Workshops = new List<WorkshopModels> { workshop };
            }

            await _colaboradorRepository.AddAsync(novoColaborador);
            await _colaboradorRepository.SaveChangesAsync();

            resposta.Dados = new ColaboradorDto { Id = novoColaborador.Id, Nome = novoColaborador.Nome };
            resposta.Sucesso = true;
            resposta.Mensagem = "Colaborador criado com sucesso.";
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar colaborador");
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            resposta.Mensagem = "Erro ao criar colaborador.";
            return resposta;
        }
    }

    public async Task<ResponseModel<ColaboradorDto>> AdicionarColaboradorEmWorkshop(int colaboradorId, int workshopId)
    {
        var resposta = new ResponseModel<ColaboradorDto>();

        try
        {
            var colaborador = await _colaboradorRepository.GetByIdWithWorkshopsAsync(colaboradorId);
            if (colaborador == null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                resposta.Mensagem = "Colaborador nao encontrado.";
                return resposta;
            }

            var workshop = await _workshopRepository.GetByIdWithColaboradoresAsync(workshopId);
            if (workshop == null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                resposta.Mensagem = "Workshop nao encontrado.";
                return resposta;
            }

            if (workshop.Colaboradores.Any(c => c.Id == colaborador.Id))
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.Conflict;
                resposta.Mensagem = "Colaborador ja esta neste workshop.";
                return resposta;
            }

            workshop.Colaboradores.Add(colaborador);
            await _workshopRepository.SaveChangesAsync();

            var ata = await _ataRepository.GetByWorkshopIdAsync(workshopId);
            if (ata != null && !ata.ColaboradoresList.Any(c => c.Id == colaborador.Id))
            {
                ata.ColaboradoresList.Add(colaborador);
                await _ataRepository.SaveChangesAsync();
            }

            resposta.Dados = new ColaboradorDto { Id = colaborador.Id, Nome = colaborador.Nome };
            resposta.Sucesso = true;
            resposta.Mensagem = "Colaborador adicionado com sucesso.";
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao adicionar colaborador ao workshop");
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            resposta.Mensagem = "Erro ao adicionar colaborador ao workshop.";
            return resposta;
        }
    }

    public Task<ResponseModel<List<ColaboradorDetailDto>>> GetTodosColaboradores(int page, int pageSize) =>
        GetColaboradoresInterno(false, page, pageSize);

    public Task<ResponseModel<List<ColaboradorDetailDto>>> GetColaboradoresOrdenados(int page, int pageSize) =>
        GetColaboradoresInterno(true, page, pageSize);

    private async Task<ResponseModel<List<ColaboradorDetailDto>>> GetColaboradoresInterno(bool ordenados, int page, int pageSize)
    {
        var resposta = new ResponseModel<List<ColaboradorDetailDto>> { Page = page, PageSize = pageSize };

        try
        {
            resposta.Total = await _colaboradorRepository.CountAsync();
            var colaboradores = await _colaboradorRepository.ListAsync(ordenados, page, pageSize);

            resposta.Dados = colaboradores.Select(c => new ColaboradorDetailDto
            {
                Id = c.Id,
                Nome = c.Nome,
                Workshops = c.Workshops.Select(w => new WorkshopDto
                {
                    Id = w.Id,
                    Nome = w.Nome,
                    DataRealizacao = w.DataRealizacao,
                    Descricao = w.Descricao
                }).ToList()
            }).ToList();

            resposta.Sucesso = true;
            resposta.Mensagem = "Colaboradores listados com sucesso.";
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar colaboradores");
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            resposta.Mensagem = "Erro ao listar colaboradores.";
            return resposta;
        }
    }
}
