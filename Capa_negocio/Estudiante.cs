using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{

    public class Estudiante : EntidadBase
    {
        public int IdEstudiante { get; set; }
        public string NombreEstudiante { get; set; } = "";
        public string Matricula { get; set; } = "";

        public override string ObtenerResumen()
        {
            return Matricula + " - " + NombreEstudiante;
        }

        public override string ObtenerEtiqueta()
        {
            return NombreEstudiante;
        }
    }
}
