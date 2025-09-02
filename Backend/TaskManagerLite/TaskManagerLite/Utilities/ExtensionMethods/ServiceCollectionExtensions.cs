using TaskManagerLite.Services;

namespace TaskManagerLite.Utilities.ExtensionMethods
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ITaskService, TaskService>();

            services.AddScoped<JwtService>();

            // Si después agregas más, solo los pones aquí
            // services.AddScoped<IUserService, UserService>();
            // services.AddTransient<IEmailService, EmailService>();

            return services;
        }
    }
}
