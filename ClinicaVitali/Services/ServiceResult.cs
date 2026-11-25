namespace ClinicaVitali.Services
{
    public class ServiceResult<T>
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int StatusCode { get; set; } = 200;
        public T? Datos { get; set; }

        public static ServiceResult<T> Ok(T datos, string mensaje = "Operación exitosa.", int statusCode = 200) =>
            new() { Exito = true, Datos = datos, Mensaje = mensaje, StatusCode = statusCode };

        public static ServiceResult<T> Error(string mensaje, int statusCode = 400) =>
            new() { Exito = false, Mensaje = mensaje, StatusCode = statusCode };
    }
}