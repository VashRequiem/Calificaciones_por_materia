using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CapaNegocio
{
    public class MateriaNegocio
    {
        public DataTable Listar() 
        {
            return MateriaDatos.ListarMateria();
        }
    }
}
