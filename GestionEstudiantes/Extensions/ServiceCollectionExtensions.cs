using GestionEstudiantes.Infrastructure;
using GestionEstudiantes.Models;
using GestionEstudiantes.Repositories;
using GestionEstudiantes.Services;
using GestionEstudiantes.Validators;

namespace GestionEstudiantes.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddEstudiantesModule(this IServiceCollection services)
        {
            // Registrar JsonFileService
            services.AddScoped(typeof(JsonFileService<>));

            // Registrar repositorio
            services.AddScoped<IEstudianteRepository, EstudianteRepository>();

            // Registrar servicio
            services.AddScoped<EstudianteService>();

            // Registrar validador
            services.AddScoped<IValidator<Estudiante>, EstudianteValidator>();

            return services;
        }
    }
}