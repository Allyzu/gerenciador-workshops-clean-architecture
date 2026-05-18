using GerenciadorWorkshopsMvc.Application.DTOs;
using GerenciadorWorkshopsMvc.Domain;

namespace GerenciadorWorkshopsMvc.Application.Contracts.Services
{
    public interface IAtaService
    {
        Task<ResponseModel<AtaDto>> CriarAtaAutomaticamente(int workshopId);
        Task<ResponseModel<List<AtaDto>>> GetAtas(int page, int pageSize);
        Task<ResponseModel<AtaDto>> AdicionarColaborador(int ataId, int colaboradorId);
        Task<ResponseModel<AtaDto>> RemoverColaborador(int ataId, int colaboradorId);
        Task<ResponseModel<AtaDto>> GetAtaById(int ataId);
        Task<ResponseModel<AtaDto>> GetAtaByWorkshopId(int workshopId);
    }
}
