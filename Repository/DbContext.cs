using DESF05.Model;
using Microsoft.EntityFrameworkCore;

namespace DESF05.Repository
{
    public class DESF05DbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("BancoEmMemoria");
        }
    }
}
