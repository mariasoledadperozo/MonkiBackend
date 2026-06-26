namespace Monki_Api.Dto.Tarjeta
{
    public class CrearTarjetaDto
    {
        public CrearTarjetaDto()
        {
        }

        public CrearTarjetaDto(int mazoId, string frente, string reverso, string? foto)
        {
            MazoId = mazoId;
            Frente = frente;
            Reverso = reverso;
            Foto = foto;
        }

        public int MazoId { get; set; }
        public string Frente { get; set; }
        public string Reverso { get; set; }
        public string? Foto { get; set; }
    }
}
