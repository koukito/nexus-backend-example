using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoBackend.Data;
using TodoBackend.Interfaces;

namespace TodoBackend.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTodoDataServices(this IServiceCollection services, string connectionString)
        {
            // Register DbContext
            services.AddDbContext<TodoDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Register repositories
            services.AddScoped<ITodoRepository, TodoRepository>();
            services.AddScoped<ISubtaskRepository, SubtaskRepository>();

            return services;
        }
    }
}