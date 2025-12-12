using SANTI_API.Context;
using SANTI_API.Models;

namespace SANTI_API.Repository
{
    public class PacienteRepository : SantiDbContextRepositoryBase<PacPaciente>
    {
        public PacienteRepository(SANTIContext context)
            : base(context)
        {
        }
        public override IQueryable<PacPaciente> All()
        {
            return Context.PacPacientes;
        }
        protected override PacPaciente MapNewValuesToOld(PacPaciente oldEntity, PacPaciente newEntity)
        {
            throw new NotImplementedException();
        }
    }
}
