namespace Monki_Api.Enums
{
    public static class MensajeExtension
    {
        public static string getMensaje(this Mensajes mensaje)
        {
            return mensaje switch
            {
                Mensajes.SesionCreada => "Sesion creada correctamente",
                Mensajes.SesionCerrada => "Sesion eliminada correctamente",
                Mensajes.Error => "Ha ocurrido un error. ",
                Mensajes.UsuarioNoEncontrado => "Usuario no encontrado",
                Mensajes.MazoEliminado => "El mazo ha sido eliminado correctamente",
                Mensajes.MazoNoEncontrado => "El mazo no ha sido encontrado",
                Mensajes.MazoVacio => "El usuario no tienes mazos",
                Mensajes.MazoCreado => "El mazo ha sido creado correctamente",
                Mensajes.MazoEncontrado => "El mazo ha sido encontrado correctamente",
                Mensajes.MazosObtenidos => "Los mazos han sido obtenidos correctamente",
                Mensajes.TarjetaCreada => "La tarjeta ha sido creada correctamente",
                Mensajes.TarjetasObtenidas => "Las tarjetas han sido obtenidas correctamente",
                Mensajes.TarjetasNoEncontradas => "Las tarjetas no han sido encontradas",
                Mensajes.TarjetaNoEncontrada => "La tarjeta no ha sido encontrada",
                Mensajes.TarjetaObtenida => "La tarjeta ha sido obtenida",
                Mensajes.TarjetaEliminada => "La tarjeta ha sido eliminada correctamente",
                _ => string.Empty,
            };
        }
    }
}
