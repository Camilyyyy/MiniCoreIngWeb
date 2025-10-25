using CoreMVCProyectosPasados.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreMVCProyectosPasados
{
    public class Data : DbContext
    {
        public Data(DbContextOptions<Data> options)
            : base(options)
        {
        }

        public DbSet<Vendedor> Vendedores { get; set; } = default!;
        public DbSet<Regla> Reglas { get; set; } = default!;
        public DbSet<Venta> Ventas { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            var sellerIds = new[] { 1, 2, 3, 4 };
            modelBuilder.Entity<Vendedor>().HasData(
                new Vendedor { Id = sellerIds[0], Nombre = "John Smith" },
                new Vendedor { Id = sellerIds[1], Nombre = "Jane Doe" },
                new Vendedor { Id = sellerIds[2], Nombre = "Peter Jones" },
                new Vendedor { Id = sellerIds[3], Nombre = "Mary Johnson" }
            );


            modelBuilder.Entity<Regla>().HasData(
                new Regla { Id = 1, Nombre = "Bronze Commission", MontoMinimo = 1000, PorcentajeComision = 5.0m },
                new Regla { Id = 2, Nombre = "Silver Commission", MontoMinimo = 5000, PorcentajeComision = 7.5m },
                new Regla { Id = 3, Nombre = "Gold Commission", MontoMinimo = 10000, PorcentajeComision = 10.0m },
                new Regla { Id = 4, Nombre = "Platinum Commission", MontoMinimo = 20000, PorcentajeComision = 12.5m }
            );


            var random = new Random();
            var sales = Enumerable.Range(1, 150).Select(i => new Venta
            {
                Id = i,
                VendedorId = sellerIds[random.Next(sellerIds.Length)],
                MontoVenta = Math.Round((decimal)(random.NextDouble() * 1450 + 50), 2),

                FechaVenta = DateTime.SpecifyKind(DateTime.UtcNow.AddDays(-random.Next(1, 90)), DateTimeKind.Utc)


            }).ToList();

            modelBuilder.Entity<Venta>().HasData(sales);
        }
    }
}