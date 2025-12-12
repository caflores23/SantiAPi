namespace SANTI_API.Models
{
    public class PacPaciente
    {
        public PacPaciente()
        {
            CmeCitaMedicas = new HashSet<CmeCitaMedica>();
        }

        public int IdPaciente { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string NumeroDocumento { get; set; }

        public virtual ICollection<CmeCitaMedica> CmeCitaMedicas { get; set; }
    }
}
