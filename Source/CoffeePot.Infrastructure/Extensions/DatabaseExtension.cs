using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeePot.Infrastructure.Extensions;

public static class DatabaseExtension
{
  public static IServiceCollection InitializeDatabase(this IServiceCollection services, string connectionString)
  {
    var serverVersion = ServerVersion.AutoDetect(connectionString);
    services.AddDbContext<AppContext>(options => options.UseMySql(connectionString, serverVersion));

    return services;
  }
}
