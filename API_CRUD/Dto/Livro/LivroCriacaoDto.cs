using API_CRUD.Models;

namespace API_CRUD.Dto.Livro
{
    public class LivroCriacaoDto
    {
        public string Titulo { get; set; }

        public AutorModels Autor { get; set; }
    }
}
