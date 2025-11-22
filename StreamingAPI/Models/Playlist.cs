using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StreamingAPI.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }

        public int? CriadorId { get; set; }
        public Criador? Criador { get; set; }

        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        // association
        public List<ItemPlaylist>? Itens { get; set; } = new List<ItemPlaylist>();
    }
}
