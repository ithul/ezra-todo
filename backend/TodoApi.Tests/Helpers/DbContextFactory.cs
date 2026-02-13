using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

namespace TodoApi.Tests.Helpers;

public static class DbContextFactory
{
    public static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Use a unique database name for each test
            .Options;

        return new AppDbContext(options);
    }
}