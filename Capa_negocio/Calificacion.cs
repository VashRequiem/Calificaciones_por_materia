using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public class Calificacion : EntidadBase //TODO: Calificacion es la clase / molde. Define qué datos tiene una calificación,
                                            //pero no contiene ninguna nota real. 

    {
        public int IdCalificaciones { get; set; } //TODO: Esta es la estructura de las propiedades de la clase, getter y setter.
        public int IdEstudiante { get; set; }
        public int IdMateria { get; set; }
        public decimal Nota { get; set; }

        public override string ObtenerResumen() 
        {
            return "Estudiante " + IdEstudiante + ", materia " + IdMateria + ": " + Nota;
        }

        public override string ObtenerEtiqueta()
        {
            return Nota.ToString();
        }
    }
}
