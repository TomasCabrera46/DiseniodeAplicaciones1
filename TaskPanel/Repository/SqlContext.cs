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

        
        // Relación User - Bin
        /*
        modelBuilder.Entity<Bin>()
            .HasOne(b => b.userBin)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.NoAction);
            */

         
        modelBuilder.Entity<User>()
            .HasOne(u => u.binUser)
            .WithOne(b => b.userBin)
            .HasForeignKey<Bin>(b => b.UserId)        
            .OnDelete(DeleteBehavior.NoAction); // Especificar NoAction para evitar ciclos o múltiples rutas de cascada

        modelBuilder.Entity<Team>()
            .HasMany<User>(x => x.Users)
            .WithMany(x => x.Teams);
        

     

    }
}
