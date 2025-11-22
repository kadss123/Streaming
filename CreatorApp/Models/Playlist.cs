using System.Collections.Generic;

namespace CreatorApp.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        // IDs of contents included in this playlist (client-side)
        public List<int> ConteudoIds { get; set; } = new List<int>();

        // Titles of contents for display in UI (client-side)
        public List<string> ConteudoTitulos { get; set; } = new List<string>();

        public override string ToString() => Nome;
    }
}
