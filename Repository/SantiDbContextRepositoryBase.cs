using SANTI_API.Context;

namespace SANTI_API.Repository
{
    public abstract class SantiDbContextRepositoryBase<TEntity> : RepositoryBase<TEntity,SANTIContext>
        where TEntity : class
    {
        public SantiDbContextRepositoryBase(SANTIContext context) 
            : base(context) 
        {
            Context = context;
        }

    }
}
