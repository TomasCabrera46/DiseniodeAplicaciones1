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
    public DbSet<Epic> Epics { get; set; }


    public DbSet<Notification> Notifications { get; set; }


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
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Team>()
            .HasMany<User>(x => x.Users)
            .WithMany(x => x.Teams);

        modelBuilder.Entity<Panel>()
            .HasMany(t => t.Tasks)
            .WithOne(p => p.Panel)
            .HasForeignKey(p => p.PanelId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Panel>()
            .HasMany(p => p.Epics)
            .WithOne(e => e.Panel)
            .HasForeignKey(e => e.PanelId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Team>()
            .HasMany(t => t.Panels)
            .WithOne(p => p.Team)
            .HasForeignKey(p => p.TeamId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<User>()
            .HasMany(t => t.Panels)
            .WithOne(p => p.CreatorUser)
            .HasForeignKey(p => p.CreatorUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<PanelTask>()
            .HasMany(t => t.Comments)
            .WithOne(p => p.Task)
            .HasForeignKey(p => p.PanelTaskId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Epic>()
            .HasMany(e => e.PanelTasks)
            .WithOne(p => p.Epic)
            .HasForeignKey(p => p.EpicId)
            .OnDelete(DeleteBehavior.NoAction);
        
        modelBuilder.Entity<User>()
            .HasMany(t => t.Notifications)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        /*modelBuilder.Entity<User>()
            .HasOne(u => u.binUser)
            .WithOne(b => b.userBin)
            .HasForeignKey<Bin>(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);*/

        modelBuilder.Entity<Bin>()
            .HasMany(t => t.Tasks)
            .WithOne(p => p.bin)
            .HasForeignKey(p => p.BinId)
            .OnDelete(DeleteBehavior.NoAction);
        
        /*modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Name = "John Doe",
            LastName = "admin", 
            EmailAddress = "johndoe@example.com",
            Rol = "Administrator",
            Password = "Password123-",
            DateOfBirth = new DateTime(1998, 01, 01),
        });

        modelBuilder.Entity<Bin>().HasData(new Bin
        {
            Id = 1,
            UserId = 1,
            CantMax = 10,
            CantAct = 0
        });*/
    }
}