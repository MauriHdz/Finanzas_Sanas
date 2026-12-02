
using Finanzas_Sanas.Models;
using Microsoft.EntityFrameworkCore;

namespace Finanzas_Sanas.Data
{
    public class FinanzasDbContext : DbContext
    {
        public FinanzasDbContext()
        {
        }

        public FinanzasDbContext(
            DbContextOptions<FinanzasDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string cns = "Server=192.168.1.87,1433;Database=FinanzasSanas;User Id=sa;Password=a21@b1c?;Encrypt=False;TrustServerCertificate=True;";

                optionsBuilder.UseSqlServer(cns);
            }
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Transaccion> Transacciones { get; set; }
        public DbSet<Ingreso> Ingresos { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Ahorro> Ahorros { get; set; }
        public DbSet<Deuda> Deudas { get; set; }
    }
}
