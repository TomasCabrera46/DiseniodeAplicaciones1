using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Panel> Panels { get; set; }
    public DbSet<PanelTask> PanelTasks { get; set; }
    public DbSet<Bin> Bin { get; set; }

    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
        //Database.Migrate();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        modelBuilder.Entity<User>()
            .HasOne(u => u.binUser)
            .WithOne(b => b.userBin)
            .HasForeignKey<Bin>(b => b.UserId)        
            .OnDelete(DeleteBehavior.NoAction); // Especificar NoAction para evitar ciclos o múltiples rutas de cascada

        
        
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "AdminOne",
                LastName = "AdminLastName",
                EmailAddress = "admin1@example.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "aaaSSS---1",
                Rol = "administrator"
            },
            new User
            {
                Id = 2,
                Name = "AdminTwo",
                LastName = "AdminLastName",
                EmailAddress = "admin2@example.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "aaaSSS---2",
                Rol = "administrator"
            }
        );
    }

}
