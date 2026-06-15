using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Models;

namespace WebApplication3.Data
{
    public class ConexionContext : DbContext
    {
        public ConexionContext(DbContextOptions<ConexionContext> options)
            : base(options)
        {

        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}