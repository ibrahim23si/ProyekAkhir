
using Microsoft.EntityFrameworkCore;

namespace ProyekAkhir.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options
    ) : base(options)
    {
    }
}

