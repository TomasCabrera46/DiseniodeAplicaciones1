using Microsoft.EntityFrameworkCore;

namespace Repository;

public class SqlContext : DbContext{
    public SqlContext(DbContextOptions<SqlContext> options) : base(options){
        Database.Migrate();
    }
}