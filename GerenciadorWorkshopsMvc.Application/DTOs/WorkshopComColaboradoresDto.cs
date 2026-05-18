namespace GerenciadorWorkshopsMvc.Application.DTOs
{
    public class WorkshopComColaboradoresDto
    {
        public string Workshop { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public List<ColaboradorDto> Colaboradores { get; set; } = new List<ColaboradorDto>();
    }
}

