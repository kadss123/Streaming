using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using StreamingAPI.Data;
using StreamingAPI.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace StreamingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConteudoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public ConteudoController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Listar conteúdos", Description = "Retorna todos os conteúdos disponíveis")]
        public async Task<ActionResult<List<Conteudo>>> GetAll()
        {
            var list = await _context.Conteudos.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obter conteúdo por id", Description = "Retorna um conteúdo específico pelo id")]
        public async Task<ActionResult<Conteudo>> GetById(int id)
        {
            var item = await _context.Conteudos.FindAsync(id);
            if (item == null) return NotFound(new { message = "Conteúdo não encontrado" });
            return Ok(item);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Criar conteúdo", Description = "Adiciona um novo conteúdo ao sistema")]
        public async Task<ActionResult<Conteudo>> Create(Conteudo conteudo)
        {
            await _context.Conteudos.AddAsync(conteudo);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = conteudo.Id }, conteudo);
        }

        // DTO for upload form to make Swagger handle it correctly
        public class UploadForm
        {
            public IFormFile? File { get; set; }
            public string? Titulo { get; set; }
            public string? Tipo { get; set; }
        }

        [HttpPost("upload")]
        [DisableRequestSizeLimit]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(Summary = "Upload de arquivo de conteúdo", Description = "Faz upload de arquivo e cria metadados de Conteudo")]
        public async Task<ActionResult> Upload([FromForm] UploadForm form)
        {
            var file = form?.File;
            if (file == null || file.Length == 0) return BadRequest(new { message = "Arquivo inválido" });

            var uploads = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var safeFileName = Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploads, safeFileName);

            using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            // create Conteudo record
            var conteudo = new Conteudo
            {
                Titulo = form?.Titulo ?? safeFileName,
                Descricao = null,
                Genero = form?.Tipo,
                FileName = Path.Combine("uploads", safeFileName)
            };

            await _context.Conteudos.AddAsync(conteudo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = conteudo.Id }, conteudo);
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualizar conteúdo", Description = "Atualiza os dados de um conteúdo existente")]
        public async Task<ActionResult<Conteudo>> Update(int id, Conteudo conteudo)
        {
            if (id != conteudo.Id) return BadRequest(new { message = "ID inválido" });

            var existente = await _context.Conteudos.FindAsync(id);
            if (existente == null) return NotFound(new { message = "Conteúdo não encontrado" });

            existente.Titulo = conteudo.Titulo;
            existente.Descricao = conteudo.Descricao;
            existente.Genero = conteudo.Genero;

            _context.Conteudos.Update(existente);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Conteúdo atualizado com sucesso", conteudo = existente });
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remover conteúdo", Description = "Remove um conteúdo pelo seu id")]
        public async Task<ActionResult> Delete(int id)
        {
            var existente = await _context.Conteudos.FindAsync(id);
            if (existente == null) return NotFound(new { message = "Conteúdo não encontrado" });

            // optionally delete file from disk
            if (!string.IsNullOrEmpty(existente.FileName))
            {
                var fileFull = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), existente.FileName);
                if (System.IO.File.Exists(fileFull))
                {
                    System.IO.File.Delete(fileFull);
                }
            }

            _context.Conteudos.Remove(existente);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Conteúdo removido com sucesso" });
        }
    }
}
