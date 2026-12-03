using ClinicaVitali.DTOs;
using ClinicaVitali.Services;

namespace ClinicaVitali.Tests
{
    public class PacienteServiceTests
    {
        private static PacienteCreateDto CrearDtoEjemplo(string cedula = "1-1111-1111") => new()
        {
            Nombre = "Ana Gómez",
            Cedula = cedula,
            FechaNacimiento = new DateTime(1995, 3, 15),
            Genero = "Femenino",
            Direccion = "Heredia Centro",
            Telefono = "8888-1111",
            Correo = "ana.gomez@correo.com",
            EstadoClinico = "Estable"
        };

        [Fact]
        public async Task CrearAsync_DeberiaRegistrarPacienteConIdUno()
        {
            var service = new PacienteService(new FakeJsonStorageService());

            var resultado = await service.CrearAsync(CrearDtoEjemplo());

            Assert.True(resultado.Exito);
            Assert.Equal(201, resultado.StatusCode);
            Assert.NotNull(resultado.Datos);
            Assert.Equal(1, resultado.Datos.Id);
        }

        [Fact]
        public async Task CrearAsync_DeberiaRechazarCedulaDuplicada()
        {
            var service = new PacienteService(new FakeJsonStorageService());
            await service.CrearAsync(CrearDtoEjemplo("1-2222-3333"));

            var duplicado = await service.CrearAsync(CrearDtoEjemplo("1-2222-3333"));

            Assert.False(duplicado.Exito);
            Assert.Equal(409, duplicado.StatusCode);
        }

        [Fact]
        public async Task ObtenerPorCedulaAsync_DeberiaRetornarPacienteExistente()
        {
            var service = new PacienteService(new FakeJsonStorageService());
            await service.CrearAsync(CrearDtoEjemplo("2-0456-0789"));

            var encontrado = await service.ObtenerPorCedulaAsync("2-0456-0789");

            Assert.NotNull(encontrado);
            Assert.Equal("Ana Gómez", encontrado.Nombre);
        }

        [Fact]
        public async Task ActualizarAsync_PutParcial_SoloDebeModificarValoresNoNulos()
        {
            var service = new PacienteService(new FakeJsonStorageService());
            await service.CrearAsync(CrearDtoEjemplo());

            var updateDto = new PacienteUpdateDto
            {
                Telefono = "8999-0000",
                EstadoClinico = "En recuperación"
            };

            var resultado = await service.ActualizarAsync(1, updateDto);

            Assert.True(resultado.Exito);
            Assert.Equal("8999-0000", resultado.Datos!.Telefono);
            Assert.Equal("En recuperación", resultado.Datos.EstadoClinico);
            // Verificar que los valores nulos NO modificaron los datos previos
            Assert.Equal("Ana Gómez", resultado.Datos.Nombre);
            Assert.Equal("1-1111-1111", resultado.Datos.Cedula);
            Assert.Equal("ana.gomez@correo.com", resultado.Datos.Correo);
        }

        [Fact]
        public async Task EliminarAsync_DeberiaEliminarPacienteExistente()
        {
            var service = new PacienteService(new FakeJsonStorageService());
            await service.CrearAsync(CrearDtoEjemplo());

            var eliminado = await service.EliminarAsync(1);
            var lista = await service.ObtenerTodosAsync();

            Assert.True(eliminado);
            Assert.Empty(lista);
        }
    }
}