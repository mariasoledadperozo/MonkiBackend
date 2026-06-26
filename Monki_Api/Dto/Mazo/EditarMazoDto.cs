namespace Monki_Api.Dto.Mazo
{
    public class EditarMazoDto
    {
        public EditarMazoDto()
        {
        }

        public EditarMazoDto(string nombre, string? descripcion, DateOnly? fechaExaminacion)
        {
            Nombre = nombre;
            Descripcion = descripcion;
            FechaExaminacion = fechaExaminacion;
        }

        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public DateOnly? FechaExaminacion { get; set; }
    }
}
