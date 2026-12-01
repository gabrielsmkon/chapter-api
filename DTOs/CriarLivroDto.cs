
using System.ComponentModel.DataAnnotations;

namespace Chapter.API.DTOs
{
    public class CriarLivroDto
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A quantidade de páginas é obrigatória.")]
        [Range(1, 10000, ErrorMessage = "A quantidade de páginas deve estar entre 1 e 10000.")]
        public int QuantidadePaginas { get; set; }

        public bool Disponivel { get; set; }
    }
}
