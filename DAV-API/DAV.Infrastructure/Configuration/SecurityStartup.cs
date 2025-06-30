using System;
using System.Text;
using DAV.Infrastructure.Utility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace DAV.Infrastructure.Configuration
{
    public static class SecurityStartup
    {

        public static IServiceCollection AddSecurityModule(this IServiceCollection @this)
        {
            @this.AddCors();

            @this.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateLifetime = false,
                    ValidateAudience = true,
                    ValidIssuer = ManageAppSetting.AppSetting["Jwt:Issuer"],
                    ValidAudience = ManageAppSetting.AppSetting["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(ManageAppSetting.AppSetting["Jwt:Key"])),
                };
            });

            @this.AddAuthorization();

            return @this;
        }

        public static IApplicationBuilder UseApplicationSecurity(this IApplicationBuilder @this)
        {
            @this.UseCors(CorsPolicyBuilder());
            @this.UseHttpsRedirection();
            @this.UseAuthentication();
            @this.UseRouting();
            @this.UseAuthorization();

            return @this;
        }

        private static Action<CorsPolicyBuilder> CorsPolicyBuilder()
        {
            return builder =>
            {
                builder
                .AllowAnyHeader()
                .AllowAnyMethod()
                .SetIsOriginAllowed((host) => true)
                .AllowCredentials();
            };
        }

    }
}
