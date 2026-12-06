using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public abstract class EntidadBase
    {
        public virtual string ObtenerResumen()
        {
            return "";
        }

        public virtual string ObtenerEtiqueta() 
        {
            return "";
        }
    }
}
