using System.ComponentModel.DataAnnotations;

namespace Monki_Api.Dto.Tarjeta
{
    public class RevisarTarjetaDto
    {
        public RevisarTarjetaDto()
        {
        }

        public RevisarTarjetaDto(int calificacion)
        {
            Calificacion = calificacion;
        }

        [Range(0, 5)]
        public int Calificacion { get; set; }
    }
}
