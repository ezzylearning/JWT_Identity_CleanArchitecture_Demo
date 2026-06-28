using CleanArchitectureIdentityDemo.Application.Data;
using CleanArchitectureIdentityDemo.Application.Security;
using CleanArchitectureIdentityDemo.Domain.Products;
using CleanArchitectureIdentityDemo.Infrastructure.Data;
using CleanArchitectureIdentityDemo.Infrastructure.Products;
using CleanArchitectureIdentityDemo.Infrastructure.Security;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using System.Text;

namespace CleanArchitectureIdentityDemo.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration configuration)
        {
            //---------------------------------------
            // Database & Core Setup
            //---------------------------------------

            string connectionString = configuration.GetConnectionString("MyAppIdentityDb");
            
            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

            //---------------------------------------
            // Identity Configuration
            //---------------------------------------

            services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            //---------------------------------------
            // JWT Settings Injection
            //---------------------------------------

            var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();
            services.AddSingleton<JwtSettings>(jwtSettings);

            //---------------------------------------
            // JWT Authentication Setup
            //---------------------------------------

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    //---------------------------------------
                    // Token Validation Logic
                    //---------------------------------------

                    var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);

                   options.TokenValidationParameters = new TokenValidationParameters
                   {
                       ValidateIssuer = true,
                       ValidIssuer = jwtSettings.Issuer,

                       ValidateAudience = true,
                       ValidAudience = jwtSettings.Audience,

                       ValidateIssuerSigningKey = true,
                       IssuerSigningKey = new SymmetricSecurityKey(key),

                       ValidateLifetime = true
                   }; 
               });

            //---------------------------------------
            // Application Services Registration
            //---------------------------------------

            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
