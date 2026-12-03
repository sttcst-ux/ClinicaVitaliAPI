using ClinicaVitali.DTOs;
using ClinicaVitali.Models;
using ClinicaVitali.Services.Interfaces;
using MySqlConnector;

namespace ClinicaVitali.Services.MySql
{
    public class MySqlPacienteService : IPacienteService
    {
        private readonly string _connectionString;

        public MySqlPacienteService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'MySqlConnection'.");
        }

        private static Paciente MapearPaciente(MySqlDataReader reader) => new()
        {
            Id = reader.GetInt32("id"),
            Nombre = reader.GetString("nombre"),
            Cedula = reader.GetString("cedula"),
            FechaNacimiento = reader.GetDateTime("fecha_nacimiento"),
            Genero = reader.GetString("genero"),
            Direccion = reader.GetString("direccion"),
            Telefono = reader.GetString("telefono"),
            Correo = reader.GetString("correo"),
            EstadoClinico = reader.GetString("estado_clinico"),
            FechaRegistro = reader.GetDateTime("fecha_registro")
        };

        public async Task<List<Paciente>> ObtenerTodosAsync()
        {
            var lista = new List<Paciente>();
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT * FROM pacientes ORDER BY id;";
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(MapearPaciente(reader));
            }

            return lista;
        }

        public async Task<Paciente?> ObtenerPorIdAsync(int id)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT * FROM pacientes WHERE id = @id LIMIT 1;";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapearPaciente(reader) : null;
        }

        public async Task<Paciente?> ObtenerPorCedulaAsync(string cedula)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT * FROM pacientes WHERE LOWER(cedula) = LOWER(@cedula) LIMIT 1;";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cedula", cedula.Trim());

            await using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapearPaciente(reader) : null;
        }

        public async Task<ServiceResult<Paciente>> CrearAsync(PacienteCreateDto dto)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string checkSql = "SELECT COUNT(*) FROM pacientes WHERE LOWER(cedula) = LOWER(@cedula);";
            await using (var checkCmd = new MySqlCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@cedula", dto.Cedula.Trim());
                if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0)
                {
                    return ServiceResult<Paciente>.Error(
                        $"Ya existe un paciente registrado con la cédula {dto.Cedula}.", 409);
                }
            }

            var fechaRegistro = DateTime.Now;
            const string insertSql = @"
                INSERT INTO pacientes (nombre, cedula, fecha_nacimiento, genero, direccion, telefono, correo, estado_clinico, fecha_registro)
                VALUES (@nombre, @cedula, @fecha_nacimiento, @genero, @direccion, @telefono, @correo, @estado_clinico, @fecha_registro);";

            await using var cmd = new MySqlCommand(insertSql, conn);
            cmd.Parameters.AddWithValue("@nombre", dto.Nombre.Trim());
            cmd.Parameters.AddWithValue("@cedula", dto.Cedula.Trim());
            cmd.Parameters.AddWithValue("@fecha_nacimiento", dto.FechaNacimiento.Date);
            cmd.Parameters.AddWithValue("@genero", dto.Genero);
            cmd.Parameters.AddWithValue("@direccion", dto.Direccion.Trim());
            cmd.Parameters.AddWithValue("@telefono", dto.Telefono.Trim());
            cmd.Parameters.AddWithValue("@correo", dto.Correo.Trim());
            cmd.Parameters.AddWithValue("@estado_clinico", dto.EstadoClinico.Trim());
            cmd.Parameters.AddWithValue("@fecha_registro", fechaRegistro);

            await cmd.ExecuteNonQueryAsync();
            int nuevoId = (int)cmd.LastInsertedId;

            var creado = new Paciente
            {
                Id = nuevoId,
                Nombre = dto.Nombre.Trim(),
                Cedula = dto.Cedula.Trim(),
                FechaNacimiento = dto.FechaNacimiento.Date,
                Genero = dto.Genero,
                Direccion = dto.Direccion.Trim(),
                Telefono = dto.Telefono.Trim(),
                Correo = dto.Correo.Trim(),
                EstadoClinico = dto.EstadoClinico.Trim(),
                FechaRegistro = fechaRegistro
            };

            return ServiceResult<Paciente>.Ok(creado, "Paciente registrado correctamente.", 201);
        }

        public async Task<ServiceResult<Paciente>> ActualizarAsync(int id, PacienteUpdateDto dto)
        {
            var paciente = await ObtenerPorIdAsync(id);
            if (paciente is null)
            {
                return ServiceResult<Paciente>.Error($"No se encontró un paciente con el ID {id}.", 404);
            }

            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            if (dto.Cedula is not null)
            {
                const string checkSql = "SELECT COUNT(*) FROM pacientes WHERE id <> @id AND LOWER(cedula) = LOWER(@cedula);";
                await using var checkCmd = new MySqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@id", id);
                checkCmd.Parameters.AddWithValue("@cedula", dto.Cedula.Trim());

                if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0)
                {
                    return ServiceResult<Paciente>.Error(
                        $"La cédula {dto.Cedula} ya está asignada a otro paciente.", 409);
                }

                paciente.Cedula = dto.Cedula.Trim();
            }

            // Modificar únicamente los valores que NO son nulos
            if (dto.Nombre is not null) paciente.Nombre = dto.Nombre.Trim();
            if (dto.FechaNacimiento is not null) paciente.FechaNacimiento = dto.FechaNacimiento.Value.Date;
            if (dto.Genero is not null) paciente.Genero = dto.Genero;
            if (dto.Direccion is not null) paciente.Direccion = dto.Direccion.Trim();
            if (dto.Telefono is not null) paciente.Telefono = dto.Telefono.Trim();
            if (dto.Correo is not null) paciente.Correo = dto.Correo.Trim();
            if (dto.EstadoClinico is not null) paciente.EstadoClinico = dto.EstadoClinico.Trim();

            const string updateSql = @"
                UPDATE pacientes
                SET nombre = @nombre,
                    cedula = @cedula,
                    fecha_nacimiento = @fecha_nacimiento,
                    genero = @genero,
                    direccion = @direccion,
                    telefono = @telefono,
                    correo = @correo,
                    estado_clinico = @estado_clinico
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(updateSql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", paciente.Nombre);
            cmd.Parameters.AddWithValue("@cedula", paciente.Cedula);
            cmd.Parameters.AddWithValue("@fecha_nacimiento", paciente.FechaNacimiento.Date);
            cmd.Parameters.AddWithValue("@genero", paciente.Genero);
            cmd.Parameters.AddWithValue("@direccion", paciente.Direccion);
            cmd.Parameters.AddWithValue("@telefono", paciente.Telefono);
            cmd.Parameters.AddWithValue("@correo", paciente.Correo);
            cmd.Parameters.AddWithValue("@estado_clinico", paciente.EstadoClinico);

            await cmd.ExecuteNonQueryAsync();

            return ServiceResult<Paciente>.Ok(paciente, "Paciente actualizado correctamente.");
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "DELETE FROM pacientes WHERE id = @id;";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}