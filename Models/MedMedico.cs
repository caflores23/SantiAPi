namespace SANTI_API.Models
{
    public class MedMedico
    {
        public MedMedico()
        {
            CmeCitaMedicas = new HashSet<CmeCitaMedica>();
        }

        public int IdMedico { get; set; }
        public string NombreCompleto { get; set; }
        public string Especialidad { get; set; }
        public string Telefono { get; set; }
        public string NumeroDocumento { get; set; }

        public virtual ICollection<CmeCitaMedica> CmeCitaMedicas { get; set; }
    }
}
