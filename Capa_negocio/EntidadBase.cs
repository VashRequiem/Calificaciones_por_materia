using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    // Nuestra clase abstracta EntidadBase, para que sirve? una variable
    // EntidadBase puede guardar una Calificacion, un Estudiante o una Materia
    // y al llamar ObtenerResumen() se ejecuta la versión de la hija.
    public abstract class EntidadBase
    {
        public virtual string ObtenerResumen()
        {
            return "";
        }

        public virtual string ObtenerEtiqueta() // Texto corto para identificar la entidad, por ejemplo en un combo.
        {
            return "";
        }
    }
}
