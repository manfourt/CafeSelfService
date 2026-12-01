using CafeSelfService.DAL.Repository;
using CafeSelfService.Interfaces.Repository;
using Ninject.Modules;

namespace CafeSelfService.BLL.Util
{
    // Привязываем IDbRepos к реализации для PostgreSQL.
    public class ReposModule : NinjectModule
    {
        private readonly string connectionName;

        public ReposModule(string connection)
        {
            connectionName = connection;
        }

        public override void Load()
        {
            Bind<IDbRepos>().To<DbReposPgs>()
                .InSingletonScope()
                .WithConstructorArgument(connectionName);
        }
    }
}
