using System;
using System.Diagnostics.CodeAnalysis;
using CoffeePot.Backend.Extensions;
using CoffeePot.Infrastructure.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace CoffeePot.Backend;

/// <summary>
///   CoffeePot.Backend
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Currently no coverage, since it's mostly dependency injection.")]
public static class Program
{
  /// <summary>
  ///   The main method.
  /// </summary>
  /// <param name="args">The args.</param>
  public static void Main(string[] args)
  {
    var builder = WebApplication.CreateBuilder(args);
    var apiDocumentation = builder.Configuration.GetValue<bool>("EnableApiDocumentation");
    var connectionString = Environment.GetEnvironmentVariable("CoffeePot_Database");

    if (string.IsNullOrEmpty(connectionString))
    {
      throw new InvalidOperationException("The MariaDB connection string is null or empty!");
    }
    builder.Services.InitializeDatabase(connectionString);

    if (apiDocumentation)
    {
      builder.Services.AddSwagger();
    }
    
    var app = builder.Build();

    if (apiDocumentation)
    {
      app.UseSwagger();
      app.UseSwaggerUI();
    }

    app.MapGet("/", () => "Hello World!");
    app.Run();
  }
}
