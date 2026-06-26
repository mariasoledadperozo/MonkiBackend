using Monki_Api.Models;
using Monki_Api.Service;
using Xunit;

namespace Monki_Api.Tests.Service
{
    public class SpacedRepetitionServiceTests
    {
        private readonly SpacedRepetitionService _sut = new();
        private static TarjetaModel CrearTarjeta(
            int vecesRevisada = 0,
            int intervalo = 1,
            float facilidad = 2.5f,
            DateOnly? fechaExaminacion = null)
        {
            return new TarjetaModel
            {
                VecesRevisada = vecesRevisada,
                Intervalo = intervalo,
                Facilidad = facilidad,
                ProximaRevision = DateTime.UtcNow,
                Mazo = new MazoModel { fechaExaminacion = fechaExaminacion }
            };
        }
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void Revisar_CalificacionBaja_ResetIntervaloA1(int calificacion)
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 5, intervalo: 10);

            var resultado = _sut.Revisar(tarjeta, calificacion);

            Assert.Equal(1, resultado.Intervalo);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void Revisar_CalificacionBaja_ReduceFacilidad(int calificacion)
        {
            var tarjeta = CrearTarjeta(facilidad: 2.5f);

            var resultado = _sut.Revisar(tarjeta, calificacion);

            Assert.Equal(2.3f, resultado.Facilidad, precision: 4);
        }

        [Fact]
        public void Revisar_CalificacionBaja_FacilidadNoBajaDe1_3()
        {
            var tarjeta = CrearTarjeta(facilidad: 1.35f);

            var resultado = _sut.Revisar(tarjeta, calificacion: 1);

            Assert.Equal(1.3f, resultado.Facilidad, precision: 4);
        }
        [Fact]
        public void Revisar_CalificacionAlta_PrimeraRevision_IntervaloEs1()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 0, intervalo: 1);

            var resultado = _sut.Revisar(tarjeta, calificacion: 4);

            Assert.Equal(1, resultado.Intervalo);
        }

        [Fact]
        public void Revisar_CalificacionAlta_SegundaRevision_IntervaloEs3()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 1, intervalo: 1);

            var resultado = _sut.Revisar(tarjeta, calificacion: 4);

            Assert.Equal(3, resultado.Intervalo);
        }

        [Fact]
        public void Revisar_CalificacionAlta_TerceraRevisionEnAdelante_IntervaloEsIntervaloXFacilidad()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 2, intervalo: 6, facilidad: 2.5f);

            var resultado = _sut.Revisar(tarjeta, calificacion: 5);

            Assert.Equal(15, resultado.Intervalo);
        }
        [Fact]
        public void Revisar_CalificacionPerfecta_AumentaFacilidad()
        {
            var tarjeta = CrearTarjeta(facilidad: 2.5f);

            var resultado = _sut.Revisar(tarjeta, calificacion: 5);

            Assert.Equal(2.6f, resultado.Facilidad, precision: 4);
        }

        [Fact]
        public void Revisar_Calificacion3_ReduceLevementeFacilidad()
        {
            var tarjeta = CrearTarjeta(facilidad: 2.5f);

            var resultado = _sut.Revisar(tarjeta, calificacion: 3);

            Assert.Equal(2.44f, resultado.Facilidad, precision: 4);
        }

        [Fact]
        public void Revisar_CalificacionAlta_FacilidadNoBajaDe1_3()
        {
            var tarjeta = CrearTarjeta(facilidad: 1.3f);

            var resultado = _sut.Revisar(tarjeta, calificacion: 3);

            Assert.Equal(1.3f, resultado.Facilidad, precision: 4);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(4)]
        public void Revisar_SiempreIncrementaVecesRevisada(int calificacion)
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 3);

            var resultado = _sut.Revisar(tarjeta, calificacion);

            Assert.Equal(4, resultado.VecesRevisada);
        }
        [Fact]
        public void Revisar_EstableceProximaRevisionEnFuturo()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 0);
            var ahora = DateTime.UtcNow;

            var resultado = _sut.Revisar(tarjeta, calificacion: 4);

            Assert.True(resultado.ProximaRevision >= ahora.AddDays(resultado.Intervalo - 1));
            Assert.True(resultado.ProximaRevision <= ahora.AddDays(resultado.Intervalo + 1));
        }
        [Fact]
        public void Revisar_SinFechaExaminacion_NoComprime()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 2, intervalo: 6, facilidad: 2.5f);

            var resultado = _sut.Revisar(tarjeta, calificacion: 5);

            Assert.Equal(15, resultado.Intervalo);
        }

        [Fact]
        public void Revisar_FechaExaminacionMuyLejos_UrgenciaMaxima_NoComprimeMucho()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 2, intervalo: 6, facilidad: 2.5f);
            tarjeta.Mazo.fechaExaminacion = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(60));

            var resultado = _sut.Revisar(tarjeta, calificacion: 5);

            Assert.Equal(15, resultado.Intervalo);
        }

        [Fact]
        public void Revisar_FechaExaminacionEn15Dias_ComprimeIntervaloAMitad()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 2, intervalo: 6, facilidad: 2.5f);
            tarjeta.Mazo.fechaExaminacion = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(15));

            var resultado = _sut.Revisar(tarjeta, calificacion: 5);

            Assert.Equal(7, resultado.Intervalo);
        }

        [Fact]
        public void Revisar_FechaExaminacionInminente_UrgenciaMinima_IntervaloMinimo1()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 2, intervalo: 6, facilidad: 2.5f);
            tarjeta.Mazo.fechaExaminacion = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

            var resultado = _sut.Revisar(tarjeta, calificacion: 5);

            Assert.Equal(1, resultado.Intervalo);
        }

        [Fact]
        public void Revisar_FechaExaminacionHoy_IntervaloMinimo1()
        {
            var tarjeta = CrearTarjeta(vecesRevisada: 2, intervalo: 6, facilidad: 2.5f);
            tarjeta.Mazo.fechaExaminacion = DateOnly.FromDateTime(DateTime.UtcNow);

            var resultado = _sut.Revisar(tarjeta, calificacion: 5);

            Assert.True(resultado.Intervalo >= 1);
        }
    }
}