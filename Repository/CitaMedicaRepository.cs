using SANTI_API.Context;
using SANTI_API.Models;

namespace SANTI_API.Repository
{
    public class CitaMedicaRepository : SantiDbContextRepositoryBase<CmeCitaMedica>
    {
        public CitaMedicaRepository(SANTIContext context)
        : base(context)
        {
        }
        public override IQueryable<CmeCitaMedica> All()
        {
            return Context.CmeCitaMedicas;
        }
        protected override CmeCitaMedica MapNewValuesToOld(CmeCitaMedica oldEntity, CmeCitaMedica newEntity)
        {
            throw new NotImplementedException();
        }
    }
}
