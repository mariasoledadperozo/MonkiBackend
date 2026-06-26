using System.ComponentModel.DataAnnotations;
using Monki_Api.Enums;

namespace Monki_Api.Dto.Usuario
{
    public class CrearCuentaDto
    {
        public CrearCuentaDto(string nombre, string apellidos, Sexo? sexo, string? estudios)
        {
            this.nombre = nombre;
            this.apellidos = apellidos;
            this.sexo = sexo;
            this.estudios = estudios;
        }

        public string nombre { get; set; }
        public string apellidos { get; set; }
        public Sexo? sexo { get; set; }
        public String? estudios { get; set; }
    }
}
