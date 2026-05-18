using System.ComponentModel.DataAnnotations;

namespace GerenciadorWorkshopsMvc.Application.DTOs
{
    public class ColaboradorCreateDto
    {
        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string Nome { get; set; } = string.Empty;

        public int? WorkshopId { get; set; }
    }

    public class ColaboradorDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
    }

    public class ColaboradorDetailDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<WorkshopDto> Workshops { get; set; } = new List<WorkshopDto>();
    }

    public class WorkshopSimpleDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
    }
}

