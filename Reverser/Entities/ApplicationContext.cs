using Microsoft.EntityFrameworkCore;

namespace Reverser.Entities;

public class ApplicationContext : DbContext
{
    public ApplicationContext() : base(
        new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase("ReverserDB")
            .Options
    ) {}

    public DbSet<RequestAudit> RequestAudit { get; set; }
}
