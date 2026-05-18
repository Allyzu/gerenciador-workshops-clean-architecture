using GerenciadorWorkshopsMvc.Application.DTOs;
using GerenciadorWorkshopsMvc.Domain;

namespace GerenciadorWorkshopsMvc.Application.Contracts.Services
{
    public interface IWorkshopService
    {
        Task<ResponseModel<WorkshopDto>> CriarWorkshop(WorkshopCreateDto workshop);
        Task<ResponseModel<List<WorkshopDto>>> ListarWorkshops(string? nome, DateTime? data, int page, int pageSize);
        Task<ResponseModel<WorkshopDetailDto>> GetWorkshopById(int id);
        Task<ResponseModel<WorkshopComColaboradoresDto>> GetWorkshopColaboradores(int workshopId);
    }
}
