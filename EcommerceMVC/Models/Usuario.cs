using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
	public class Usuario : IdentityUser
	{
		[Required]
		[StringLength(50)]
		public string Nombre { get; set; }
		[Required]
		[StringLength(50)]
		public string Apellido { get; set; }

		public List<CarritoItem> CarritoItems { get; set; }
		public List<Pedido> Pedidos { get; set; }
	}
}
