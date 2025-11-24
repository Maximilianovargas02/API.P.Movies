using System.ComponentModel.DataAnnotations;

namespace API.P.Movies.DAL.Models
{
    public class Movie : AuditBase
    {
        [Required(ErrorMessage = "El nombre de la película es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El número máximo de caracteres es de 100.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "La duración es obligatoria.")]
        public int Duration { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "La clasificación es obligatoria.")]
        [MaxLength(10, ErrorMessage = "La clasificación no puede tener más de 10 caracteres.")]
        public string Clasification { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
