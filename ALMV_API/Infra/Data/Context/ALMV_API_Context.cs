using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALMV_API.Domain.Entities;
using ALMV_API.Infra.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ALMV_API.Infra.Data.Context
{
    public class ALMV_API_Context : DbContext
    {
        public DbSet<Usuario> UsuarioSet { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            
        {
            if (!optionsBuilder.IsConfigured)
            {
              //  optionsBuilder.UseMySql("caminho do servidor aqui");
            }

        }
    }
}
    
