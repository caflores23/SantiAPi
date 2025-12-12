using SANTI_API.Context;
using SANTI_API.Models;

namespace SANTI_API.Repository
{
    public class MedicoRepository : SantiDbContextRepositoryBase<MedMedico>
    {
        public MedicoRepository(SANTIContext context)
    : base(context)
        {
        }
        public override IQueryable<MedMedico> All()
        {
            return Context.MedMedicos;
        }
        protected override MedMedico MapNewValuesToOld(MedMedico oldEntity, MedMedico newEntity)
        {
            throw new NotImplementedException();
        }
    }
}
