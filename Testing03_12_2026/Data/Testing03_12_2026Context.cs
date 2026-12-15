using Microsoft.EntityFrameworkCore;

public class Testing03_12_2026Context(DbContextOptions<Testing03_12_2026Context> options) : DbContext(options)
{
    public DbSet<Testing03_12_2026.Models.Test_model> Test_model { get; set; } = default!;
}
