using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence;

public class ApplicationDbContextInitialiser
{
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly ApplicationDbContext _context;

    public ApplicationDbContextInitialiser(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            if (_context.Database.IsNpgsql())
            {
                // Ensure the schema exists
                await _context.Database.ExecuteSqlRawAsync("CREATE SCHEMA IF NOT EXISTS clean");
                await _context.Database.MigrateAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    public async Task TrySeedAsync()
    {
        // Default data
        // Seed, if necessary
        if (!_context.Products.Any())
        {
            _context.Products.AddRange(new List<Product>
            {
                new Product { Code = "AAAAA-BBBBB-CCCCC-DDDDD-EEEEE-FFFFF", Name = "Product 1", Price = 100, Stock = 10, Description = "Description 1" },
                new Product { Code = "11111-22222-33333-44444-55555-66666", Name = "Product 2", Price = 200, Stock = 20, Description = "Description 2" },
                new Product { Code = "GGGGG-HHHHH-IIIII-JJJJJ-KKKKK-LLLLL", Name = "Product 3", Price = 300, Stock = 30, Description = "Description 3" },
                new Product { Code = "77777-88888-99999-00000-AAAAA-BBBBB", Name = "Product 4", Price = 400, Stock = 40, Description = "Description 4" },
                new Product { Code = "MMMMM-NNNNN-OOOOO-PPPPP-QQQQQ-RRRRR", Name = "Product 5", Price = 500, Stock = 50, Description = "Description 5" },
            });

            await _context.SaveChangesAsync();
        }
    }
}
