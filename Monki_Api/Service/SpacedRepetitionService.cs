using Monki_Api.Models;

namespace Monki_Api.Service
{
    public class SpacedRepetitionService
    {
        public TarjetaModel Revisar(TarjetaModel tarjeta, int calificacion)
        {
            if (calificacion < 3)
            {
                tarjeta.Intervalo = 1;
                tarjeta.Facilidad = Math.Max(1.3f, tarjeta.Facilidad - 0.2f);
            }
            else
            {
                tarjeta.Intervalo = tarjeta.VecesRevisada switch
                {
                    0 => 1,
                    1 => 3,
                    _ => (int)(tarjeta.Intervalo * tarjeta.Facilidad)
                };

                tarjeta.Facilidad += 0.1f - (5 - calificacion) * 0.08f;
                tarjeta.Facilidad = Math.Max(1.3f, tarjeta.Facilidad);
            }

            if (tarjeta.Mazo.fechaExaminacion.HasValue)
            {
                var diasHastaExamen = tarjeta.Mazo.fechaExaminacion.Value.DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;

                float urgencia = diasHastaExamen / 30f; 
                urgencia = Math.Clamp(urgencia, 0.1f, 1.0f);

                tarjeta.Intervalo = Math.Max(1, (int)(tarjeta.Intervalo * urgencia));
            }

            tarjeta.VecesRevisada++;
            tarjeta.ProximaRevision = DateTime.UtcNow.AddDays(tarjeta.Intervalo);


            return tarjeta;
        }
    }
}

