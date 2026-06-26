using System.ComponentModel.DataAnnotations;

namespace Monki_Api.Models
{
    public class MazoModel
    {
        public MazoModel()
        {
        }

        public MazoModel(int id, string usuario, string nombre, string? descripcion, DateOnly? fechaExaminacion, ICollection<TarjetaModel>? tarjetas)
        {
            Id = id;
            this.usuario = usuario;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.fechaExaminacion = fechaExaminacion;
            tarjetas = tarjetas;
        }

        public int Id { get; set; }
        [Required(ErrorMessage = "El usuario es obligatorio")]
        public String usuario { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public String nombre { get; set; }
        public String? descripcion { get; set; }
        public DateOnly? fechaExaminacion { get; set; }

        public ICollection<TarjetaModel>? tarjetas { get; set; }
    }
}
