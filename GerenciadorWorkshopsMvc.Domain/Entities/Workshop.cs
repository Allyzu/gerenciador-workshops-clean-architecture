namespace GerenciadorWorkshopsMvc.Domain
{
    public class WorkshopModels
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataRealizacao { get; set; }
        public string Descricao { get; set; } = string.Empty;

        public ICollection<ColaboradorModels> Colaboradores { get; set; } = new List<ColaboradorModels>();
        public ICollection<AtaModels> Atas { get; set; } = new List<AtaModels>();
    }
}

