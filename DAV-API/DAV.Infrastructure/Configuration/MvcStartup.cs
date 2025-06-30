using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DAV.Infrastructure.Configuration
{
    public static class WebConfiguration
    {

        public static IServiceCollection AddWebModule(this IServiceCollection @this)
        {
            @this.AddControllers();
            @this.AddHttpContextAccessor();

            @this.AddMvc();
            return @this;
        }
        
        public static IApplicationBuilder UseApplicationWeb(this IApplicationBuilder @this, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                @this.UseDeveloperExceptionPage();
            }

            @this.UseRouting();

            return @this;
        }

    }
}
