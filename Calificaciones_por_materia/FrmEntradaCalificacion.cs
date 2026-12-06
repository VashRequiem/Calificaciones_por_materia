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
    public partial class FrmEntradaCalificacion : Form
    {
        public FrmEntradaCalificacion()
        {
            InitializeComponent();
        }

        private readonly CalificacionNegocio negocio = new CalificacionNegocio();



        private void btnListar_Click(object sender, EventArgs e)
        {
            try
            {
                //dgvCalificacion.DataSource = CalificacionNegocio.Listar();
                 ConfigurarGrid.MostrarCalificaciones(dgvCalificacion, negocio.Listar());
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la lista de calificaciones: " + ex.Message);
            }
        }

        private void cboMateria_SelectedIndexChanged(object sender, EventArgs e)
        {
            //TODO: Comprobando que se guardan los Ids con las materias de forma correcta
            // La comprobacion funciona, mostrando el id asociado a cada materia seleccionada
            /*
            if (cboMateria.SelectedValue != null) 
            {
                MessageBox.Show(cboMateria.SelectedValue.ToString());
            }*/


        }

        private void FrmCalificacion_Load(object sender, EventArgs e)
        {
            try
            {
                cboMateria.DisplayMember = "nombreMateria";
                cboMateria.ValueMember = "idMateria";
                cboMateria.DataSource =  new MateriaNegocio().Listar();

                cboEstudiante.DisplayMember = "nombreEstudiante";
                cboEstudiante.ValueMember = "idEstudiante";
                cboEstudiante.DataSource = new EstudianteNegocio().Listar();


            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos: " + ex.Message);
            }
        }

        private void cboEstudiante_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*if (cboEstudiante.SelectedValue != null)
            {
                MessageBox.Show(cboEstudiante.SelectedValue.ToString());
            }*/
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal nota;
                if (!decimal.TryParse(txtNota.Text, out nota)) //TODO: decimal.TryParse intenta convertir el texto y
                                                               //responde true si pudo o false si no ( “abc” o con el campo vacío). 
                                                               //como estoy negando '!', es "si no puedes convertirlo"
                                                               //out es la forma de pedirle que deje un numero dentro de "Nota"
                {
                    MessageBox.Show("Escriba una nota valida (Solo numeros)");
                    return; //TODO: Dentro del mismo if, salgo del metodo, es decir:
                            //luego de mostrar el mensaje, para salir del metodo y no seguir con un valor invalido 
                }
                //TODO: Creo un objeto vacío a partir del molde y las tres líneas siguientes llenan sus propiedades
                //con lo que lee de los controles del FrmCalificacion.
                var calificacion = new Calificacion();
                calificacion.IdEstudiante = Convert.ToInt32(cboEstudiante.SelectedValue); //TODO: SelectedValue devuelve un tipo genérico (object)
                                                                                          //así que hay que convertirlo a int para que encaje con IdEstudiante.
                                                                                          //Ese valor es el id que guarda el combo por detrás.
                calificacion.IdMateria = Convert.ToInt32(cboMateria.SelectedValue);
                calificacion.Nota = nota;

                negocio.Agregar(calificacion); //TODO: Si negocio lanza un throw el método se detiene aquí y salta directo al catch
                //Esta parte me ayuda a limpiar los campos después de guardar y mostrar los datos actualizados en el grid.
                txtNota.Clear();
                //dgvCalificacion.DataSource = CalificacionNegocio.Listar();
                ConfigurarGrid.MostrarCalificaciones(dgvCalificacion, negocio.Listar());
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCalificacion.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una fila de la lista");
                    return;
                }

                int id = Convert.ToInt32(dgvCalificacion.CurrentRow.Cells["idCalificaciones"].Value);

                DialogResult respuesta = MessageBox.Show("Eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo);
                if (respuesta == DialogResult.Yes)
                {
                    negocio.Eliminar(id);
                    //dgvCalificacion.DataSource = CalificacionNegocio.Listar();
                    ConfigurarGrid.MostrarCalificaciones(dgvCalificacion, negocio.Listar());
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void dgvCalificacion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCalificacion.CurrentRow != null)
            {
                txtNota.Text = dgvCalificacion.CurrentRow.Cells["nota"].Value.ToString();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCalificacion.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione la fila para modificar su nota.");
                    return;
                }
                decimal nota;
                if (!decimal.TryParse(txtNota.Text, out nota))
                {
                    MessageBox.Show("Introduzca una nota valida (solo numeros).");
                    return;
                }
                var calificacion = new Calificacion();
                calificacion.IdCalificaciones = Convert.ToInt32(dgvCalificacion.CurrentRow.Cells["idCalificaciones"].Value);
                calificacion.Nota = nota;

                negocio.Modificar(calificacion);
                txtNota.Clear();
                //dgvCalificacion.DataSource = CalificacionNegocio.Listar();
                ConfigurarGrid.MostrarCalificaciones(dgvCalificacion, negocio.Listar());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

       /* private void MostrarCalificaciones(DataTable tabla)
        {
            dgvCalificacion.DataSource = tabla;

            dgvCalificacion.Columns["idCalificaciones"].Visible = false;
            dgvCalificacion.Columns["idEstudiante"].Visible = false;

            dgvCalificacion.Columns["nombreEstudiante"].DisplayIndex = 0;
        }*/

    }
}
