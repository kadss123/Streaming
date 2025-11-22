using System.Text.Json.Serialization;

namespace StreamingAPI.Models
{
    public class Conteudo
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public string? Descricao { get; set; }
        public string? Genero { get; set; }

        public int? CriadorId { get; set; }
        public Criador? Criador { get; set; }

        public List<ItemPlaylist>? ItemPlaylists { get; set; } = new List<ItemPlaylist>();

        // optional stored filename when uploaded
        public string? FileName { get; set; }
    }
}
