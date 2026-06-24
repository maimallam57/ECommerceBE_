using Microsoft.EntityFrameworkCore;
using DbContext = Microsoft.EntityFrameworkCore.DbContext;

namespace ECommerceBE.Presistance.Data;

public class ApplicationContext : DbContext
{
    public ApplicationContext()
    {

    }
    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

   

    public new async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
    {
       

        return await base.SaveChangesAsync(cancellationToken);
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        

    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
       
    }
}
