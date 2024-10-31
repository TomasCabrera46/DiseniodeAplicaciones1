using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class SqlContext : DbContext{
    public DbSet<User> Users { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Panel> Panels { get; set; }
    public DbSet<PanelTask> PanelTasks { get; set; }
    public DbSet<Bin> Bin { get; set; }
    
    public SqlContext(DbContextOptions<SqlContext> options) : base(options){
        //Database.Migrate();
    }
}
