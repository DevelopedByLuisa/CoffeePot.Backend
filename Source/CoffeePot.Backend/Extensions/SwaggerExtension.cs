using System;
using System.IO;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace CoffeePot.Backend.Extensions;

/// <summary>
///   Extension for configuring ApiExplorer.
/// </summary>
public static class SwaggerExtension
{
  /// <summary>
  ///   Configures ApiExplorer.
  /// </summary>
  /// <param name="services">The <see cref="IServiceCollection"/></param>
  public static IServiceCollection AddSwagger(this IServiceCollection services)
  {
    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen(options =>
    {
      options.SwaggerDoc("v1",
        new OpenApiInfo
        {
          Version = "v1",
          Title = "CoffeePot",
          Description = "A little coffee management for better office days.",
          Contact = new OpenApiContact
          {
            Name = "Luisa Snelinski", Url = new UriBuilder("https", "github.com", 443, "DevelopedByLuisa").Uri
          },
          License = new OpenApiLicense
          {
            Name = "MIT",
            Url = new UriBuilder("https", "github.com", 443, "DevelopedByLuisa/CoffeePot.Backend/blob/main/LICENSE")
              .Uri
          }
        });

      var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
      options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
    });

    return services;
  }
}
