namespace CreatorApp.Models
{
    public enum ContentType { Video, Music, Podcast }

    public class ContentItem
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public ContentType Tipo { get; set; }

        // server creator id, used to filter per-creator
        public int? CriadorId { get; set; }

        // Display-friendly Portuguese label for the type (no converter needed)
        public string TipoDisplay
        {
            get
            {
                return Tipo switch
                {
                    ContentType.Video => "Vídeo",
                    ContentType.Music => "Música",
                    ContentType.Podcast => "Podcast",
                    _ => Tipo.ToString()
                };
            }
        }

        public override string ToString() => Titulo;
    }
}
