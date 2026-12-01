
using Chapter.API.DTOs;
using Chapter.API.Models;
using Chapter.API.Repositories;

namespace Chapter.API.Services
{
    public class LivroService : ILivroService
    {
        private readonly ILivroRepository _repository;

        public LivroService(ILivroRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Livro>> ListarTodosAsync()
        {
            return await _repository.ListarTodosAsync();
        }

        public async Task<Livro?> BuscarPorIdAsync(int id)
        {
            return await _repository.BuscarPorIdAsync(id);
        }

        public async Task<Livro> CriarAsync(CriarLivroDto dados)
        {
            var livro = new Livro
            {
                Titulo = dados.Titulo,
                QuantidadePaginas = dados.QuantidadePaginas,
                Disponivel = dados.Disponivel
            };

            await _repository.AdicionarAsync(livro);
            await _repository.SalvarAlteracoesAsync();

            return livro;
        }

        public async Task<Livro?> AtualizarAsync(
            int id,
            AtualizarLivroDto dados)
        {
            var livro = await _repository.BuscarPorIdAsync(id);

            if (livro == null)
            {
                return null;
            }

            livro.Titulo = dados.Titulo;
            livro.QuantidadePaginas = dados.QuantidadePaginas;
            livro.Disponivel = dados.Disponivel;

            await _repository.SalvarAlteracoesAsync();

            return livro;
        }

        public async Task<Livro?> AtualizarParcialAsync(
            int id,
            AtualizarLivroParcialDto dados)
        {
            var livro = await _repository.BuscarPorIdAsync(id);

            if (livro == null)
            {
                return null;
            }

            if (dados.Titulo != null)
            {
                livro.Titulo = dados.Titulo;
            }

            if (dados.QuantidadePaginas.HasValue)
            {
                livro.QuantidadePaginas = dados.QuantidadePaginas.Value;
            }

            if (dados.Disponivel.HasValue)
            {
                livro.Disponivel = dados.Disponivel.Value;
            }

            await _repository.SalvarAlteracoesAsync();

            return livro;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var livro = await _repository.BuscarPorIdAsync(id);

            if (livro == null)
            {
                return false;
            }

            _repository.Excluir(livro);

            await _repository.SalvarAlteracoesAsync();

            return true;
        }
    }
}
