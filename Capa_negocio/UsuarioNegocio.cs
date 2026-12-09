using System.Security.Cryptography;
using System.Text;
using CapaDatos;
using static System.Collections.Specialized.BitVector32;

namespace CapaNegocio
{
	public class UsuarioNegocio
	{
		public bool IniciarSesion(string nombreUsuario, string clave)
		{
			if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clave))
			{
				throw new Exception("Escriba su usuario y su clave.");
			}

			string usuario = nombreUsuario.Trim();
			string claveHash = CalcularHash(clave);

			if (UsuarioDatos.ExisteUsuario(usuario, claveHash))
			{
				Sesion.NombreUsuario = usuario;
				return true;
			}
			else
			{
				return false;
			}
		}

		private static string CalcularHash(string texto)
		{
			byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
			return Convert.ToHexString(bytes);
		}
	}
}