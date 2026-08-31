using API_CRUD.Dto.Livro;
using API_CRUD.Models;

namespace API_CRUD.Services.Livro
{
    public interface ILivroInterface
    {

        Task<ResponseModel<List<LivroModels>>> ListarLivro();

        Task<ResponseModel<LivroModels>> BuscarLivroPorId();

        Task<ResponseModel<LivroModels>> BuscarLivroPorIdAutor();

        Task<ResponseModel<List<LivroModels>>> CriarAutor(LivroCriacaoDto livroCriacaoDto);


        Task<ResponseModel<List<LivroModels>>> EditarAutor(LivroEdicaoDto livroEdicaoDto);

        Task<ResponseModel<List<LivroModels>>> ExcluirAutor(int idLivro);


    }
}
