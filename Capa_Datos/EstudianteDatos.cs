using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CapaDatos
{
    public class EstudianteDatos
    {
        public static DataTable ListarEstudiante()
        {
            var tabla = new DataTable();
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand("SELECT idEstudiante, nombre AS nombreEstudiante, matricula FROM Estudiante", conexion))
            using (var adaptador = new SqlDataAdapter(comando))
            {
                adaptador.Fill(tabla);
            }
            return tabla;
        }
        public static void AgregarEstudiante(string nombre, string matricula)
        {
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "INSERT INTO Estudiante (nombre, matricula) VALUES (@nombre, @matricula)", conexion))
            {
                comando.Parameters.AddWithValue("@nombre", nombre);
                comando.Parameters.AddWithValue("@matricula", matricula);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static void ModificarEstudiante(int idEstudiante, string nombre, string matricula)
        {
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "UPDATE Estudiante SET nombre = @nombre, matricula = @matricula WHERE idEstudiante = @idEstudiante", conexion))
            {
                comando.Parameters.AddWithValue("@idEstudiante", idEstudiante);
                comando.Parameters.AddWithValue("@nombre", nombre);
                comando.Parameters.AddWithValue("@matricula", matricula);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static void EliminarEstudiante(int idEstudiante)
        {
            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "DELETE FROM Estudiante WHERE idEstudiante = @idEstudiante", conexion))
            {
                comando.Parameters.AddWithValue("@idEstudiante", idEstudiante);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static bool ExisteMatricula(string matricula, int idExcluir)
        {
            int cantidad;

            using (var conexion = new SqlConnection(Conexion.Cadena))
            using (var comando = new SqlCommand(
                "SELECT COUNT(*) FROM Estudiante WHERE matricula = @matricula AND idEstudiante <> @idExcluir", conexion))
            {
                comando.Parameters.AddWithValue("@matricula", matricula);
                comando.Parameters.AddWithValue("@idExcluir", idExcluir);
                conexion.Open();
                cantidad = Convert.ToInt32(comando.ExecuteScalar());
            }

            return cantidad > 0;
        }
    }
}
