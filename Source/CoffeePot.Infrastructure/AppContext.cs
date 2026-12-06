using Microsoft.EntityFrameworkCore;

namespace CoffeePot.Infrastructure;

public class AppContext(DbContextOptions<AppContext> options) : DbContext(options)
{

}
