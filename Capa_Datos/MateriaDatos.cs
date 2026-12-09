using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class MateriaDatos
    {
        public static DataTable ListarMateria()
        {
            var tabla = new DataTable();

            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "SELECT idMateria, nombreMateria, creditos FROM Materia",
                conexion))
            using (var adaptador = new SqlDataAdapter(comando))
            {
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public static void AgregarMateria(string nombreMateria, int creditos)
        {
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "INSERT INTO Materia (nombreMateria, creditos) VALUES (@nombreMateria, @creditos)",
                conexion))
            {
                comando.Parameters.AddWithValue("@nombreMateria", nombreMateria);
                comando.Parameters.AddWithValue("@creditos", creditos);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static void ModificarMateria(
            int idMateria, string nombreMateria, int creditos)
        {
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "UPDATE Materia SET nombreMateria = @nombreMateria, creditos = @creditos WHERE idMateria = @idMateria",
                conexion))
            {
                comando.Parameters.AddWithValue("@idMateria", idMateria);
                comando.Parameters.AddWithValue("@nombreMateria", nombreMateria);
                comando.Parameters.AddWithValue("@creditos", creditos);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static void EliminarMateria(int idMateria)
        {
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "DELETE FROM Materia WHERE idMateria = @idMateria",
                conexion))
            {
                comando.Parameters.AddWithValue("@idMateria", idMateria);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static bool ExisteNombre(string nombreMateria, int idExcluir)
        {
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "SELECT COUNT(*) FROM Materia WHERE nombreMateria = @nombreMateria AND idMateria <> @idExcluir",
                conexion))
            {
                comando.Parameters.AddWithValue("@nombreMateria", nombreMateria);
                comando.Parameters.AddWithValue("@idExcluir", idExcluir);

                conexion.Open();

                return Convert.ToInt32(comando.ExecuteScalar()) > 0;
            }
        }
    }
}