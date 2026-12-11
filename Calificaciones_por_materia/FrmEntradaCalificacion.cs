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
    // El formulario de entrada de calificaciones hereda de FrmEntradaBase que trae
    // el boton Habilitar y el metodo CambiarModo(). Cuando se llama a
    // CambiarModo(true/false) la base ejecuta HabilitarCampos /
    // DeshabilitarCampos y cada formulario hijo decide que controles bloquea en los override
    public partial class FrmEntradaCalificacion : FrmEntradaBase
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
                cboMateria.DataSource = new MateriaNegocio().Listar();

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

                //TODO: De momento muestra los Ids, luego hacer que muestre nombres
                MessageBox.Show("Se agrego: " + calificacion.ObtenerResumen()); // Muestra la frase armada por el override de Calificacion
                ConfigurarGrid.MostrarCalificaciones(dgvCalificacion, negocio.Listar());
                LimpiarCampos();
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
                ConfigurarGrid.MostrarCalificaciones(dgvCalificacion, negocio.Listar());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Bloquea los controles de captura; la base lo llama al abrir el formulario
        protected override void DeshabilitarCampos()
        {
            cboEstudiante.Enabled = false;
            cboMateria.Enabled = false;
            txtNota.Enabled = false;
            btnAgregar.Enabled = false;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // Desbloquea los controles cuando se pulsa Habilitar
        protected override void HabilitarCampos()
        {
            cboEstudiante.Enabled = true;
            cboMateria.Enabled = true;
            txtNota.Enabled = true;
            btnAgregar.Enabled = true;
            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        // Vacia la nota y vuelve los combos a la primera opcion, el if evita
        // un error: asignar SelectedIndex = 0 en un combo vacio lanzaria una excepcion
        protected override void LimpiarCampos()
        {
            txtNota.Clear();

            //Al llamar el metodo, tambien reseteara los combobox
            if (cboEstudiante.Items.Count > 0)
            {
                cboEstudiante.SelectedIndex = 0;
            }
            if (cboMateria.Items.Count > 0)
            {
                cboMateria.SelectedIndex = 0;
            }
        }

        // Pasa al modo de captura:
        private void btnHabilitar_Click(object sender, EventArgs e)
        {
            CambiarModo(true);
        }
    }
}
