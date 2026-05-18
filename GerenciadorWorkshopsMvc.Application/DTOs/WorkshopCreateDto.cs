using System.ComponentModel.DataAnnotations;

namespace GerenciadorWorkshopsMvc.Application.DTOs
{
    public class WorkshopCreateDto
    {
        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public DateTime DataRealizacao { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 5)]
        public string Descricao { get; set; } = string.Empty;
    }
}

