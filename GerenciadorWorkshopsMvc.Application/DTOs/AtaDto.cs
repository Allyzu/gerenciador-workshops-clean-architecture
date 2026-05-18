namespace GerenciadorWorkshopsMvc.Application.DTOs
{
    public class AtaDto
    {
        public int Id { get; set; }
        public string WorkshopNome { get; set; } = string.Empty;
        public DateTime WorkshopData { get; set; }
        public List<ColaboradorDto> Colaboradores { get; set; } = new List<ColaboradorDto>();
    }
}

