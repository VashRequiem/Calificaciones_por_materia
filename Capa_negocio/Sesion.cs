using CapaDatos;

namespace CapaNegocio
{
	public static class Sesion
	{
		public static string NombreUsuario { get; set; } = "";

		public static bool ConexionActiva()
		{
			return Conexion.ProbarConexion();
		}
	}
}