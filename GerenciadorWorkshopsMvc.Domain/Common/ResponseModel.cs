namespace GerenciadorWorkshopsMvc.Domain
{
    public enum ErrorType
    {
        None = 0,
        NotFound = 1,
        Conflict = 2,
        Validation = 3,
        Unauthorized = 4,
        Unexpected = 5
    }

    public class ResponseModel <T>
    {
        public T? Dados  { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public bool Sucesso { get; set; }
        public ErrorType ErrorType { get; set; } = ErrorType.None;
        public int? Total { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }
}
