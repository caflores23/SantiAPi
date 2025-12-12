using SANTI_API.Context;
using SANTI_API.Models;

namespace SANTI_API.Repository
{
    public class UsuarioRepository : SantiDbContextRepositoryBase<Usuario>
    {
        public UsuarioRepository(SANTIContext context) 
            : base(context) 
        { 
        }
        public override IQueryable<Usuario> All()
        {
            return Context.Usuarios;
        }
        protected override Usuario MapNewValuesToOld(Usuario oldEntity, Usuario newEntity)
        {
            throw new NotImplementedException();
        }
    }
}
