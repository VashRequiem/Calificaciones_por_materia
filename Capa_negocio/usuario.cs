namespace CapaNegocio
{
	public class Usuario : EntidadBase
	{
		public int IdUsuario { get; set; }
		public string NombreUsuario { get; set; } = "";

		public override string ObtenerResumen()
		{
			return "Usuario " + NombreUsuario;
		}

		public override string ObtenerEtiqueta()
		{
			return NombreUsuario;
		}
	}
}