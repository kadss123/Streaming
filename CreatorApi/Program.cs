using CreatorApi.Data;
using CreatorApi.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("CreatorDb"));
builder.Services.AddScoped<PlaylistRepository>();

var app = builder.Build();

// Seed simple data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var criador = new CreatorApi.Models.Criador { Nome = "Autor Teste" };
    db.Criadores.Add(criador);
    var conteudo = new CreatorApi.Models.Conteudo { Titulo = "Vídeo de Teste", Tipo = CreatorApi.Models.TipoConteudo.Video, Criador = criador };
    db.Conteudos.Add(conteudo);
    var usuario = new CreatorApi.Models.Usuario { Nome = "Usuario1", Email = "u1@example.com" };
    db.Usuarios.Add(usuario);
    var playlist = new CreatorApi.Models.Playlist { Nome = "Minha Playlist", Usuario = usuario };
    db.Playlists.Add(playlist);
    db.ItemPlaylists.Add(new CreatorApi.Models.ItemPlaylist { Playlist = playlist, Conteudo = conteudo, Ordem = 1 });
    db.SaveChanges();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
