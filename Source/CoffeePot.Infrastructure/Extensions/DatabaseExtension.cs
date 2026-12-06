using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeePot.Infrastructure.Extensions;

[ExcludeFromCodeCoverage(Justification = "No additional logic is implemented here; dependency injected only.")]
public static class DatabaseExtension
{
  public static IServiceCollection InitializeDatabase(this IServiceCollection services, string connectionString)
  {
    var serverVersion = ServerVersion.AutoDetect(connectionString);
    services.AddDbContext<AppContext>(options => options.UseMySql(connectionString, serverVersion));

    return services;
  }
}
