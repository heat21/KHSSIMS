using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DAV.Infrastructure.Configuration
{
    public static class DatabaseConfiguration
    {
        public static IServiceCollection AddDatabaseModule(this IServiceCollection @this)
        {
            //DbContext
            @this.AddDbContext<DaVDbContext>(context => context.UseSqlServer(ManageAppSetting.GetConnectionString("DAV")));
            // ,options => options.SetPostgresVersion(new Version(9, 3))));
            return @this;
        }
    }
}
