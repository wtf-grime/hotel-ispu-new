using BLL.Services;
using DAL;
using DAL.HotelDbContext;
using Interfaces.Repository;
using Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RepositoryMongo;
using RepositoryPgs;

namespace BLL
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDB(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<HotelDb>
                (
                    opt =>
                    {
                        opt.UseNpgsql(connectionString);
                        opt.UseCamelCaseNamingConvention();
                    }
                );
            services.AddScoped<IDbRepos, DbRepos>();
            //services.AddScoped<IDbRepos>(i => new DbReposMongo(connectionString));
            return services;
        }
    }
}
