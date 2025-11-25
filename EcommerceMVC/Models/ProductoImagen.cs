using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
	public class ProductoImagen
	{
		public int Id { get; set; }
		[Url]
		public string Url { get; set; }
		public int ProductoId { get; set; }

		public Producto? Producto { get; set; }
	}
}
