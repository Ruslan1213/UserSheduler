using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserSheduler.Domain.Interfaces;
using UserSheduler.Domain.Interfaces.Repositories;
using UserSheduler.Infrastructure.Data;
using UserSheduler.Infrastructure.Data.Repositories;

namespace UserSheduler.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ProjectDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IWorkRepository, WorkRepository>();
        services.AddScoped<IIterationRepositoty, IterationRepositoty>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
