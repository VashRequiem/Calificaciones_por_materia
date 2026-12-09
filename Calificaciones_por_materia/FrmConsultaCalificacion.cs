using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmConsultaCalificacion : Form
    {
        private readonly CalificacionNegocio negocio = new CalificacionNegocio();
        public FrmConsultaCalificacion()
        {
            InitializeComponent();
        }
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try
            {
                //TODO: Dejan las dos etiquetas vacías ("" es un texto sin caracteres), es decir que
                //se hace al inicio para borrar el resultado de la consulta anterior.
                lblPromedio.Text = "";
                lblCondicion.Text = "";

                //TODO: Leo que estudiante eligio el usuario
                int idEstudiante = Convert.ToInt32(cboEstudiante.SelectedValue);
                //TODO: Le pido a negocio sus calificaciones y las pongo en el grid
                DataTable tabla = negocio.ListarPorEstudiante(idEstudiante);
                ConfigurarGrid.MostrarCalificaciones(dgvCalificacion, tabla);

                decimal promedio = CalificacionNegocio.CalcularPromedio(tabla);
                string condicion = CalificacionNegocio.ObtenerCondicion(promedio);

                lblPromedio.Text = "Promedio: " + Math.Round(promedio, 2); //TODO: Uso Math.Round para redondear a dos decimales. C# convierte el número a texto solo
                lblCondicion.Text = condicion; //TODO: Muestra lo que devolvió ObtenerCondicion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmConsultaCalificacion_Load(object sender, EventArgs e)
        {
            try
            {
                cboEstudiante.DisplayMember = "nombreEstudiante";
                cboEstudiante.ValueMember = "idEstudiante";
                cboEstudiante.DataSource = new EstudianteNegocio().Listar();


            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos: " + ex.Message);
            }
        }
    }
}
