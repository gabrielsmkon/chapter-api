
using Chapter.API.DTOs;
using Chapter.API.Data;
using Chapter.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.API.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public async Task<List<Livro>> ListarTodosAsync()
        {
            return await _context.Livros.ToListAsync();
        }

        public async Task<Livro?> BuscarPorIdAsync(int id)
        {
            return await _context.Livros.FindAsync(id);
        }

        public async Task AdicionarAsync(Livro livro)
        {
            await _context.Livros.AddAsync(livro);
        }

        public async Task SalvarAlteracoesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Excluir(Livro livro)
        {
            _context.Livros.Remove(livro);
        }
    }
}
