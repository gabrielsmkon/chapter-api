
using Chapter.API.DTOs;
using Chapter.API.Models;
using Chapter.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroService _livroService;

        public LivrosController(ILivroService livroService)
        {
            _livroService = livroService;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            var livros = await _livroService.ListarTodosAsync();
            return Ok(livros);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var livro = await _livroService.BuscarPorIdAsync(id);

            if (livro == null)
                return NotFound();

            return Ok(livro);
        }

        [HttpPost]
        public async Task<IActionResult> Adicionar(CriarLivroDto dto)
        {
            var livro = await _livroService.AdicionarAsync(dto);
            return CreatedAtAction(nameof(BuscarPorId),
                new { id = livro.Id }, livro);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, AtualizarLivroDto dto)
        {
            var livro = await _livroService.AtualizarAsync(id, dto);

            if (livro == null)
                return NotFound();

            return Ok(livro);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> AtualizarParcial(int id, AtualizarLivroDto dto)
        {
            var livro = await _livroService.AtualizarParcialAsync(id, dto);

            if (livro == null)
                return NotFound();

            return Ok(livro);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var excluido = await _livroService.ExcluirAsync(id);

            if (!excluido)
                return NotFound();

            return NoContent();
        }
    }
}
