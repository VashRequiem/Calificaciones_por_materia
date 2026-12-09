using CapaDatos;
using System;
using System.Data;

namespace CapaNegocio
{
    public class EstudianteNegocio : IOperacionesCrud<Estudiante>
    {
        // Los nombres y matrículas se consultan directamente desde SQL Server.
        // Ya no se necesita el diccionario de nombres en memoria.
        public DataTable Listar()
        {
            return EstudianteDatos.ListarEstudiante();
        }

        private void ValidarDatos(Estudiante estudiante)
        {
            estudiante.NombreEstudiante = estudiante.NombreEstudiante.Trim();
            estudiante.Matricula = estudiante.Matricula.Trim();

            if (string.IsNullOrWhiteSpace(estudiante.NombreEstudiante))
                throw new Exception("El nombre del estudiante es obligatorio.");

            if (string.IsNullOrWhiteSpace(estudiante.Matricula))
                throw new Exception("La matricula es obligatoria.");

            // Al modificar, se excluye el ID del propio estudiante.
            if (EstudianteDatos.ExisteMatricula(estudiante.Matricula, estudiante.IdEstudiante))
                throw new Exception("Ya existe un estudiante con esa matricula.");
        }

        public void Agregar(Estudiante estudiante)
        {
            ValidarDatos(estudiante);
            EstudianteDatos.AgregarEstudiante(estudiante.NombreEstudiante, estudiante.Matricula);
        }

        public void Modificar(Estudiante estudiante)
        {
            ValidarDatos(estudiante);
            EstudianteDatos.ModificarEstudiante(estudiante.IdEstudiante,
                estudiante.NombreEstudiante, estudiante.Matricula);
        }

        public void Eliminar(int idEstudiante)
        {
            if (CalificacionDatos.ContarPorEstudiante(idEstudiante) > 0)
                throw new Exception("No se puede eliminar: el estudiante tiene calificaciones.");

            EstudianteDatos.EliminarEstudiante(idEstudiante);
        }
    }
}
