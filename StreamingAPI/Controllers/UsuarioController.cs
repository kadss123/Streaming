using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamingAPI.Data;
using StreamingAPI.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace StreamingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UsuarioController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Listar usuários", Description = "Retorna a lista de todos os usuários cadastrados")]
        public async Task<ActionResult<List<Usuario>>> BuscarUsuarios()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obter usuário por id", Description = "Retorna os dados de um usuário pelo seu id")]
        public async Task<ActionResult<Usuario>> BuscarUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound(new { message = "Usuário não encontrado" });
            return Ok(usuario);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Criar usuário", Description = "Cria um novo usuário")]
        public async Task<ActionResult<Usuario>> CriarUsuario(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(BuscarUsuario), new { id = usuario.Id }, usuario);
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualizar usuário", Description = "Atualiza os dados de um usuário existente")]
        public async Task<ActionResult<Usuario>> AtualizarUsuario(int id, Usuario usuario)
        {
            if (id != usuario.Id) return BadRequest(new { message = "ID inválido" });

            var existente = await _context.Usuarios.FindAsync(id);
            if (existente == null) return NotFound(new { message = "Usuário não encontrado" });

            existente.Nome = usuario.Nome;
            existente.Email = usuario.Email;
            existente.Senha = usuario.Senha;

            _context.Usuarios.Update(existente);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuário atualizado com sucesso", usuario = existente });
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remover usuário", Description = "Remove um usuário pelo seu id")]
        public async Task<ActionResult> DeletarUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound(new { message = "Usuário não encontrado" });

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Usuário removido com sucesso" });
        }

        // Registration endpoint (simple)
        [HttpPost("register")]
        [SwaggerOperation(Summary = "Registrar usuário", Description = "Registra um novo usuário (verifica e-mail duplicado)")]
        public async Task<ActionResult<Usuario>> Register(Usuario usuario)
        {
            // basic check for existing email
            var existente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == usuario.Email);
            if (existente != null)
            {
                return Conflict(new { message = "Email já está em uso" });
            }

            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(BuscarUsuario), new { id = usuario.Id }, usuario);
        }

        // Login endpoint (simple, no tokens)
        [HttpPost("login")]
        [SwaggerOperation(Summary = "Login", Description = "Autentica usuário (simples, retorna mensagem de sucesso)")]
        public async Task<ActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Senha))
                return BadRequest(new { message = "Email e Senha são obrigatórios" });

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email && u.Senha == request.Senha);
            if (usuario == null) return Unauthorized(new { message = "Credenciais inválidas" });

            // For simplicity return basic user info. In a real app return JWT.
            return Ok(new { message = "Login realizado com sucesso", usuario = new { usuario.Id, usuario.Nome, usuario.Email } });
        }
    }
}
