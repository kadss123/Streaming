using System.Collections.Generic;
using System.Linq;
using StreamingAPI.Models;

namespace StreamingAPI.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // if already has data, skip
            if (context.Usuarios.Any()) return;

            // Usuarios
            var usuarios = new List<Usuario>
            {
                new Usuario { Nome = "Alice Silva", Email = "alice@example.com", Senha = "senha123" },
                new Usuario { Nome = "Bruno Costa", Email = "bruno@example.com", Senha = "senha123" }
            };
            context.Usuarios.AddRange(usuarios);

            // Criadores (with emails/passwords)
            var criadores = new List<Criador>
            {
                new Criador { Nome = "Canal A", Bio = "Canal focado em música", Email = "canala@example.com", Senha = "criador123" },
                new Criador { Nome = "Produtor B", Bio = "Podcasts e entrevistas", Email = "produtorb@example.com", Senha = "criador123" }
            };
            context.Criadores.AddRange(criadores);

            context.SaveChanges();

            // Conteúdos: map specific contents to creators
            var conteudos = new List<Conteudo>
            {
                // Canal A (canala@example.com) -> Video 1, Podcast 1
                new Conteudo { Titulo = "Video 1", Descricao = "Primeiro vídeo", Genero = "Video", CriadorId = criadores[0].Id },
                new Conteudo { Titulo = "Podcast 1", Descricao = "Primeiro podcast", Genero = "Podcast", CriadorId = criadores[0].Id },

                // Produtor B (produtorb@example.com) -> Audio 1, Audio 2
                new Conteudo { Titulo = "Audio 1", Descricao = "Áudio sample 1", Genero = "Audio", CriadorId = criadores[1].Id },
                new Conteudo { Titulo = "Audio 2", Descricao = "Áudio sample 2", Genero = "Audio", CriadorId = criadores[1].Id }
            };
            context.Conteudos.AddRange(conteudos);
            context.SaveChanges();

            // Playlists
            var playlists = new List<Playlist>
            {
                new Playlist { Nome = "Favoritos Alice", Descricao = "Playlist da Alice", UsuarioId = usuarios[0].Id, CriadorId = criadores[0].Id },
                new Playlist { Nome = "Podcasts Bruno", Descricao = "Coletânea de podcasts", UsuarioId = usuarios[1].Id, CriadorId = criadores[1].Id }
            };
            context.Playlists.AddRange(playlists);
            context.SaveChanges();

            // ItemPlaylists (associações) - associate playlists with contents
            var items = new List<ItemPlaylist>
            {
                // Favoritos Alice -> Video 1 (conteudos[0]) and Audio 1 (conteudos[2])
                new ItemPlaylist { PlaylistId = playlists[0].Id, ConteudoId = conteudos[0].Id, Ordem = 1 },
                new ItemPlaylist { PlaylistId = playlists[0].Id, ConteudoId = conteudos[2].Id, Ordem = 2 },

                // Podcasts Bruno -> Podcast 1 (conteudos[1]) and Audio 2 (conteudos[3])
                new ItemPlaylist { PlaylistId = playlists[1].Id, ConteudoId = conteudos[1].Id, Ordem = 1 },
                new ItemPlaylist { PlaylistId = playlists[1].Id, ConteudoId = conteudos[3].Id, Ordem = 2 }
            };
            context.ItemPlaylists.AddRange(items);
            context.SaveChanges();
        }
    }
}
