using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using StreamingAPI.Repositories;
using StreamingAPI.Models;

namespace StreamingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlaylistController : ControllerBase
    {
        private readonly PlaylistRepository _repo;
        public PlaylistController(PlaylistRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Listar playlists", Description = "Retorna todas as playlists com seus criadores e conteúdos")]
        public ActionResult<List<Playlist>> GetAll()
        {
            var list = _repo.GetAll();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obter playlist por id", Description = "Retorna uma playlist específica pelo id")]
        public async Task<ActionResult<Playlist>> GetById(int id)
        {
            var item = await _repo.GetById(id);
            if (item == null) return NotFound(new { message = "Playlist não encontrada" });
            return Ok(item);
        }

        [HttpPost("create-with-items")]
        [SwaggerOperation(Summary = "Criar playlist com itens", Description = "Cria uma playlist e adiciona conteúdos iniciais")]
        public async Task<ActionResult<Playlist>> CreateWithItems([FromBody] CreateWithItemsRequest request)
        {
            var playlist = new Playlist { Nome = request.Nome, Descricao = request.Descricao, CriadorId = request.CriadorId };
            var created = await _repo.CreateWithItems(playlist, request.ConteudoIds);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPost("add-items")]
        [SwaggerOperation(Summary = "Adicionar múltiplos itens", Description = "Adiciona múltiplos conteúdos a uma playlist")]
        public async Task<ActionResult> AddItems([FromBody] AddItemsRequest request)
        {
            await _repo.AddItemsToPlaylist(request.PlaylistId, request.ConteudoIds);
            return Ok(new { message = "Itens adicionados" });
        }

        public class AddItemRequest { public int PlaylistId { get; set; } public int ConteudoId { get; set; } }
        public class CreateWithItemsRequest { public string Nome { get; set; } public string? Descricao { get; set; } public int? CriadorId { get; set; } public List<int> ConteudoIds { get; set; } = new(); }
        public class AddItemsRequest { public int PlaylistId { get; set; } public List<int> ConteudoIds { get; set; } = new(); }

        [HttpPost("add-item")]
        [SwaggerOperation(Summary = "Adicionar conteúdo à playlist", Description = "Adiciona um conteúdo existente a uma playlist")]
        public async Task<ActionResult> AddItem([FromBody] AddItemRequest request)
        {
            // create association
            var playlist = await _repo.GetById(request.PlaylistId);
            if (playlist == null) return NotFound(new { message = "Playlist não encontrada" });

            // prevent duplicate
            if (playlist.Itens != null && playlist.Itens.Any(i => i.ConteudoId == request.ConteudoId))
                return Conflict(new { message = "Conteúdo já está na playlist" });

            playlist.Itens ??= new List<ItemPlaylist>();
            playlist.Itens.Add(new ItemPlaylist { PlaylistId = request.PlaylistId, ConteudoId = request.ConteudoId });

            await _repo.Update(playlist);
            return Ok(new { message = "Conteúdo adicionado à playlist" });
        }

        [HttpPost("remove-item")]
        [SwaggerOperation(Summary = "Remover conteúdo da playlist", Description = "Remove a associação entre conteúdo e playlist")]
        public async Task<ActionResult> RemoveItem([FromBody] AddItemRequest request)
        {
            var playlist = await _repo.GetById(request.PlaylistId);
            if (playlist == null) return NotFound(new { message = "Playlist não encontrada" });

            var item = playlist.Itens?.FirstOrDefault(i => i.ConteudoId == request.ConteudoId);
            if (item == null) return NotFound(new { message = "Conteúdo não encontrado na playlist" });

            playlist.Itens.Remove(item);
            await _repo.Update(playlist);
            return Ok(new { message = "Conteúdo removido da playlist" });
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualizar playlist", Description = "Atualiza os dados de uma playlist existente")]
        public async Task<ActionResult<Playlist>> Update(int id, Playlist playlist)
        {
            if (id != playlist.Id) return BadRequest(new { message = "ID inválido" });

            var atualizado = await _repo.Update(playlist);
            if (atualizado == null) return NotFound(new { message = "Playlist não encontrada" });

            return Ok(new { message = "Playlist atualizada com sucesso", playlist = atualizado });
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remover playlist", Description = "Remove uma playlist pelo id")]
        public async Task<ActionResult> Delete(int id)
        {
            var ok = await _repo.Delete(id);
            if (!ok) return NotFound(new { message = "Playlist não encontrada" });
            return Ok(new { message = "Playlist removida com sucesso" });
        }
    }
}
