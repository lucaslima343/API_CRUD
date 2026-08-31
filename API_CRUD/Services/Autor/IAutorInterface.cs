using API_CRUD.Dto.Autor;
using API_CRUD.Models;

namespace API_CRUD.Services.Autor
{
    public interface IAutorInterface
    {
        Task<ResponseModel<List<AutorModels>>> ListarAutores();

        Task<ResponseModel<AutorModels>> BuscarAutorPorId(int idAutor);

        Task<ResponseModel<AutorModels>> BuscarAutorPorIdLivro(int idLivro);

        Task<ResponseModel<List<AutorModels>>> CriarAutor(AutorCriacaoDto autorCriacaoDto);

        Task<ResponseModel<List<AutorModels>>> ExcluirAutor(int idAutor);

        Task<ResponseModel<List<AutorModels>>> EditarAutor(AutorEdicaoDto autorEdicaoDto);
    }
}
