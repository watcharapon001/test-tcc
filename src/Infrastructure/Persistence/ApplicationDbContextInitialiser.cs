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
                new Product { Code = "AAAAA-BBBBB-CCCCC-DDDDD-EEEEE-FFFFF" },
                new Product { Code = "11111-22222-33333-44444-55555-66666" },
                new Product { Code = "GGGGG-HHHHH-IIIII-JJJJJ-KKKKK-LLLLL" },
                new Product { Code = "77777-88888-99999-00000-AAAAA-BBBBB" },
                new Product { Code = "MMMMM-NNNNN-OOOOO-PPPPP-QQQQQ-RRRRR" },
            });

            await _context.SaveChangesAsync();
        }
    }
}
