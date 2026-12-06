using CoffeePot.Backend.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace CoffeePot.Backend;

public static class Program
{
  public static void Main(string[] args)
  {
    var builder = WebApplication.CreateBuilder(args);
    var apiDocumentation = builder.Configuration.GetValue<bool>("EnableApiDocumentation");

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
