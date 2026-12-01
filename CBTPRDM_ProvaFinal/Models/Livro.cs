// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using SQLite;

namespace CBTPRDM_ProvaFinal.Models
{
    public class Livro
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string NomeLivro { get; set; } = string.Empty;
        public string NomeAutor { get; set; } = string.Empty;
        public string EmailAutor { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
    }
}