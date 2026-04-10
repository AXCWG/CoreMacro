using CoreMacro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreMacro.Core;

public abstract class CoreMacroDbContext  : DbContext
{
    
    public abstract DbSet<ActSeries> ActSeries { get; set; }
    /// <summary>
    /// It is recommended to call this method in base class on override. 
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActSeries>().OwnsMany(p => p.Acts, b =>
        {
            b.ToJson();
        });
    }
}
