using DAL.HotelDbContext;
using Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using Ninject.Modules;
using Ninject.Parameters;
using RepositoryMongo;
using RepositoryPgs;

namespace BLL
{
    public class ReposModule : NinjectModule
    {
        private string connectionString;
        public ReposModule(string cs)
        {
            connectionString = cs;
        }
        public override void Load()
        {
            Bind<HotelDb>().ToMethod(m => new HotelDb(GetDbContextOptionsForCurrentRequest()));
            Bind<IDbRepos>().To<DbRepos>().InSingletonScope().WithConstructorArgument(connectionString);
            //Bind<IDbRepos>().To<DbReposMongo>().InSingletonScope().WithConstructorArgument(connectionString);
        }
        private DbContextOptions<HotelDb> GetDbContextOptionsForCurrentRequest()
        {
            var optionsBuilder = new DbContextOptionsBuilder<HotelDb>();
            optionsBuilder.UseNpgsql(connectionString);
            optionsBuilder.UseCamelCaseNamingConvention();
            var options = optionsBuilder.Options;
            return options;
        }
    }
}
