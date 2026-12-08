using System;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmEntradaEstudiante : Form
    {
        private readonly EstudianteNegocio negocio = new EstudianteNegocio();

        public FrmEntradaEstudiante()
        {
            InitializeComponent();

            btnAgregar.Click += btnAgregar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            dgvEstudiante.CellClick += dgvEstudiante_CellClick;

            txtNombre.MaxLength = 100;
            txtMatricula.MaxLength = 20;

            dgvEstudiante.ReadOnly = true;
            dgvEstudiante.MultiSelect = false;
            dgvEstudiante.AllowUserToAddRows = false;
            dgvEstudiante.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void CargarEstudiantes()
        {
            dgvEstudiante.DataSource = negocio.Listar();

            if (dgvEstudiante.Columns["idEstudiante"] is DataGridViewColumn columna)
            {
                columna.Visible = false;
            }

            dgvEstudiante.ClearSelection();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtMatricula.Clear();
            dgvEstudiante.ClearSelection();
            txtNombre.Focus();
        }

        private void FrmEntradaEstudiante_Load(object? sender, EventArgs e)
        {
            try
            {
                CargarEstudiantes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                Estudiante estudiante = new Estudiante();

                estudiante.NombreEstudiante = txtNombre.Text;
                estudiante.Matricula = txtMatricula.Text;

                negocio.Agregar(estudiante);

                CargarEstudiantes();
                LimpiarCampos();

                MessageBox.Show("Estudiante agregado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModificar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvEstudiante.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un estudiante.");
                    return;
                }

                Estudiante estudiante = new Estudiante();

                estudiante.IdEstudiante = Convert.ToInt32(
                    dgvEstudiante.SelectedRows[0].Cells["idEstudiante"].Value);

                estudiante.NombreEstudiante = txtNombre.Text;
                estudiante.Matricula = txtMatricula.Text;

                negocio.Modificar(estudiante);

                CargarEstudiantes();
                LimpiarCampos();

                MessageBox.Show("Estudiante modificado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvEstudiante.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un estudiante.");
                    return;
                }

                int idEstudiante = Convert.ToInt32(
                    dgvEstudiante.SelectedRows[0].Cells["idEstudiante"].Value);

                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar este estudiante?",
                    "Confirmar eliminacion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    negocio.Eliminar(idEstudiante);

                    CargarEstudiantes();
                    LimpiarCampos();

                    MessageBox.Show("Estudiante eliminado correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvEstudiante_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvEstudiante.Rows[e.RowIndex];

                txtNombre.Text = Convert.ToString(
                    fila.Cells["nombreEstudiante"].Value);

                txtMatricula.Text = Convert.ToString(
                    fila.Cells["matricula"].Value);
            }
        }
    }
}