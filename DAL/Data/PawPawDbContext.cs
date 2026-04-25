using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    internal class PawPawDbContext : DbContext
    {
        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server = . ; Database = PawPawDB; Trusted_Connection = True ; "); //MultibleActiveResultSets = True


        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // call configuration classes

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    
    }
}
