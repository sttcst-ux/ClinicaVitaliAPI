using System.Collections.Concurrent;
using System.Text.Json;

namespace ClinicaVitali.Services
{
    public interface IJsonStorageService
    {
        Task<List<T>> LeerAsync<T>(string nombreArchivo);
        Task GuardarAsync<T>(string nombreArchivo, List<T> datos);
    }

    public class JsonStorageService : IJsonStorageService
    {
        private readonly string _dataFolder;
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public JsonStorageService(IWebHostEnvironment env)
        {
            _dataFolder = Path.Combine(env.ContentRootPath, "Data");
            if (!Directory.Exists(_dataFolder))
            {
                Directory.CreateDirectory(_dataFolder);
            }
        }

        private SemaphoreSlim ObtenerLock(string nombreArchivo) =>
            _locks.GetOrAdd(nombreArchivo, _ => new SemaphoreSlim(1, 1));

        public async Task<List<T>> LeerAsync<T>(string nombreArchivo)
        {
            var ruta = Path.Combine(_dataFolder, nombreArchivo);
            var semaforo = ObtenerLock(nombreArchivo);

            await semaforo.WaitAsync();
            try
            {
                if (!File.Exists(ruta))
                {
                    await File.WriteAllTextAsync(ruta, "[]");
                    return new List<T>();
                }

                var contenido = await File.ReadAllTextAsync(ruta);
                if (string.IsNullOrWhiteSpace(contenido))
                {
                    return new List<T>();
                }

                return JsonSerializer.Deserialize<List<T>>(contenido, _jsonOptions) ?? new List<T>();
            }
            finally
            {
                semaforo.Release();
            }
        }

        public async Task GuardarAsync<T>(string nombreArchivo, List<T> datos)
        {
            var ruta = Path.Combine(_dataFolder, nombreArchivo);
            var semaforo = ObtenerLock(nombreArchivo);

            await semaforo.WaitAsync();
            try
            {
                var json = JsonSerializer.Serialize(datos, _jsonOptions);
                await File.WriteAllTextAsync(ruta, json);
            }
            finally
            {
                semaforo.Release();
            }
        }
    }
}