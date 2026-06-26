using System.ComponentModel.DataAnnotations;

namespace Monki_Api.Models
{
    public class TarjetaModel
    {
        [Required]
       public int Id { get; set; }
        [Required]
       public int mazoId { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "El frente debe tener al menos 1 caracter.")]
        [MaxLength(1000, ErrorMessage = "El frente no puede tener más de 1000 caracteres.")]
        public String frente { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "El reverso debe tener al menos 1 caracter.")]
        [MaxLength(1000, ErrorMessage = "El reverso no puede tener más de 1000 caracteres.")]
        public String reverso { get; set; }
       public String? foto { get; set; } = null;
       public MazoModel? Mazo { get; set; }

        /////////////////////////////////////

        public DateTime? ProximaRevision { get; set; } = DateTime.UtcNow;
        public int Intervalo { get; set; } = 1;
        public float Facilidad { get; set; } = 2.5f;
        public int VecesRevisada { get; set; } = 0;

    }
}
