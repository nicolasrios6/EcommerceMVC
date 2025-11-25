using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
	public class Pedido
	{
		public int Id { get; set; }
		public string UsuarioId { get; set; }
		[DataType(DataType.Date)]
		public DateTime Fecha { get; set; }
		[Precision(18, 2)]
		[DataType(DataType.Currency)]
		public decimal Total { get; set; }
		public string Estado { get; set; }

		public Usuario? Usuario { get; set; }
		public List<PedidoItem> PedidoItems { get; set; }
	}
}
