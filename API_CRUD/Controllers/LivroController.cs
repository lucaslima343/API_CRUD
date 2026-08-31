using API_CRUD.Models;
using API_CRUD.Services.Autor;
using API_CRUD.Services.Livro;
using Microsoft.AspNetCore.Mvc;

namespace API_CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivroController : Controller
    {

        private readonly ILivroInterface _livroInterface;

        public LivroController(ILivroInterface livroInterface)
        {
            _livroInterface = livroInterface;   
        }

        [HttpGet("ListaLivro")]
        public async Task<ActionResult<ResponseModel<List<LivroModels>>>> ListarLivro()
        {
            var livro = await _livroInterface.ListarLivro();
            return Ok(livro);
        }


    }
}
