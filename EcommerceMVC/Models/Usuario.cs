namespace EcommerceMVC.Models
{
	public class Usuario
	{
		public string Nombre { get; set; }
		public string Apellido { get; set; }

		public List<CarritoItem> CarritoItems { get; set; }
		public List<Pedido> Pedidos { get; set; }
	}
}
