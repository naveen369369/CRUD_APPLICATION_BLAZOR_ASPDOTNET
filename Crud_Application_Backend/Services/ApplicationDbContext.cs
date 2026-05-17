using Crud_Application_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Crud_Application_Backend.Services
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        { 
          
        }
        public DbSet<Client> Clients { get; set; }

    }
}
