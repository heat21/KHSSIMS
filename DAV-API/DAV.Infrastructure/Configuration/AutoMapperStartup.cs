using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace DAV.Infrastructure.Configuration
{
    public static class AutoMapperStartup
    {

        public static IServiceCollection AddAutoMapperModule(this IServiceCollection @this, Profile profile)
        {
            var config = new MapperConfiguration(cfg => { cfg.AddProfile(profile); });

            var mapper = config.CreateMapper();

            @this.AddSingleton(mapper);

            return @this;
        }

    }
}
