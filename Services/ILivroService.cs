using Chapter.API.DTOs;
using Chapter.API.Models;

namespace Chapter.API.Services
{
    public interface ILivroService
    {
        Task<List<Livro>> ListarTodosAsync();

        Task<Livro?> BuscarPorIdAsync(int id);

        Task<Livro> CriarAsync(CriarLivroDto dados);

        Task<Livro?> AtualizarAsync(int id, AtualizarLivroDto dados);

        Task<Livro?> AtualizarParcialAsync(
            int id,
            AtualizarLivroParcialDto dados);

        Task<bool> ExcluirAsync(int id);
    }
}