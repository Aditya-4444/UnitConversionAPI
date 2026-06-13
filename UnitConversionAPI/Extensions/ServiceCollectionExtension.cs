using Microsoft.OpenApi;
using System.Reflection;
using UnitConversionApi.Business.Registry;
using UnitConversionApi.Business.Services;
using UnitConversionAPI.Infrastructure;

namespace UnitConversionAPI.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddSingleton<IUnitConversionService, UnitConversionService>();
            services.AddSingleton<IUnitRegistry, HardcodedUnitRegistry>();
            return services;
        }

        public static IServiceCollection AddErrorHandling(this IServiceCollection services)
        {
            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();
            return services;
        }

        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(static options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Unit Conversion API",
                    Version = "v1",
                    Description = "Converts numerical values between units of measurement (length, mass, temperature, Volume)."
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }
            });
            return services;
        }
    }
}
