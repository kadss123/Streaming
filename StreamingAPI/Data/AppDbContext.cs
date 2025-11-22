using Microsoft.EntityFrameworkCore;

namespace StreamingAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<StreamingAPI.Models.Usuario> Usuarios => Set<StreamingAPI.Models.Usuario>();   
        public DbSet<StreamingAPI.Models.Conteudo> Conteudos => Set<StreamingAPI.Models.Conteudo>();
        public DbSet<StreamingAPI.Models.Criador> Criadores => Set<StreamingAPI.Models.Criador>();
        public DbSet<StreamingAPI.Models.Playlist> Playlists => Set<StreamingAPI.Models.Playlist>();
        public DbSet<StreamingAPI.Models.ItemPlaylist> ItemPlaylists => Set<StreamingAPI.Models.ItemPlaylist>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // configure composite key for ItemPlaylist
            modelBuilder.Entity<StreamingAPI.Models.ItemPlaylist>()
                .HasKey(ip => new { ip.PlaylistId, ip.ConteudoId });

            modelBuilder.Entity<StreamingAPI.Models.ItemPlaylist>()
                .HasOne(ip => ip.Playlist).WithMany(p => p.Itens).HasForeignKey(ip => ip.PlaylistId);

            modelBuilder.Entity<StreamingAPI.Models.ItemPlaylist>()
                .HasOne(ip => ip.Conteudo).WithMany(c => c.ItemPlaylists).HasForeignKey(ip => ip.ConteudoId);
        }
    }
}
