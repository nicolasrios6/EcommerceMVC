using EcommerceMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMVC.Data
{
	public class EcommerceContext : IdentityDbContext<Usuario>
	{
		public EcommerceContext(DbContextOptions<EcommerceContext> options) : base(options)
		{
			
		}
		public DbSet<Producto> Productos { get; set; }
		public DbSet<Categoria> Categorias { get; set; }
		public DbSet<Pedido> Pedidos { get; set; }
		public DbSet<ProductoImagen> ProductoImagenes { get; set; }
		public DbSet<CarritoItem> CarritoItems { get; set; }
		public DbSet<PedidoItem> PedidoItems { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			builder.Entity<Producto>()
				.HasOne(p => p.Categoria)
				.WithMany(c => c.Productos)
				.HasForeignKey(p => p.CategoriaId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<ProductoImagen>()
				.HasOne(pi => pi.Producto)
				.WithMany(p => p.Imagenes)
				.HasForeignKey(pi => pi.ProductoId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.Entity<Pedido>()
				.HasMany(p => p.PedidoItems)
				.WithOne(pi => pi.Pedido)
				.HasForeignKey(pi => pi.PedidoId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.Entity<PedidoItem>()
				.HasOne(pi => pi.Producto)
				.WithMany(p => p.PedidoItems)
				.HasForeignKey(pi => pi.ProductoId)
				.OnDelete(DeleteBehavior.Restrict);

		}
	}
}
