using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamingAPI.Data;
using StreamingAPI.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace StreamingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CriadorController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CriadorController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Listar criadores", Description = "Retorna todos os criadores cadastrados")]
        public async Task<ActionResult<List<Criador>>> GetAll()
        {
            var list = await _context.Criadores.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obter criador por id", Description = "Retorna os dados de um criador pelo seu id")]
        public async Task<ActionResult<Criador>> GetById(int id)
        {
            var item = await _context.Criadores.FindAsync(id);
            if (item == null) return NotFound(new { message = "Criador não encontrado" });
            return Ok(item);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Criar criador", Description = "Adiciona um novo criador de conteúdo")]
        public async Task<ActionResult<Criador>> Create(Criador criador)
        {
            await _context.Criadores.AddAsync(criador);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = criador.Id }, criador);
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualizar criador", Description = "Atualiza os dados de um criador existente")]
        public async Task<ActionResult<Criador>> Update(int id, Criador criador)
        {
            if (id != criador.Id) return BadRequest(new { message = "ID inválido" });

            var existente = await _context.Criadores.FindAsync(id);
            if (existente == null) return NotFound(new { message = "Criador não encontrado" });

            existente.Nome = criador.Nome;
            existente.Bio = criador.Bio;
            existente.Email = criador.Email;
            existente.Senha = criador.Senha;

            _context.Criadores.Update(existente);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Criador atualizado com sucesso", criador = existente });
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remover criador", Description = "Remove um criador pelo seu id")]
        public async Task<ActionResult> Delete(int id)
        {
            var existente = await _context.Criadores.FindAsync(id);
            if (existente == null) return NotFound(new { message = "Criador não encontrado" });

            // opcional: remover conteúdos associados ou falhar se existirem
            var hasConteudos = await _context.Conteudos.AnyAsync(c => c.CriadorId == id);
            if (hasConteudos)
            {
                return BadRequest(new { message = "Não é possível remover criador com conteúdos associados" });
            }

            _context.Criadores.Remove(existente);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Criador removido com sucesso" });
        }

        // New: login endpoint for creators
        [HttpPost("login")]
        [SwaggerOperation(Summary = "Login Criador", Description = "Autentica um criador por email/senha")]
        public async Task<ActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Senha))
                return BadRequest(new { message = "Email e Senha são obrigatórios" });

            var criador = await _context.Criadores.FirstOrDefaultAsync(c => c.Email == request.Email && c.Senha == request.Senha);
            if (criador == null) return Unauthorized(new { message = "Credenciais inválidas" });

            // return basic creator info (no token as requested)
            return Ok(new { message = "Login realizado com sucesso", criador = new { criador.Id, criador.Nome, criador.Email } });
        }
    }
}
