using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
	public class Producto
	{
		public int Id { get; set; }
		[Required]
		[StringLength(50)]
		public string Nombre { get; set; }
		[Required]
		[StringLength(200)]
		public string Descripcion { get; set; }
		[Precision(18, 2)]
		[DataType(DataType.Currency)]
		[DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
		public decimal Precio { get; set; }
		public int Stock { get; set; }
		public bool Activo { get; set; }

		public int CategoriaId { get; set; }

		public Categoria? Categoria { get; set; }
		public List<ProductoImagen>? Imagenes { get; set; }
		public List<PedidoItem> PedidoItems { get; set; }
		public List<CarritoItem> CarritoItems { get; set; }
	}
}
