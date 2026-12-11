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
                // Se borran las etiquetas primero si la consulta falla o el estudiante no tiene
                // notas, CalcularPromedio lanza una excepcion, el codigo salta al catch y estas
                // lineas ya no se ejecutan; asi no queda el resultado del estudiante anterior.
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

        // DataBindingComplete se dispara cada vez que el grid termina de cargar o reordenar datos, por eso los colores se reaplican solos
        private void dgvCalificacion_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) //sender: quien dispara el evento
        {
            foreach (DataGridViewRow fila in dgvCalificacion.Rows) 
            {
                //TODO: lee la nota, fila.Cells["nota"] es la celda de esa fila en la columna llamada nota Y
                //Value devuelve el object del grid y se convierte a decimal para que la nota sea del tipo que requiere EstaAprobado
                decimal nota = Convert.ToDecimal(fila.Cells["nota"].Value);

                if (CalificacionNegocio.EstaAprobado(nota)) //Llama a negocio con la nota y utiliza EstaAprobado para luego pintar del color correcto
                {
                    fila.DefaultCellStyle.BackColor = Tema.Aprobado; //Pinta la fila acorde al color correspondiente, DefaultCellStyle es el estilo base de la fila
                }
                else
                {
                    fila.DefaultCellStyle.BackColor = Tema.Reprobado;
                }

                fila.DefaultCellStyle.ForeColor = Tema.Texto; //El color de texto que tenemos en nuestro Tema
            }
        }
    }
}
