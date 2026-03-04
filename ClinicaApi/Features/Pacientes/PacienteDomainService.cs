using ClinicaApi.Entities;

namespace ClinicaApi.Features.Pacientes
{
    public class PacienteDomainService
    {

        public string Validar(Paciente paciente)
        {
            if (string.IsNullOrEmpty(paciente.Nombre)) return "El nombre del paciente es obligatorio.";
            if (string.IsNullOrEmpty(paciente.dni) || paciente.dni.Length != 13) return "La identidad debe tener 13 carácteres";
            if (string.IsNullOrEmpty(paciente.numero) || paciente.numero.Length != 8) return "El número de teléfono debe tener 8 dígitos.";
            if (paciente.fechaNacimiento > DateTime.Now) return "La fecha de nacimiento no puede ser en el futuro.";

            return null; // Si no hay errores, retorna null
        }

    }
}
