using System.Text.Json;
using ClinicaVitali.Services;

namespace ClinicaVitali.Tests
{
    public class FakeJsonStorageService : IJsonStorageService
    {
        private readonly Dictionary<string, string> _archivos = new();

        public Task<List<T>> LeerAsync<T>(string nombreArchivo)
        {
            if (!_archivos.TryGetValue(nombreArchivo, out var json))
            {
                return Task.FromResult(new List<T>());
            }

            var datos = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            return Task.FromResult(datos);
        }

        public Task GuardarAsync<T>(string nombreArchivo, List<T> datos)
        {
            _archivos[nombreArchivo] = JsonSerializer.Serialize(datos);
            return Task.CompletedTask;
        }
    }
}