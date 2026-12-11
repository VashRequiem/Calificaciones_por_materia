using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    // La interfaz establece las operaciones que debe implementar esta clase.
    // Aquí se validan las reglas del negocio antes de acceder a Datos.
    public class MateriaNegocio : IOperacionesCrud<Materia>
    {
        public DataTable Listar()
        {
            return MateriaDatos.ListarMateria();
        }

        // Las mismas validaciones sirven para agregar y modificar.
        private void ValidarDatos(Materia materia)
        {
            materia.NombreMateria = materia.NombreMateria.Trim();

            if (string.IsNullOrWhiteSpace(materia.NombreMateria))
                throw new Exception("El nombre de la materia es obligatorio.");

            if (materia.Creditos < 1 || materia.Creditos > 10)
                throw new Exception("Los creditos deben estar entre 1 y 10.");

            // El ID permite excluir el registro actual al modificarlo.
            if (MateriaDatos.ExisteNombre(materia.NombreMateria, materia.IdMateria))
                throw new Exception("Ya existe una materia con ese nombre.");
        }

        public void Agregar(Materia materia)
        {
            ValidarDatos(materia);
            MateriaDatos.AgregarMateria(materia.NombreMateria, materia.Creditos);
        }

        public void Modificar(Materia materia)
        {
            ValidarDatos(materia);
            MateriaDatos.ModificarMateria(materia.IdMateria, materia.NombreMateria, materia.Creditos);
        }

        public void Eliminar(int idMateria)
        {
            // No se puede eliminar una materia asociada a calificaciones.
            if (CalificacionDatos.ContarPorMateria(idMateria) > 0)
                throw new Exception("No se puede eliminar: la materia tiene calificaciones.");

            MateriaDatos.EliminarMateria(idMateria);
        }

        // TODO: Agregar pruebas automatizadas de integración para el CRUD de materias.
    }
}
