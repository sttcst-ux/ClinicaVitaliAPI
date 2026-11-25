using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ClinicaVitali.DTOs
{
    public class MedicoCreateDto
    {
        [JsonPropertyName("nombre")]
        [Required(ErrorMessage = "El nombre del médico es obligatorio.")]
        [StringLength(120, MinimumLength = 2)]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("cedula_profesional")]
        [Required(ErrorMessage = "La cédula profesional es obligatoria.")]
        [StringLength(50)]
        public string CedulaProfesional { get; set; } = string.Empty;

        [JsonPropertyName("especialidad")]
        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [StringLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        [JsonPropertyName("telefono")]
        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20, MinimumLength = 8)]
        public string Telefono { get; set; } = string.Empty;

        [JsonPropertyName("correo")]
        [Required(ErrorMessage = "El correo institucional es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        public string Correo { get; set; } = string.Empty;

        [JsonPropertyName("horario_consulta")]
        [Required(ErrorMessage = "El horario de consulta es obligatorio.")]
        [StringLength(150)]
        public string HorarioConsulta { get; set; } = string.Empty;

        [JsonPropertyName("estado")]
        [Required(ErrorMessage = "El estado del médico es obligatorio.")]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser: Activo o Inactivo.")]
        public string Estado { get; set; } = "Activo";
    }

    public class MedicoUpdateDto
    {
        [JsonPropertyName("nombre")]
        [StringLength(120, MinimumLength = 2)]
        public string? Nombre { get; set; }

        [JsonPropertyName("cedula_profesional")]
        [StringLength(50)]
        public string? CedulaProfesional { get; set; }

        [JsonPropertyName("especialidad")]
        [StringLength(100)]
        public string? Especialidad { get; set; }

        [JsonPropertyName("telefono")]
        [StringLength(20, MinimumLength = 8)]
        public string? Telefono { get; set; }

        [JsonPropertyName("correo")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        public string? Correo { get; set; }

        [JsonPropertyName("horario_consulta")]
        [StringLength(150)]
        public string? HorarioConsulta { get; set; }

        [JsonPropertyName("estado")]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser: Activo o Inactivo.")]
        public string? Estado { get; set; }
    }
}