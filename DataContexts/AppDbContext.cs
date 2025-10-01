using atividadeCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace atividadeCRUD.DataContexts
{
    public class AppDbContext : DbContext
    {
       
            public AppDbContext(DbContextOptions options) : base(options)
            {
            }

            public DbSet<Empresa> Empresas { get; set; }

    }
}
