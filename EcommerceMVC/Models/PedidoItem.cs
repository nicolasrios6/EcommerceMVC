using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
	public class PedidoItem
	{
		public int Id { get; set; }
		public int Cantidad { get; set; }
		[Precision(18, 2)]
		[DataType(DataType.Currency)]
		public decimal PrecioUnitario { get; set; }

		public int PedidoId { get; set; }
		public int ProductoId { get; set; }

		public Pedido? Pedido { get; set; }
		public Producto? Producto { get; set; }
	}
}
