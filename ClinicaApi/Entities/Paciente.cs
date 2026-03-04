namespace ClinicaApi.Entities
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string dni { get; set; }
        public DateTime fechaNacimiento {  get; set; }
        public string numero { get; set; }
        public bool activo { get; set; }

    }
}
