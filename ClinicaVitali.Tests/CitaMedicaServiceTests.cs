using ClinicaVitali.DTOs;
using ClinicaVitali.Services;

namespace ClinicaVitali.Tests
{
    public class CitaMedicaServiceTests
    {
        [Fact]
        public async Task CrearAsync_DeberiaFallarSiPacienteNoExiste()
        {
            var storage = new FakeJsonStorageService();
            var citaService = new CitaMedicaService(storage);

            var resultado = await citaService.CrearAsync(new CitaMedicaCreateDto
            {
                IdPaciente = 99,
                IdMedico = 1,
                Fecha = DateTime.Today.AddDays(1),
                Hora = "10:00",
                Especialidad = "General",
                Estado = "Pendiente"
            });

            Assert.False(resultado.Exito);
            Assert.Equal(404, resultado.StatusCode);
        }

        [Fact]
        public async Task CrearYActualizarCita_DeberiaFuncionarConPutParcial()
        {
            var storage = new FakeJsonStorageService();
            var pacienteService = new PacienteService(storage);
            var medicoService = new MedicoService(storage);
            var citaService = new CitaMedicaService(storage);

            await pacienteService.CrearAsync(new PacienteCreateDto
            {
                Nombre = "Carlos Rojas",
                Cedula = "1-1456-0789",
                FechaNacimiento = new DateTime(1998, 5, 14),
                Genero = "Masculino",
                Direccion = "San José",
                Telefono = "8844-5566",
                Correo = "carlos@correo.com",
                EstadoClinico = "Control"
            });

            await medicoService.CrearAsync(new MedicoCreateDto
            {
                Nombre = "Dra. Laura Méndez",
                CedulaProfesional = "MED-10452",
                Especialidad = "Medicina General",
                Telefono = "8811-2233",
                Correo = "laura@clinicavitali.cr",
                HorarioConsulta = "8:00 - 16:00",
                Estado = "Activo"
            });

            var creada = await citaService.CrearAsync(new CitaMedicaCreateDto
            {
                IdPaciente = 1,
                IdMedico = 1,
                Fecha = new DateTime(2026, 12, 5),
                Hora = "09:30",
                Especialidad = "Medicina General",
                Estado = "Pendiente"
            });

            var actualizada = await citaService.ActualizarAsync(1, new CitaMedicaUpdateDto
            {
                Estado = "Confirmada"
            });

            Assert.True(creada.Exito);
            Assert.True(actualizada.Exito);
            Assert.Equal("Confirmada", actualizada.Datos!.Estado);
            Assert.Equal("09:30", actualizada.Datos.Hora);
        }
    }
}