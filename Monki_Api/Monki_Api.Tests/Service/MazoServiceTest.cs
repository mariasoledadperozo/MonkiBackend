using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Monki_Api.Data;
using Monki_Api.Service;
using Xunit;

namespace Monki_Api.Tests.Service
{
    public class MazoServiceTest
    {
        private readonly MazoService _service;
        private readonly MonkiContext _context;

        public MazoServiceTest()        
        {
            var options = new DbContextOptionsBuilder<MonkiContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;
            _context = new MonkiContext(options);
            _service = new MazoService(_context);
        }

        [Fact]
        public async Task AgregarMazo_CasoInvalido_UsuarioNoExiste()
        {
            var service = new MazoService();
            var result = await service.AddMazoByDefault("usuarioInvalido", "BOE");
            Assert.NotNull(result);
            Assert.False(result.funciono);
            Assert.Equal("El usuario no existe", result.mensaje);
        }

        [Fact]
        public async Task AgregarMazo_CasoInvalido_MazoNoExiste()
        {
            var service = new MazoService();
            var result = await service.AddMazoByDefault("usuarioValido", "mazoInvalido");
            Assert.NotNull(result);
            Assert.False(result.funciono);
            Assert.Equal("El mazo no existe", result.mensaje);
        }

        [Fact]
        public async Task AgregarMazo_CasoValido_MazoAgregado()
        {
            var service = new MazoService();
            var result = await service.AddMazoByDefault("usuarioValido", "BOE");
            Assert.NotNull(result);
            Assert.True(result.funciono);
            Assert.Equal("Mazo agregado correctamente", result.mensaje);
        }

    }
}
