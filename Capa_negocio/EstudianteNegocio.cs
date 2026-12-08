using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data; //contiene el DataTable
using System.Text;

namespace CapaNegocio
{
    public class EstudianteNegocio : IOperacionesCrud<Estudiante>
    {
        //TODO: Para poder guardar los nombres de los estudiantes en C# tome la via mas entendible
        //para mi, en este caso cree el diccionario de los nombres como campo de mi
        //clase EstudianteNegocio, para luego obtener los nombres mediante metodos

        private static Dictionary<int, string> nombres = new Dictionary<int, string> //TODO: Creo el diccionario, el cual espera int para el id y string para el nombre
           {
               {1,"Freddo Goddofredo" },
               {2, "Wildomero Bardo" },
               {3, "Juan Elias" },
               {4, "Josue Martin" },
               {5, "Jorge Coladero" }
           };
        public static string ObtenerNombre(int idEstudiante)
        {
            //TODO: El if / else con ContainsKey protege el caso de un id sin nombre
            if (nombres.ContainsKey(idEstudiante))
            {
                return nombres[idEstudiante];
            }
            else
            {
                return "Estudiante " + idEstudiante; //TODO: Esto viene siendo una defensa a futuro, por si agregamos
                                                     //la opcion de permitir al usuario agregar estudiantes 
            }
        }

        public DataTable Listar()
        {
            return EstudianteDatos.ListarEstudiante();
        }
        private void ValidarDatos(Estudiante estudiante)
        {
            estudiante.NombreEstudiante = estudiante.NombreEstudiante.Trim();
            estudiante.Matricula = estudiante.Matricula.Trim();

            if (string.IsNullOrWhiteSpace(estudiante.NombreEstudiante))
            {
                throw new Exception("El nombre del estudiante es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(estudiante.Matricula))
            {
                throw new Exception("La matricula es obligatoria.");
            }

            if (EstudianteDatos.ExisteMatricula(estudiante.Matricula, estudiante.IdEstudiante))
            {
                throw new Exception("Ya existe un estudiante con esa matricula.");
            }
        }

        public void Agregar(Estudiante estudiante)
        {
            ValidarDatos(estudiante);

            EstudianteDatos.AgregarEstudiante(
                estudiante.NombreEstudiante,
                estudiante.Matricula);
        }

        public void Modificar(Estudiante estudiante)
        {
            ValidarDatos(estudiante);

            EstudianteDatos.ModificarEstudiante(
                estudiante.IdEstudiante,
                estudiante.NombreEstudiante,
                estudiante.Matricula);
        }

        public void Eliminar(int idEstudiante)
        {
            if (CalificacionDatos.ContarPorEstudiante(idEstudiante) > 0)
            {
                throw new Exception("No se puede eliminar: el estudiante tiene calificaciones.");
            }

            EstudianteDatos.EliminarEstudiante(idEstudiante);
        }
    }
}
