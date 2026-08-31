using API_CRUD.Data;
using API_CRUD.Dto.Livro;
using API_CRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CRUD.Services.Livro
{
    public class LivroService : ILivroInterface
    {
        private readonly AppDbContext _context;

        public LivroService(AppDbContext context)
        {
            _context = context;
        }
        public Task<ResponseModel<LivroModels>> BuscarLivroPorId()
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<LivroModels>> BuscarLivroPorIdAutor()
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<List<LivroModels>>> CriarAutor(LivroCriacaoDto livroCriacaoDto)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<List<LivroModels>>> EditarAutor(LivroEdicaoDto livroEdicaoDto)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<List<LivroModels>>> ExcluirAutor(int idLivro)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseModel<List<LivroModels>>> ListarLivro()
        {
            ResponseModel<List<LivroModels>> resposta = new ResponseModel<List<LivroModels>>();
            try
            {
                var livros = await _context.Livros.ToListAsync();
                resposta.Dados = livros;
                resposta.Mensagem = "Todos os dados listados";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }


        }
    }
}
