namespace GerenciadorWorkshopsMvc.Domain
{
    public class ColaboradorModels
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public ICollection<WorkshopModels> Workshops { get; set; } = new List<WorkshopModels>();
        public ICollection<AtaModels> Atas { get; set; } = new List<AtaModels>();
    }
}

