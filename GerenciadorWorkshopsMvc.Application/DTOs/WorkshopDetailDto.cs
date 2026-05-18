namespace GerenciadorWorkshopsMvc.Application.DTOs
{
    public class WorkshopDetailDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataRealizacao { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public List<ColaboradorDto> Colaboradores { get; set; } = new List<ColaboradorDto>();
    }
}

