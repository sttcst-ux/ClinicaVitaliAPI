using ClinicaVitali.DTOs;
using ClinicaVitali.Services;

namespace ClinicaVitali.Tests
{
    public class MedicoServiceTests
    {
        [Fact]
        public async Task CrearYBuscarPorId_DeberiaRetornarMedico()
        {
            var service = new MedicoService(new FakeJsonStorageService());
            var dto = new MedicoCreateDto
            {
                Nombre = "Dr. Luis Mora",
                CedulaProfesional = "MED-9001",
                Especialidad = "Cardiología",
                Telefono = "8700-1234",
                Correo = "luis.mora@clinicavitali.cr",
                HorarioConsulta = "Lunes a Jueves 9:00 - 17:00",
                Estado = "Activo"
            };

            var creado = await service.CrearAsync(dto);
            var buscado = await service.ObtenerPorIdAsync(creado.Datos!.Id);

            Assert.True(creado.Exito);
            Assert.NotNull(buscado);
            Assert.Equal("Cardiología", buscado.Especialidad);
        }

        [Fact]
        public async Task ActualizarAsync_PutParcial_SoloDebeModificarHorario()
        {
            var service = new MedicoService(new FakeJsonStorageService());
            await service.CrearAsync(new MedicoCreateDto
            {
                Nombre = "Dr. Luis Mora",
                CedulaProfesional = "MED-9001",
                Especialidad = "Cardiología",
                Telefono = "8700-1234",
                Correo = "luis.mora@clinicavitali.cr",
                HorarioConsulta = "Mañanas",
                Estado = "Activo"
            });

            var resultado = await service.ActualizarAsync(1, new MedicoUpdateDto
            {
                HorarioConsulta = "Lunes a Viernes 7:00 - 15:00"
            });

            Assert.True(resultado.Exito);
            Assert.Equal("Lunes a Viernes 7:00 - 15:00", resultado.Datos!.HorarioConsulta);
            Assert.Equal("Dr. Luis Mora", resultado.Datos.Nombre);
            Assert.Equal("Activo", resultado.Datos.Estado);
        }
    }
}