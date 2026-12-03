using ClinicaVitali.DTOs;
using ClinicaVitali.Models;
using ClinicaVitali.Services.Interfaces;
using MySqlConnector;

namespace ClinicaVitali.Services.MySql
{
    public class MySqlCitaMedicaService : ICitaMedicaService
    {
        private readonly string _connectionString;

        public MySqlCitaMedicaService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'MySqlConnection'.");
        }

        private static CitaMedica MapearCita(MySqlDataReader reader) => new()
        {
            Id = reader.GetInt32("id"),
            IdPaciente = reader.GetInt32("id_paciente"),
            IdMedico = reader.GetInt32("id_medico"),
            Fecha = reader.GetDateTime("fecha"),
            Hora = reader.GetString("hora"),
            Especialidad = reader.GetString("especialidad"),
            Estado = reader.GetString("estado")
        };

        public async Task<List<CitaMedica>> ObtenerTodosAsync()
        {
            var lista = new List<CitaMedica>();
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT * FROM citas_medicas ORDER BY id;";
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(MapearCita(reader));
            }

            return lista;
        }

        public async Task<CitaMedica?> ObtenerPorIdAsync(int id)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT * FROM citas_medicas WHERE id = @id LIMIT 1;";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapearCita(reader) : null;
        }

        public async Task<ServiceResult<CitaMedica>> CrearAsync(CitaMedicaCreateDto dto)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string checkPacienteSql = "SELECT COUNT(*) FROM pacientes WHERE id = @id_paciente;";
            await using (var pCmd = new MySqlCommand(checkPacienteSql, conn))
            {
                pCmd.Parameters.AddWithValue("@id_paciente", dto.IdPaciente);
                if (Convert.ToInt32(await pCmd.ExecuteScalarAsync()) == 0)
                {
                    return ServiceResult<CitaMedica>.Error(
                        $"No existe un paciente con el ID {dto.IdPaciente}.", 404);
                }
            }

            const string checkMedicoSql = "SELECT estado FROM medicos WHERE id = @id_medico LIMIT 1;";
            await using (var mCmd = new MySqlCommand(checkMedicoSql, conn))
            {
                mCmd.Parameters.AddWithValue("@id_medico", dto.IdMedico);
                var estadoMedico = await mCmd.ExecuteScalarAsync() as string;

                if (estadoMedico is null)
                {
                    return ServiceResult<CitaMedica>.Error(
                        $"No existe un médico con el ID {dto.IdMedico}.", 404);
                }

                if (estadoMedico == "Inactivo")
                {
                    return ServiceResult<CitaMedica>.Error(
                        "No se puede agendar una cita con un médico inactivo.", 400);
                }
            }

            const string checkChoqueSql = @"
                SELECT COUNT(*) FROM citas_medicas
                WHERE id_medico = @id_medico AND fecha = @fecha AND hora = @hora AND estado <> 'Cancelada';";
            await using (var cCmd = new MySqlCommand(checkChoqueSql, conn))
            {
                cCmd.Parameters.AddWithValue("@id_medico", dto.IdMedico);
                cCmd.Parameters.AddWithValue("@fecha", dto.Fecha.Date);
                cCmd.Parameters.AddWithValue("@hora", dto.Hora);

                if (Convert.ToInt32(await cCmd.ExecuteScalarAsync()) > 0)
                {
                    return ServiceResult<CitaMedica>.Error(
                        "El médico ya tiene una cita programada en esa fecha y hora.", 409);
                }
            }

            const string insertSql = @"
                INSERT INTO citas_medicas (id_paciente, id_medico, fecha, hora, especialidad, estado)
                VALUES (@id_paciente, @id_medico, @fecha, @hora, @especialidad, @estado);";

            await using var cmd = new MySqlCommand(insertSql, conn);
            cmd.Parameters.AddWithValue("@id_paciente", dto.IdPaciente);
            cmd.Parameters.AddWithValue("@id_medico", dto.IdMedico);
            cmd.Parameters.AddWithValue("@fecha", dto.Fecha.Date);
            cmd.Parameters.AddWithValue("@hora", dto.Hora);
            cmd.Parameters.AddWithValue("@especialidad", dto.Especialidad.Trim());
            cmd.Parameters.AddWithValue("@estado", dto.Estado);

            await cmd.ExecuteNonQueryAsync();
            int nuevoId = (int)cmd.LastInsertedId;

            var creada = new CitaMedica
            {
                Id = nuevoId,
                IdPaciente = dto.IdPaciente,
                IdMedico = dto.IdMedico,
                Fecha = dto.Fecha.Date,
                Hora = dto.Hora,
                Especialidad = dto.Especialidad.Trim(),
                Estado = dto.Estado
            };

            return ServiceResult<CitaMedica>.Ok(creada, "Cita médica registrada correctamente.", 201);
        }

        public async Task<ServiceResult<CitaMedica>> ActualizarAsync(int id, CitaMedicaUpdateDto dto)
        {
            var cita = await ObtenerPorIdAsync(id);
            if (cita is null)
            {
                return ServiceResult<CitaMedica>.Error($"No se encontró una cita médica con el ID {id}.", 404);
            }

            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            if (dto.IdPaciente is not null)
            {
                const string checkPacienteSql = "SELECT COUNT(*) FROM pacientes WHERE id = @id_paciente;";
                await using var pCmd = new MySqlCommand(checkPacienteSql, conn);
                pCmd.Parameters.AddWithValue("@id_paciente", dto.IdPaciente.Value);

                if (Convert.ToInt32(await pCmd.ExecuteScalarAsync()) == 0)
                {
                    return ServiceResult<CitaMedica>.Error(
                        $"No existe un paciente con el ID {dto.IdPaciente.Value}.", 404);
                }

                cita.IdPaciente = dto.IdPaciente.Value;
            }

            if (dto.IdMedico is not null)
            {
                const string checkMedicoSql = "SELECT estado FROM medicos WHERE id = @id_medico LIMIT 1;";
                await using var mCmd = new MySqlCommand(checkMedicoSql, conn);
                mCmd.Parameters.AddWithValue("@id_medico", dto.IdMedico.Value);
                var estadoMedico = await mCmd.ExecuteScalarAsync() as string;

                if (estadoMedico is null)
                {
                    return ServiceResult<CitaMedica>.Error(
                        $"No existe un médico con el ID {dto.IdMedico.Value}.", 404);
                }

                if (estadoMedico == "Inactivo")
                {
                    return ServiceResult<CitaMedica>.Error(
                        "No se puede asignar la cita a un médico inactivo.", 400);
                }

                cita.IdMedico = dto.IdMedico.Value;
            }

            // Modificar únicamente los valores que NO son nulos
            if (dto.Fecha is not null) cita.Fecha = dto.Fecha.Value.Date;
            if (dto.Hora is not null) cita.Hora = dto.Hora;
            if (dto.Especialidad is not null) cita.Especialidad = dto.Especialidad.Trim();
            if (dto.Estado is not null) cita.Estado = dto.Estado;

            const string updateSql = @"
                UPDATE citas_medicas
                SET id_paciente = @id_paciente,
                    id_medico = @id_medico,
                    fecha = @fecha,
                    hora = @hora,
                    especialidad = @especialidad,
                    estado = @estado
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(updateSql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@id_paciente", cita.IdPaciente);
            cmd.Parameters.AddWithValue("@id_medico", cita.IdMedico);
            cmd.Parameters.AddWithValue("@fecha", cita.Fecha.Date);
            cmd.Parameters.AddWithValue("@hora", cita.Hora);
            cmd.Parameters.AddWithValue("@especialidad", cita.Especialidad);
            cmd.Parameters.AddWithValue("@estado", cita.Estado);

            await cmd.ExecuteNonQueryAsync();

            return ServiceResult<CitaMedica>.Ok(cita, "Cita médica actualizada correctamente.");
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "DELETE FROM citas_medicas WHERE id = @id;";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}