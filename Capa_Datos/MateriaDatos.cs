using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    // Centraliza las consultas SQL de la entidad Materia.
    public class MateriaDatos
    {
        public static DataTable ListarMateria()
        {
            var tabla = new DataTable();

            // SqlDataAdapter carga los registros en una tabla en memoria.
            // using libera la conexión y los demás recursos al salir del bloque.
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "SELECT idMateria, nombreMateria, creditos FROM Materia", conexion))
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
                "INSERT INTO Materia (nombreMateria, creditos) VALUES (@nombreMateria, @creditos)", conexion))
            {
                // Los parámetros separan los valores del texto de la consulta SQL.
                comando.Parameters.AddWithValue("@nombreMateria", nombreMateria);
                comando.Parameters.AddWithValue("@creditos", creditos);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static void ModificarMateria(int idMateria, string nombreMateria, int creditos)
        {
            // El WHERE limita la modificación al registro seleccionado.
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "UPDATE Materia SET nombreMateria = @nombreMateria, creditos = @creditos WHERE idMateria = @idMateria", conexion))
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
            // Negocio comprueba las calificaciones antes de llamar a este método.
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "DELETE FROM Materia WHERE idMateria = @idMateria", conexion))
            {
                comando.Parameters.AddWithValue("@idMateria", idMateria);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static bool ExisteNombre(string nombreMateria, int idExcluir)
        {
            // COUNT devuelve cuántas materias tienen el mismo nombre.
            // Se excluye el ID de la materia que se está modificando.
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "SELECT COUNT(*) FROM Materia WHERE nombreMateria = @nombreMateria AND idMateria <> @idExcluir", conexion))
            {
                comando.Parameters.AddWithValue("@nombreMateria", nombreMateria);
                comando.Parameters.AddWithValue("@idExcluir", idExcluir);
                conexion.Open();
                return Convert.ToInt32(comando.ExecuteScalar()) > 0;
            }
        }
    }
}
