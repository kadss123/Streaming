using Microsoft.EntityFrameworkCore;
using CreatorApi.Models;

namespace CreatorApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Criador> Criadores => Set<Criador>();
        public DbSet<Conteudo> Conteudos => Set<Conteudo>();
        public DbSet<Playlist> Playlists => Set<Playlist>();
        public DbSet<ItemPlaylist> ItemPlaylists => Set<ItemPlaylist>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Usuario>().HasMany(u => u.Playlists).WithOne(p => p.Usuario).HasForeignKey(p => p.UsuarioId);
            modelBuilder.Entity<Criador>().HasMany(c => c.Conteudos).WithOne(co => co.Criador).HasForeignKey(co => co.CriadorId);
            modelBuilder.Entity<Playlist>().HasMany(p => p.Itens).WithOne(i => i.Playlist).HasForeignKey(i => i.PlaylistId);
            modelBuilder.Entity<Conteudo>().HasMany(c => c.ItemPlaylists).WithOne(i => i.Conteudo).HasForeignKey(i => i.ConteudoId);
        }
    }
}