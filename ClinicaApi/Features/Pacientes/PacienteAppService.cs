using ClinicaApi.Entities;

namespace ClinicaApi.Features.Pacientes
{
    public class PacienteAppService
    {

        private List<Paciente> pacientes = new List<Paciente>();
        private PacienteDomainService domain;

        public PacienteAppService()
        {
            Paciente paciente1 = new Paciente();
            paciente1.Id = 1;
            paciente1.Nombre = "Juan Perez";
            paciente1.dni = "1234567890123";
            paciente1.numero = "12345678";
            paciente1.fechaNacimiento = new DateTime(1990, 5, 20);
            pacientes.Add(paciente1);

            Paciente paciente2 = new Paciente();
            paciente2.Id = 2;
            paciente2.Nombre = "Maria Lopez";
            paciente2.dni = "9876543210123";
            paciente2.numero = "87654321";
            paciente2.fechaNacimiento = new DateTime(1985, 10, 15);
            pacientes.Add(paciente2);

            Paciente paciente3 = new Paciente();
            paciente3.Id = 3;
            paciente3.Nombre = "Carlos Sanchez";
            paciente3.dni = "4567890123456";
            paciente3.numero = "23456789";
            paciente3.fechaNacimiento = new DateTime(1995, 3, 10);
            pacientes.Add(paciente3);

            domain = new PacienteDomainService();
        }

        public List<Paciente> GetAll()
        {
            return pacientes;
        }

        public Paciente GetPorId(int id)
        {
            if (pacientes.Where(p => p.Id == id).FirstOrDefault() == null)
            {
                throw new Exception("Paciente no encontrado");
            }
            return pacientes.Where(p => p.Id == id).FirstOrDefault();
        }


        public String PostPaciente(Paciente paciente)
        {
            string error = domain.Validar(paciente);
            if (error != null) return(error);
            pacientes.Add(paciente);
            return null;

        }

        public String PutPaciente(Paciente paciente)
        {

            Paciente? pacienteExistente = pacientes.Where(x => x.Id == paciente.Id).FirstOrDefault();

            if (pacienteExistente == null)
            {
                return ("Paciente no encontrado");
            }
            string error = domain.Validar(paciente);
            if (error != null) return (error);

            pacienteExistente.Nombre = paciente.Nombre;
            pacienteExistente.dni = paciente.dni;
            pacienteExistente.fechaNacimiento = paciente.fechaNacimiento;
            pacienteExistente.numero = paciente.numero;
            return null;

        }

        public String DeletePaciente(int id)
        {
            Paciente? pacienteExistente = pacientes.Where(x => x.Id == id).FirstOrDefault();
            if (pacienteExistente == null)
            {
                return ("Paciente no encontrado");
            }
            pacientes.Remove(pacienteExistente);
            return null;
        }

    }
}
