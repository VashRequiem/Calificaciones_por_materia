using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class MateriaNegocio : IOperacionesCrud<Materia>
    {
        public DataTable Listar()
        {
            return MateriaDatos.ListarMateria();
        }

        private void ValidarDatos(Materia materia)
        {
            materia.NombreMateria = materia.NombreMateria.Trim();

            if (string.IsNullOrWhiteSpace(materia.NombreMateria))
            {
                throw new Exception(
                    "El nombre de la materia es obligatorio.");
            }

            if (materia.Creditos < 1 || materia.Creditos > 10)
            {
                throw new Exception(
                    "Los creditos deben estar entre 1 y 10.");
            }

            if (MateriaDatos.ExisteNombre(
                materia.NombreMateria, materia.IdMateria))
            {
                throw new Exception(
                    "Ya existe una materia con ese nombre.");
            }
        }

        public void Agregar(Materia materia)
        {
            ValidarDatos(materia);

            MateriaDatos.AgregarMateria(
                materia.NombreMateria,
                materia.Creditos);
        }

        public void Modificar(Materia materia)
        {
            ValidarDatos(materia);

            MateriaDatos.ModificarMateria(
                materia.IdMateria,
                materia.NombreMateria,
                materia.Creditos);
        }

        public void Eliminar(int idMateria)
        {
            if (CalificacionDatos.ContarPorMateria(idMateria) > 0)
            {
                throw new Exception(
                    "No se puede eliminar: la materia tiene calificaciones.");
            }

            MateriaDatos.EliminarMateria(idMateria);
        }
    }
}