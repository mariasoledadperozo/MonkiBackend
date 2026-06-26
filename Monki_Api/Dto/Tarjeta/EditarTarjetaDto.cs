namespace Monki_Api.Dto.Tarjeta
{
    public class EditarTarjetaDto
    {
        public EditarTarjetaDto()
        {
        }

        public EditarTarjetaDto(string frente, string reverso, string? foto)
        {
            this.frente = frente;
            this.reverso = reverso;
            this.foto = foto;
        }

        public string frente { get; set; }
        public string reverso { get; set; }
        public string? foto { get; set; } = null;
    }
}
