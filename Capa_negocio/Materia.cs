namespace CapaNegocio
{
    public class Materia : EntidadBase
    {
        public int IdMateria { get; set; }

        public string NombreMateria { get; set; } = "";

        public int Creditos { get; set; }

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