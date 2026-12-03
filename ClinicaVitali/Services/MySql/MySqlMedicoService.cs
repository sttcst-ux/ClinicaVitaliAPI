using ClinicaVitali.DTOs;
using ClinicaVitali.Models;
using ClinicaVitali.Services.Interfaces;
using MySqlConnector;

namespace ClinicaVitali.Services.MySql
{
    public class MySqlMedicoService : IMedicoService
    {
        private readonly string _connectionString;

        public MySqlMedicoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'MySqlConnection'.");
        }

        private static Medico MapearMedico(MySqlDataReader reader) => new()
        {
            Id = reader.GetInt32("id"),
            Nombre = reader.GetString("nombre"),
            CedulaProfesional = reader.GetString("cedula_profesional"),
            Especialidad = reader.GetString("especialidad"),
            Telefono = reader.GetString("telefono"),
            Correo = reader.GetString("correo"),
            HorarioConsulta = reader.GetString("horario_consulta"),
            Estado = reader.GetString("estado")
        };

        public async Task<List<Medico>> ObtenerTodosAsync()
        {
            var lista = new List<Medico>();
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT * FROM medicos ORDER BY id;";
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(MapearMedico(reader));
            }

            return lista;
        }

        public async Task<Medico?> ObtenerPorIdAsync(int id)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT * FROM medicos WHERE id = @id LIMIT 1;";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapearMedico(reader) : null;
        }

        public async Task<ServiceResult<Medico>> CrearAsync(MedicoCreateDto dto)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string checkSql = "SELECT COUNT(*) FROM medicos WHERE LOWER(cedula_profesional) = LOWER(@cedula_profesional);";
            await using (var checkCmd = new MySqlCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@cedula_profesional", dto.CedulaProfesional.Trim());
                if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0)
                {
                    return ServiceResult<Medico>.Error(
                        $"Ya existe un médico con la cédula profesional {dto.CedulaProfesional}.", 409);
                }
            }

            const string insertSql = @"
                INSERT INTO medicos (nombre, cedula_profesional, especialidad, telefono, correo, horario_consulta, estado)
                VALUES (@nombre, @cedula_profesional, @especialidad, @telefono, @correo, @horario_consulta, @estado);";

            await using var cmd = new MySqlCommand(insertSql, conn);
            cmd.Parameters.AddWithValue("@nombre", dto.Nombre.Trim());
            cmd.Parameters.AddWithValue("@cedula_profesional", dto.CedulaProfesional.Trim());
            cmd.Parameters.AddWithValue("@especialidad", dto.Especialidad.Trim());
            cmd.Parameters.AddWithValue("@telefono", dto.Telefono.Trim());
            cmd.Parameters.AddWithValue("@correo", dto.Correo.Trim());
            cmd.Parameters.AddWithValue("@horario_consulta", dto.HorarioConsulta.Trim());
            cmd.Parameters.AddWithValue("@estado", dto.Estado);

            await cmd.ExecuteNonQueryAsync();
            int nuevoId = (int)cmd.LastInsertedId;

            var creado = new Medico
            {
                Id = nuevoId,
                Nombre = dto.Nombre.Trim(),
                CedulaProfesional = dto.CedulaProfesional.Trim(),
                Especialidad = dto.Especialidad.Trim(),
                Telefono = dto.Telefono.Trim(),
                Correo = dto.Correo.Trim(),
                HorarioConsulta = dto.HorarioConsulta.Trim(),
                Estado = dto.Estado
            };

            return ServiceResult<Medico>.Ok(creado, "Médico registrado correctamente.", 201);
        }

        public async Task<ServiceResult<Medico>> ActualizarAsync(int id, MedicoUpdateDto dto)
        {
            var medico = await ObtenerPorIdAsync(id);
            if (medico is null)
            {
                return ServiceResult<Medico>.Error($"No se encontró un médico con el ID {id}.", 404);
            }

            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            if (dto.CedulaProfesional is not null)
            {
                const string checkSql = "SELECT COUNT(*) FROM medicos WHERE id <> @id AND LOWER(cedula_profesional) = LOWER(@cedula_profesional);";
                await using var checkCmd = new MySqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@id", id);
                checkCmd.Parameters.AddWithValue("@cedula_profesional", dto.CedulaProfesional.Trim());

                if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0)
                {
                    return ServiceResult<Medico>.Error(
                        $"La cédula profesional {dto.CedulaProfesional} ya pertenece a otro médico.", 409);
                }

                medico.CedulaProfesional = dto.CedulaProfesional.Trim();
            }

            // Modificar únicamente los valores que NO son nulos
            if (dto.Nombre is not null) medico.Nombre = dto.Nombre.Trim();
            if (dto.Especialidad is not null) medico.Especialidad = dto.Especialidad.Trim();
            if (dto.Telefono is not null) medico.Telefono = dto.Telefono.Trim();
            if (dto.Correo is not null) medico.Correo = dto.Correo.Trim();
            if (dto.HorarioConsulta is not null) medico.HorarioConsulta = dto.HorarioConsulta.Trim();
            if (dto.Estado is not null) medico.Estado = dto.Estado;

            const string updateSql = @"
                UPDATE medicos
                SET nombre = @nombre,
                    cedula_profesional = @cedula_profesional,
                    especialidad = @especialidad,
                    telefono = @telefono,
                    correo = @correo,
                    horario_consulta = @horario_consulta,
                    estado = @estado
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(updateSql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", medico.Nombre);
            cmd.Parameters.AddWithValue("@cedula_profesional", medico.CedulaProfesional);
            cmd.Parameters.AddWithValue("@especialidad", medico.Especialidad);
            cmd.Parameters.AddWithValue("@telefono", medico.Telefono);
            cmd.Parameters.AddWithValue("@correo", medico.Correo);
            cmd.Parameters.AddWithValue("@horario_consulta", medico.HorarioConsulta);
            cmd.Parameters.AddWithValue("@estado", medico.Estado);

            await cmd.ExecuteNonQueryAsync();

            return ServiceResult<Medico>.Ok(medico, "Médico actualizado correctamente.");
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "DELETE FROM medicos WHERE id = @id;";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}