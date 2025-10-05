using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using minimalApi.Domain.Entities;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace minimalApi.Infraestructure.DB
{
    [RequiresDynamicCode("EF Core is not fully compatible with NativeAOT. See https://aka.ms/efcore-docs-trimming")]
    [RequiresUnreferencedCode("EF Core is not fully compatible with trimming. See https://aka.ms/efcore-docs-trimming")]
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Admin> Admins { get; set; } = default!;
        public DbSet<Veicle> Veicles { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    Id = 1,
                    Email = "admin@gmail.com",
                    Password = "123456",
                    Perfil = "Admin"
                }
             );
        }
    }
}
