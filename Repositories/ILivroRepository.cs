
using Chapter.API.Models;

namespace Chapter.API.Repositories
{
    public interface ILivroRepository
    {
        Task<List<Livro>> ListarTodosAsync();

        Task<Livro?> BuscarPorIdAsync(int id);

        Task AdicionarAsync(Livro livro);

        Task SalvarAlteracoesAsync();

        void Excluir(Livro livro);
    }
}
