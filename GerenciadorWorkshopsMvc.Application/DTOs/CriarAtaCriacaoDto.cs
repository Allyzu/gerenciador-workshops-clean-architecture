using System.ComponentModel.DataAnnotations;

namespace GerenciadorWorkshopsMvc.Application.DTOs
{
    public class CriarAtaCriacaoDto
    {
        [Required]
        public int WorkshopId { get; set; }

        public List<int> ColaboradoresIds { get; set; } = new List<int>();
    }
}

