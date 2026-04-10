using CoreMacro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreMacro.Core;

public class DefaultConcreteCoreMacroDbContext : CoreMacroDbContext
{
    public override DbSet<ActSeries> ActSeries { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
      optionsBuilder.UseSqlite("Data Source=coremacro.db");
    }
}