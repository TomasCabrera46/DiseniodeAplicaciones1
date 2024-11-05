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

        //Relacion User - Bin
        modelBuilder.Entity<User>()
            .HasOne(u => u.binUser)
            .WithOne(b => b.userBin)
            .HasForeignKey<Bin>(b => b.UserId)        
            .OnDelete(DeleteBehavior.NoAction); 

        modelBuilder.Entity<User>()
            .HasMany(u => u.Teams)
            .WithMany(t => t.Users)
            .UsingEntity<Dictionary<string, object>>(
                "UserTeam",
                j => j
                    .HasOne<Team>()
                    .WithMany()
                    .HasForeignKey("TeamId")
                    .HasConstraintName("FK_UserTeam_Teams_TeamId")
                    .OnDelete(DeleteBehavior.Cascade),
                j => j
                    .HasOne<User>()
                    .WithMany()
                    .HasForeignKey("UserId")
                    .HasConstraintName("FK_UserTeam_Users_UserId")
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    // Definir clave primaria compuesta
                    j.HasKey("UserId", "TeamId");
                    j.ToTable("UserTeam");
                }
            );
        
        
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "AdminOne",
                LastName = "AdminLastName",
                EmailAddress = "admin1@example.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "aaaSSS---1",
                Rol = "administrator",
            },
            new User
            {
                Id = 2,
                Name = "AdminTwo",
                LastName = "AdminLastName",
                EmailAddress = "admin2@example.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "aaaSSS---2",
                Rol = "administrator",
                
            },
        new User
            {
                Id = 3,
                Name = "AdminThree",
                LastName = "AdminLastName",
                EmailAddress = "admin3@example.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "aaaSSS---2",
                Rol = "administrator",
                
            }
        );
        
        modelBuilder.Entity<Bin>().HasData(
            new Bin
            {
                Id = 1,
                CantMax = 10,
                UserId = 1
            },
            new Bin
            {
                Id = 2,
                CantMax = 20,
                UserId = 2
            },
            new Bin
            {
                Id = 3,
                CantMax = 20,
                UserId = 3
            }
        );
        
        modelBuilder.Entity<Team>().HasData(
            new Team
            {
                Id = 1,
                TeamName = "Default Team",
                TeamDescription = "This is a default team for initial users.",
                CreationDate = new DateTime(2024, 05, 11),
                MaxUsers = 10
            }
        );
       
        modelBuilder.Entity("UserTeam").HasData(
            new { UserId = 1, TeamId = 1 },
            new { UserId = 2, TeamId = 1 }
        );
        
        
    }

}
