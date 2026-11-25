using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ClinicaVitali.DTOs
{
    public class CitaMedicaCreateDto
    {
        [JsonPropertyName("id_paciente")]
        [Required(ErrorMessage = "El id del paciente es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El id_paciente debe ser mayor a 0.")]
        public int IdPaciente { get; set; }

        [JsonPropertyName("id_medico")]
        [Required(ErrorMessage = "El id del médico es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El id_medico debe ser mayor a 0.")]
        public int IdMedico { get; set; }

        [JsonPropertyName("fecha")]
        [Required(ErrorMessage = "La fecha de la cita es obligatoria.")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("hora")]
        [Required(ErrorMessage = "La hora programada es obligatoria.")]
        [RegularExpression(@"^([01]\d|2[0-3]):([0-5]\d)$", ErrorMessage = "La hora debe tener el formato HH:mm (ej. 14:30).")]
        public string Hora { get; set; } = string.Empty;

        [JsonPropertyName("especialidad")]
        [Required(ErrorMessage = "La especialidad médica es obligatoria.")]
        [StringLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        [JsonPropertyName("estado")]
        [Required(ErrorMessage = "El estado de la cita es obligatorio.")]
        [RegularExpression("^(Confirmada|Cancelada|Pendiente)$", ErrorMessage = "El estado debe ser: Confirmada, Cancelada o Pendiente.")]
        public string Estado { get; set; } = "Pendiente";
    }

    public class CitaMedicaUpdateDto
    {
        [JsonPropertyName("id_paciente")]
        [Range(1, int.MaxValue, ErrorMessage = "El id_paciente debe ser mayor a 0.")]
        public int? IdPaciente { get; set; }

        [JsonPropertyName("id_medico")]
        [Range(1, int.MaxValue, ErrorMessage = "El id_medico debe ser mayor a 0.")]
        public int? IdMedico { get; set; }

        [JsonPropertyName("fecha")]
        public DateTime? Fecha { get; set; }

        [JsonPropertyName("hora")]
        [RegularExpression(@"^([01]\d|2[0-3]):([0-5]\d)$", ErrorMessage = "La hora debe tener el formato HH:mm (ej. 14:30).")]
        public string? Hora { get; set; }

        [JsonPropertyName("especialidad")]
        [StringLength(100)]
        public string? Especialidad { get; set; }

        [JsonPropertyName("estado")]
        [RegularExpression("^(Confirmada|Cancelada|Pendiente)$", ErrorMessage = "El estado debe ser: Confirmada, Cancelada o Pendiente.")]
        public string? Estado { get; set; }
    }
}