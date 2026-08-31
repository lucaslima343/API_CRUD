using System.Text.Json.Serialization;

namespace API_CRUD.Models
{
    public class AutorModels
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public string SobreNome { get; set; }

        [JsonIgnore]
        public ICollection<LivroModels> Livros { get; set; }

    }
}
