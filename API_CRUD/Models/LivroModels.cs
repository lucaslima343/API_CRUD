namespace API_CRUD.Models
{
    public class LivroModels
    {
        public int Id   { get; set; }

        public string Nome  { get; set; }

        public string Titulo { get; set; }

        public AutorModels Autor  { get; set; }
    }
}
