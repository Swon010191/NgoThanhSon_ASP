using Microsoft.EntityFrameworkCore;

public class Temp1Context(DbContextOptions<Temp1Context> options) : DbContext(options)
{
    public DbSet<Temp1.Models.Concac> Concac { get; set; } = default!;
}
