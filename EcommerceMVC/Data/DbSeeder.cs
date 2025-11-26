using EcommerceMVC.Models;

namespace EcommerceMVC.Data
{
	public class DbSeeder
	{
		public static void Seed(EcommerceContext context)
		{
			if (context.Categorias.Any() || context.Productos.Any())
				return;

			// 1. Cargar Categrorias
			var categorias = new List<Categoria>
			{
				new Categoria { Nombre = "iPhone", Activo = true},
				new Categoria { Nombre = "AirPods", Activo = true }
			};

			context.Categorias.AddRange(categorias);
			context.SaveChanges();

			var catIphone = categorias.First(c => c.Nombre == "iPhone");
			var catAirPods = categorias.First(c => c.Nombre == "AirPods");

			// 2. Cargar Productos
			var productos = new List<Producto>
			{
				new Producto
				{
					Nombre = "iPhone 15 Pro 128GB - Titanio Azul",
					Descripcion = "iPhone 15 Pro con chip A17 Pro, pantalla Super Retina XDR y cámara Pro.",
					Precio = 1200,
					Stock = 10,
					Activo = true,
					CategoriaId = catIphone.Id,
					Imagenes = new List<ProductoImagen>
					{
						new ProductoImagen { Url = "https://http2.mlstatic.com/D_NQ_NP_691262-MLA96638020530_112025-O.webp" },
					}
				},
				new Producto
				{
					Nombre = "iPhone 15 256GB - Negro",
					Descripcion = "iPhone 15 con chip A16, pantalla Super Retina XDR y sistema de doble cámara.",
					Precio = 129999m,
					Stock = 15,
					Activo = true,
					CategoriaId = catIphone.Id,
					Imagenes = new List<ProductoImagen>
					{
						new ProductoImagen { Url = "https://http2.mlstatic.com/D_NQ_NP_784557-MLA95493924244_102025-O.webp" }
					}
				},
				new Producto
				{
					Nombre = "AirPods Pro (2ª generación)",
					Descripcion = "AirPods Pro con cancelación activa de ruido y estuche con carga MagSafe.",
					Precio = 49999m,
					Stock = 25,
					Activo = true,
					CategoriaId = catAirPods.Id,
					Imagenes = new List < ProductoImagen >
					{
						new ProductoImagen { Url = "https://cdn-ipoint.waugi.com.ar/25134-medium_default/apple-airpods-pro-2da-generacion.jpg" }
					}
				},
				new Producto
				{
					Nombre = "AirPods 3ª generación",
					Descripcion = "AirPods 3 con audio espacial y estuche con carga inalámbrica.",
					Precio = 39999m,
					Stock = 30,
					Activo = true,
					CategoriaId = catAirPods.Id,
					Imagenes = new List < ProductoImagen >
					{
						new ProductoImagen { Url = "https://cdn-ipoint.waugi.com.ar/25122-medium_default/airpods-3ra-generacion-con-estuche-de-carga-lightning.jpg" }
					}
				},
			};

			context.Productos.AddRange(productos);
			context.SaveChanges();
		}
	}
}
