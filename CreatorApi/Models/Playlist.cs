namespace CreatorApi.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        // Owner
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        // Navigation
        public List<ItemPlaylist> Itens { get; set; } = new();

        // Friendly display property for MAUI demo
        public override string ToString() => Nome;
    }
}