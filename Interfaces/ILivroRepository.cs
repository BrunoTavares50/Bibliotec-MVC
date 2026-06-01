using Bibliotec_MVC.Models;

namespace Bibliotec_MVC.Interfaces
{
    public interface ILivroRepository
    {
        Task<IEnumerable<Livro>> BuscarLivrosAsync();

        Task<IEnumerable<Categoria>> ListarCategoriaAsync();

        Task CadastrarLivro(Livro l);

        Task CadastrarCatLivroAsync(LivroCategoria lc);

        Task DeletarLivroAsync(Livro l);

        Task DeletarCatLivroAsync(int idLivro);

        Task<Livro?> BuscarLivroPorIdAsync(int id);
    }
}