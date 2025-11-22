namespace CreatorApi.Models
{
    public class ItemPlaylist
    {
        public int Id { get; set; }
        public int PlaylistId { get; set; }
        public Playlist? Playlist { get; set; }
        public int ConteudoId { get; set; }
        public Conteudo? Conteudo { get; set; }
        public int Ordem { get; set; }
    }
}