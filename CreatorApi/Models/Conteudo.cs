namespace CreatorApi.Models
{
    public enum TipoConteudo { Video, Musica, Podcast }

    public class Conteudo
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public TipoConteudo Tipo { get; set; }
        // Creator
        public int CriadorId { get; set; }
        public Criador? Criador { get; set; }
        // Navigation
        public List<ItemPlaylist> ItemPlaylists { get; set; } = new();
    }
}