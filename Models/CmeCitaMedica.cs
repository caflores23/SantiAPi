namespace SANTI_API.Models
{
    public class CmeCitaMedica
    {
        public int IdCitaMedica { get; set; }
        public int PacienteId { get; set; }
        public int DoctorId { get; set; }
        public DateTime FechaHora { get; set; }
        public int Duracion { get; set; }
        public string Estado { get; set; }
        public string Motivo { get; set; }
        public string TipoCita { get; set; }
        public string Observaciones { get; set; }

        public virtual MedMedico Doctor { get; set; }
        public virtual PacPaciente Paciente { get; set; }
    }
}
