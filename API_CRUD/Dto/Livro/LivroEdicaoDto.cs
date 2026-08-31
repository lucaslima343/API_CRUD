using API_CRUD.Models;

namespace API_CRUD.Dto.Livro
{
    public class LivroEdicaoDto
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public AutorModels Autor { get; set; }
    }
}
