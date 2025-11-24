namespace EcommerceMVC.Models
{
	public class Pedido
	{
		public int Id { get; set; }
		public string UsuarioId { get; set; }
		public DateTime Fecha { get; set; }
		public decimal Total { get; set; }
		public string Estado { get; set; } //ver si es mejor q sea enum.

		public Usuario? Usuario { get; set; }
		public List<PedidoItem> PedidoItems { get; set; }
	}
}
