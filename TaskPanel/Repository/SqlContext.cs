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
        
        modelBuilder.Entity<PanelTask>()
            .HasMany(t => t.Comments)
            .WithOne(p => p.PanelTask)
            .HasForeignKey(p => p.PanelTaskId)
            .OnDelete(DeleteBehavior.NoAction);
        
        modelBuilder.Entity<Epic>()
            .HasMany(e => e.PanelTasks)
            .WithOne(p => p.Epic)
            .HasForeignKey(p => p.EpicId)
            .OnDelete(DeleteBehavior.NoAction);
        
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

        
    }
    
}
