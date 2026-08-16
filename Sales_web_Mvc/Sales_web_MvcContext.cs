using Microsoft.EntityFrameworkCore;

public class Sales_web_MvcContext(DbContextOptions<Sales_web_MvcContext> options) : DbContext(options)
{
    public DbSet<Sales_web_Mvc.Models.Department> Department { get; set; } = default!;
}
