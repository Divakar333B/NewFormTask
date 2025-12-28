using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace API.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<FormEntity> Forms { get; set; }
    }
}
