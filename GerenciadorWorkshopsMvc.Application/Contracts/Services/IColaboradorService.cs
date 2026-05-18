using GerenciadorWorkshopsMvc.Application.DTOs;
using GerenciadorWorkshopsMvc.Domain;

namespace GerenciadorWorkshopsMvc.Application.Contracts.Services
{
    public interface IColaboradorService
    {
        Task<ResponseModel<ColaboradorDto>> CriarColaborador(ColaboradorCreateDto colaboradorCreateDto);
        Task<ResponseModel<ColaboradorDto>> AdicionarColaboradorEmWorkshop(int colaboradorId, int workshopId);
        Task<ResponseModel<List<ColaboradorDetailDto>>> GetTodosColaboradores(int page, int pageSize);
        Task<ResponseModel<List<ColaboradorDetailDto>>> GetColaboradoresOrdenados(int page, int pageSize);
    }
}
