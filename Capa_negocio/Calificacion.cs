using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public class Calificacion : EntidadBase //TODo: Calificacion es la clase / molde. Define qué datos tiene una calificación,
                                            //pero no contiene ninguna nota real. Hereda de EntidadBase para implementar con override los metodos

    {
        public int IdCalificaciones { get; set; } //TODO: Esta es la estructura de las propiedades de la clase, getter y setter.
        public int IdEstudiante { get; set; }
        public int IdMateria { get; set; }
        public decimal Nota { get; set; }

        public override string ObtenerResumen() 
        {
            return "Estudiante " + IdEstudiante + ", materia " + IdMateria + ": " + Nota; // Muestra los datos del estudiante con la materia y nota
        }


        // Nombre corto de la calificacion: su nota. Nota es decimal y el
        // metodo debe devolver texto, por eso se convierte con ToString().
        public override string ObtenerEtiqueta()
        {
            return Nota.ToString(); //hace que nota sea un string 
        }
    }
}
