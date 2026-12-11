namespace CapaNegocio
{
    // Modelo de la materia. Hereda de EntidadBase para cumplir el contrato CRUD.
    public class Materia : EntidadBase
    {
        public int IdMateria { get; set; }
        public string NombreMateria { get; set; } = "";
        public int Creditos { get; set; }

        // override permite dar una representación propia a cada entidad.
        public override string ObtenerResumen()
        {
            return NombreMateria + " - " + Creditos + " creditos";
        }

        public override string ObtenerEtiqueta()
        {
            return NombreMateria;
        }
    }
}
