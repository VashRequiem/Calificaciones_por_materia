using Microsoft.Data.SqlClient;

namespace CapaDatos
{
	public class UsuarioDatos
	{
		public static bool ExisteUsuario(string nombreUsuario, string claveHash)
		{
			int cantidad;
			using (var conexion = new SqlConnection(Conexion.Cadena))
			using (var comando = new SqlCommand(
				"SELECT COUNT(*) FROM Usuario WHERE nombreUsuario = @nombreUsuario AND claveHash = @claveHash", conexion))
			{
				// Se usan parámetros (@nombreUsuario y @claveHash) para evitar inyección SQL.
				comando.Parameters.AddWithValue("@nombreUsuario", nombreUsuario);
				comando.Parameters.AddWithValue("@claveHash", claveHash);
				conexion.Open();
				cantidad = Convert.ToInt32(comando.ExecuteScalar());
			}
			return cantidad > 0;
		}
	}
}
