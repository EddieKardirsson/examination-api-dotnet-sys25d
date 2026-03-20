using Microsoft.EntityFrameworkCore;
using VaporApi.Data;

namespace VaporApi.Tests.TestHelpers;

// Creates a new in-memory database for testing
public static class TestDbContextFactory
{
    public static VaporDbContext Create()
    {
        var options = new DbContextOptionsBuilder<VaporDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new VaporDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}