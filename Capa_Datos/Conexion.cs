using Microsoft.Data.SqlClient;

namespace CapaDatos
{
	public class Conexion
	{
		public const string Cadena = "Server=localhost; Database=CalificacionesPorMateria; Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;";

		// Intenta abrir una conexión a SQL Server; si responde devuelve true y si falla devuelve false.
		public static bool ProbarConexion()
		{
			try
			{
				using (var conexion = new SqlConnection(Cadena))
				{
					conexion.Open();
					return true;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}