namespace GerenciadorWorkshopsMvc.Domain
{
    public class AtaModels
    {
        public int Id { get; set; }
        public int WorkshopId { get; set; }
        public WorkshopModels Workshop { get; set; } = null!;
        public List<ColaboradorModels> ColaboradoresList { get; set; } = new List<ColaboradorModels>();

    }
}


