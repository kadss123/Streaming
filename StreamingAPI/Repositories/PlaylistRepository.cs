using Microsoft.EntityFrameworkCore;
using StreamingAPI.Data;
using StreamingAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace StreamingAPI.Repositories
{
    // Repositório simples para gerenciar Playlists com métodos de instância
    public class PlaylistRepository
    {
        private readonly AppDbContext _context;

        public PlaylistRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Playlist> GetAll()
        {
            return _context.Set<Playlist>()
                .Include(p => p.Criador)
                .Include(p => p.Itens)
                    .ThenInclude(ip => ip.Conteudo)
                .ToList();
        }

        public async Task<Playlist> GetById(int id)
        {
            return await _context.Set<Playlist>()
                .Include(p => p.Criador)
                .Include(p => p.Itens)
                    .ThenInclude(ip => ip.Conteudo)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Playlist> Create(Playlist playlist)
        {
            await _context.Set<Playlist>().AddAsync(playlist);
            await _context.SaveChangesAsync();
            return playlist;
        }

        // Create playlist and add initial items
        public async Task<Playlist> CreateWithItems(Playlist playlist, IEnumerable<int> conteudoIds)
        {
            await _context.Playlists.AddAsync(playlist);
            await _context.SaveChangesAsync();

            if (conteudoIds != null)
            {
                var ordem = 1;
                foreach (var cid in conteudoIds)
                {
                    _context.ItemPlaylists.Add(new ItemPlaylist { PlaylistId = playlist.Id, ConteudoId = cid, Ordem = ordem++ });
                }
                await _context.SaveChangesAsync();
            }

            // reload with includes
            return await GetById(playlist.Id);
        }

        // Add items to existing playlist
        public async Task AddItemsToPlaylist(int playlistId, IEnumerable<int> conteudoIds)
        {
            if (conteudoIds == null) return;
            var existingOrder = _context.ItemPlaylists.Where(ip => ip.PlaylistId == playlistId).Select(ip => (int?)ip.Ordem).Max() ?? 0;
            var ordem = existingOrder + 1;
            foreach (var cid in conteudoIds)
            {
                // avoid duplicates
                if (!_context.ItemPlaylists.Any(ip => ip.PlaylistId == playlistId && ip.ConteudoId == cid))
                {
                    _context.ItemPlaylists.Add(new ItemPlaylist { PlaylistId = playlistId, ConteudoId = cid, Ordem = ordem++ });
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task<Playlist> Update(Playlist playlist)
        {
            var existente = await _context.Set<Playlist>().Include(p => p.Itens).FirstOrDefaultAsync(p => p.Id == playlist.Id);
            if (existente == null) return null;

            existente.Nome = playlist.Nome;
            existente.Descricao = playlist.Descricao;
            existente.CriadorId = playlist.CriadorId;
            existente.UsuarioId = playlist.UsuarioId;

            // replace items if provided
            if (playlist.Itens != null)
            {
                // simple replace strategy
                existente.Itens = playlist.Itens;
            }

            _context.Set<Playlist>().Update(existente);
            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<bool> Delete(int id)
        {
            var existente = await _context.Set<Playlist>().FindAsync(id);
            if (existente == null) return false;

            _context.Set<Playlist>().Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
