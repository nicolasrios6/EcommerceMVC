namespace EcommerceMVC.Models
{
	public class Producto
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public string Descripcion { get; set; }
		public decimal Precio { get; set; }
		public int Stock { get; set; }
		public bool Activo { get; set; }

		public int CategoriaId { get; set; }

		public Categoria? Categoria { get; set; }
		public List<ProductoImagen> Imagenes { get; set; }
		public List<PedidoItem> PedidoItems { get; set; }
		public List<CarritoItem> CarritoItems { get; set; }
	}
}
