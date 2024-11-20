using Microsoft.EntityFrameworkCore;

namespace Repository;

public class InMemorySqlContextFactory
{
    public SqlContext CreateDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionsBuilder.UseInMemoryDatabase("TestDB");

        return new SqlContext(optionsBuilder.Options);
    }
}