using CreatorApi.Data;
using CreatorApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CreatorApi.Repositories
{
    public class PlaylistRepository
    {
        private readonly AppDbContext _context;
        public PlaylistRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Playlist>> GetAllAsync()
        {
            return await _context.Playlists.Include(p => p.Itens).ThenInclude(i => i.Conteudo).ToListAsync();
        }

        public async Task<Playlist?> GetByIdAsync(int id)
        {
            return await _context.Playlists.Include(p => p.Itens).ThenInclude(i => i.Conteudo).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Playlist> CreateAsync(Playlist playlist)
        {
            _context.Playlists.Add(playlist);
            await _context.SaveChangesAsync();
            return playlist;
        }

        public async Task<bool> UpdateAsync(Playlist playlist)
        {
            var existing = await _context.Playlists.FindAsync(playlist.Id);
            if (existing == null) return false;
            existing.Nome = playlist.Nome;
            // Note: items handling simplified
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Playlists.FindAsync(id);
            if (existing == null) return false;
            _context.Playlists.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}