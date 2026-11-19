using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ClinicaVitali.DTOs
{
    public class PacienteCreateDto
    {
        [JsonPropertyName("nombre")]
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(120, MinimumLength = 2)]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("cedula")]
        [Required(ErrorMessage = "La cédula es obligatoria.")]
        [StringLength(30, MinimumLength = 5)]
        public string Cedula { get; set; } = string.Empty;

        [JsonPropertyName("fecha_nacimiento")]
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        public DateTime FechaNacimiento { get; set; }

        [JsonPropertyName("genero")]
        [Required(ErrorMessage = "El género es obligatorio.")]
        [RegularExpression("^(Masculino|Femenino|Otro)$", ErrorMessage = "El género debe ser: Masculino, Femenino u Otro.")]
        public string Genero { get; set; } = string.Empty;

        [JsonPropertyName("direccion")]
        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(250)]
        public string Direccion { get; set; } = string.Empty;

        [JsonPropertyName("telefono")]
        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20, MinimumLength = 8)]
        public string Telefono { get; set; } = string.Empty;

        [JsonPropertyName("correo")]
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        public string Correo { get; set; } = string.Empty;

        [JsonPropertyName("estado_clinico")]
        [Required(ErrorMessage = "El estado clínico es obligatorio.")]
        [StringLength(200)]
        public string EstadoClinico { get; set; } = string.Empty;
    }

    public class PacienteUpdateDto
    {
        [JsonPropertyName("nombre")]
        [StringLength(120, MinimumLength = 2)]
        public string? Nombre { get; set; }

        [JsonPropertyName("cedula")]
        [StringLength(30, MinimumLength = 5)]
        public string? Cedula { get; set; }

        [JsonPropertyName("fecha_nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [JsonPropertyName("genero")]
        [RegularExpression("^(Masculino|Femenino|Otro)$", ErrorMessage = "El género debe ser: Masculino, Femenino u Otro.")]
        public string? Genero { get; set; }

        [JsonPropertyName("direccion")]
        [StringLength(250)]
        public string? Direccion { get; set; }

        [JsonPropertyName("telefono")]
        [StringLength(20, MinimumLength = 8)]
        public string? Telefono { get; set; }

        [JsonPropertyName("correo")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        public string? Correo { get; set; }

        [JsonPropertyName("estado_clinico")]
        [StringLength(200)]
        public string? EstadoClinico { get; set; }
    }
}