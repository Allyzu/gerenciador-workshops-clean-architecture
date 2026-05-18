using GerenciadorWorkshopsMvc.Application.Contracts.Repositories;
using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using GerenciadorWorkshopsMvc.Application.DTOs;
using GerenciadorWorkshopsMvc.Domain;
using Microsoft.Extensions.Logging;

namespace GerenciadorWorkshopsMvc.Application.Services;

public class AtaService : IAtaService
{
    private readonly IAtaRepository _ataRepository;
    private readonly IWorkshopRepository _workshopRepository;
    private readonly IColaboradorRepository _colaboradorRepository;
    private readonly ILogger<AtaService> _logger;

    public AtaService(
        IAtaRepository ataRepository,
        IWorkshopRepository workshopRepository,
        IColaboradorRepository colaboradorRepository,
        ILogger<AtaService> logger)
    {
        _ataRepository = ataRepository;
        _workshopRepository = workshopRepository;
        _colaboradorRepository = colaboradorRepository;
        _logger = logger;
    }

    public async Task<ResponseModel<AtaDto>> CriarAtaAutomaticamente(int workshopId)
    {
        var resposta = new ResponseModel<AtaDto>();

        try
        {
            var ataExistente = await _ataRepository.GetByWorkshopIdAsync(workshopId);
            if (ataExistente != null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.Conflict;
                resposta.Mensagem = "Ja existe uma ata criada para este workshop.";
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

            var novaAta = new AtaModels
            {
                WorkshopId = workshop.Id,
                Workshop = workshop,
                ColaboradoresList = workshop.Colaboradores.ToList()
            };

            await _ataRepository.AddAsync(novaAta);
            await _ataRepository.SaveChangesAsync();

            resposta.Sucesso = true;
            resposta.Mensagem = "Ata criada com sucesso.";
            resposta.Dados = MapAtaDto(novaAta);
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar ata");
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            resposta.Mensagem = "Erro ao criar ata.";
            return resposta;
        }
    }

    public async Task<ResponseModel<List<AtaDto>>> GetAtas(int page, int pageSize)
    {
        var resposta = new ResponseModel<List<AtaDto>> { Page = page, PageSize = pageSize };

        try
        {
            resposta.Total = await _ataRepository.CountAsync();
            var atas = await _ataRepository.ListAsync(page, pageSize);
            var atasDto = atas.Select(MapAtaDto).ToList();

            resposta.Dados = atasDto;
            resposta.Mensagem = atasDto.Count == 0 ? "Nenhuma ata criada." : "Atas listadas com sucesso.";
            resposta.Sucesso = true;
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar atas");
            resposta.Mensagem = "Erro ao listar atas.";
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            return resposta;
        }
    }

    public async Task<ResponseModel<AtaDto>> AdicionarColaborador(int ataId, int colaboradorId)
    {
        var resposta = new ResponseModel<AtaDto>();

        try
        {
            var ata = await _ataRepository.GetByIdAsync(ataId);
            if (ata == null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                resposta.Mensagem = "Ata nao encontrada.";
                return resposta;
            }

            var colaborador = await _colaboradorRepository.GetByIdAsync(colaboradorId);
            if (colaborador == null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                resposta.Mensagem = "Colaborador nao encontrado.";
                return resposta;
            }

            if (!ata.ColaboradoresList.Any(c => c.Id == colaboradorId))
            {
                ata.ColaboradoresList.Add(colaborador);
                await _ataRepository.SaveChangesAsync();
            }

            resposta.Sucesso = true;
            resposta.Mensagem = "Colaborador adicionado com sucesso.";
            resposta.Dados = MapAtaDto(ata);
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao adicionar colaborador a ata {AtaId}", ataId);
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            resposta.Mensagem = "Erro ao adicionar colaborador.";
            return resposta;
        }
    }

    public async Task<ResponseModel<AtaDto>> RemoverColaborador(int ataId, int colaboradorId)
    {
        var resposta = new ResponseModel<AtaDto>();

        try
        {
            var ata = await _ataRepository.GetByIdAsync(ataId);
            if (ata == null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                resposta.Mensagem = "Ata nao encontrada.";
                return resposta;
            }

            var colaborador = ata.ColaboradoresList.FirstOrDefault(c => c.Id == colaboradorId);
            if (colaborador == null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                resposta.Mensagem = "Colaborador nao encontrado na ata.";
                return resposta;
            }

            ata.ColaboradoresList.Remove(colaborador);
            await _ataRepository.SaveChangesAsync();

            resposta.Sucesso = true;
            resposta.Mensagem = "Colaborador removido com sucesso.";
            resposta.Dados = MapAtaDto(ata);
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao remover colaborador da ata {AtaId}", ataId);
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            resposta.Mensagem = "Erro ao remover colaborador.";
            return resposta;
        }
    }

    public async Task<ResponseModel<AtaDto>> GetAtaById(int ataId)
    {
        var resposta = new ResponseModel<AtaDto>();

        try
        {
            var ata = await _ataRepository.GetByIdReadOnlyAsync(ataId);
            if (ata == null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                resposta.Mensagem = "Ata nao encontrada.";
                return resposta;
            }

            resposta.Sucesso = true;
            resposta.Mensagem = "Ata encontrada com sucesso.";
            resposta.Dados = MapAtaDto(ata);
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar ata {AtaId}", ataId);
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            resposta.Mensagem = "Erro ao buscar ata.";
            return resposta;
        }
    }

    public async Task<ResponseModel<AtaDto>> GetAtaByWorkshopId(int workshopId)
    {
        var resposta = new ResponseModel<AtaDto>();

        try
        {
            var ata = await _ataRepository.GetByWorkshopIdReadOnlyAsync(workshopId);
            if (ata == null)
            {
                resposta.Sucesso = false;
                resposta.ErrorType = ErrorType.NotFound;
                resposta.Mensagem = "Ata nao encontrada para este workshop.";
                return resposta;
            }

            resposta.Sucesso = true;
            resposta.Mensagem = "Ata encontrada com sucesso.";
            resposta.Dados = MapAtaDto(ata);
            return resposta;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar ata do workshop {WorkshopId}", workshopId);
            resposta.Sucesso = false;
            resposta.ErrorType = ErrorType.Unexpected;
            resposta.Mensagem = "Erro ao buscar ata.";
            return resposta;
        }
    }

    private static AtaDto MapAtaDto(AtaModels ata) =>
        new()
        {
            Id = ata.Id,
            WorkshopNome = ata.Workshop.Nome,
            WorkshopData = ata.Workshop.DataRealizacao,
            Colaboradores = ata.ColaboradoresList
                .Select(c => new ColaboradorDto { Id = c.Id, Nome = c.Nome })
                .OrderBy(c => c.Nome)
                .ToList()
        };
}
