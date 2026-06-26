namespace Monki_Api.Dto
{
    public class ResponseDto<T>
    {
        public bool funciono { get; set; }
        public string mensaje { get; set; }
        public T objeto { get; set; }
    }
}
