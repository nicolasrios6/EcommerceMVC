using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
	public class Categoria
	{
		public int Id { get; set; }
		[Required]
		[StringLength(50)]
		public string Nombre { get; set; }
		public bool Activo { get; set; }

		public List<Producto>? Productos { get; set; }
	}
}
