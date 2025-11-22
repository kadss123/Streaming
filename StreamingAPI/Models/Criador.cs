namespace StreamingAPI.Models
{
    public class Criador
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Bio { get; set; }

        // Added to allow creator accounts (email + senha)
        public string? Email { get; set; }
        public string? Senha { get; set; }
    }
}
