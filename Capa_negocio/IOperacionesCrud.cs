using System;
using System.Collections.Generic;
using System.Text;
using System.Data; //TODO: Este es necesrio dado que usamos DataTable

namespace CapaNegocio
{
    public interface IOperacionesCrud<T> where T : EntidadBase // operaciones CRUD para estudiante,
                                                               // donde T solo puede ser un tipo que herede de EntidadBase
    {
        // En una interfaz todo es public por defecto,
        // aca solo estan las firmas de la interfaz.
        DataTable Listar(); 
        void Agregar( T entidad);   //tanto Agregar como modificar
                                    //reciben a la entidad completa, si Negocio recibe
                                    //un estudiante con nombre y matricula, valida y llama a datos 
        void Modificar(T entidad);
        void Eliminar( int id); // Para borrar solo hace falta el ID
    }
}
