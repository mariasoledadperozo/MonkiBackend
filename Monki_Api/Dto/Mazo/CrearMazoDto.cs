using System.ComponentModel.DataAnnotations;
using Monki_Api.Models;

namespace Monki_Api.Dto.Mazo
{
    public class CrearMazoDto
    {
        public String nombre { get; set; }
        public String? descripcion { get; set; }
        public DateOnly? fechaExaminacion { get; set; }
    }
}
