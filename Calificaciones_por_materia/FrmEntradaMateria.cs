using System;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmEntradaMateria : FrmEntradaBase
    {
        // Instancia de la capa de negocio.
        // El formulario nunca accede directamente a SQL Server.
        private readonly MateriaNegocio negocio = new MateriaNegocio();

        public FrmEntradaMateria()
        {
            InitializeComponent();
        }

        // Sobrescribimos los métodos de FrmEntradaBase
        // para indicar cuáles controles deben habilitarse.
        protected override void HabilitarCampos()
        {
            txtNombreMateria.Enabled = true;
            txtCreditos.Enabled = true;

            btnAgregar.Enabled = true;
            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;

            btnHabilitar.Enabled = false;

            txtNombreMateria.Focus();
        }

        // La clase base ejecuta este método al abrir
        // el formulario en modo de solo lectura.
        protected override void DeshabilitarCampos()
        {
            txtNombreMateria.Enabled = false;
            txtCreditos.Enabled = false;

            btnAgregar.Enabled = false;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;

            btnHabilitar.Enabled = true;
        }

        // Limpia los controles después de realizar
        // una operación correctamente.
        protected override void LimpiarCampos()
        {
            txtNombreMateria.Clear();
            txtCreditos.Clear();

            dgvMateria.ClearSelection();
            txtNombreMateria.Focus();
        }

        // Obtiene los registros mediante la capa de negocio
        // y los muestra en el DataGridView.
        private void CargarMaterias()
        {
            dgvMateria.DataSource = negocio.Listar();

            // El ID se oculta visualmente, pero sigue
            // disponible para modificar y eliminar.
            if (dgvMateria.Columns["idMateria"]
                is DataGridViewColumn columnaId)
            {
                columnaId.Visible = false;
            }

            if (dgvMateria.Columns["nombreMateria"]
                is DataGridViewColumn columnaNombre)
            {
                columnaNombre.HeaderText = "Materia";
            }

            if (dgvMateria.Columns["creditos"]
                is DataGridViewColumn columnaCreditos)
            {
                columnaCreditos.HeaderText = "Créditos";
            }

            dgvMateria.ClearSelection();
        }

        // Al abrir el formulario se cargan automáticamente
        // las materias registradas.
        private void FrmEntradaMateria_Load(
            object? sender, EventArgs e)
        {
            try
            {
                CargarMaterias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las materias: "
                    + ex.Message);
            }
        }

        // CambiarModo pertenece a FrmEntradaBase.
        // Activa la captura y actualiza el aviso de modo.
        private void btnHabilitar_Click(
            object? sender, EventArgs e)
        {
            CambiarModo(true);
        }

        // Convierte los datos de los controles en un objeto Materia.
        // TryParse evita errores si el usuario escribe letras.
        // Las reglas de negocio se validan en MateriaNegocio.
        private Materia? LeerMateria()
        {
            if (!int.TryParse(txtCreditos.Text, out int creditos))
            {
                MessageBox.Show(
                    "Escriba unos créditos válidos (solo números enteros).");

                txtCreditos.Focus();
                return null;
            }

            return new Materia
            {
                NombreMateria = txtNombreMateria.Text,
                Creditos = creditos
            };
        }

        // CREATE: registra una materia nueva.
        private void btnAgregar_Click(
            object? sender, EventArgs e)
        {
            try
            {
                Materia? materia = LeerMateria();

                if (materia == null)
                {
                    return;
                }

                // Negocio valida nombre, créditos y duplicados.
                negocio.Agregar(materia);

                CargarMaterias();
                LimpiarCampos();

                MessageBox.Show(
                    "Materia agregada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // UPDATE: modifica la materia seleccionada.
        private void btnModificar_Click(
            object? sender, EventArgs e)
        {
            try
            {
                if (dgvMateria.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una materia.");
                    return;
                }

                Materia? materia = LeerMateria();

                if (materia == null)
                {
                    return;
                }

                // Recuperamos el ID oculto de la fila seleccionada
                // para modificar el registro correcto.
                materia.IdMateria = Convert.ToInt32(
                    dgvMateria.SelectedRows[0]
                    .Cells["idMateria"].Value);

                negocio.Modificar(materia);

                CargarMaterias();
                LimpiarCampos();

                MessageBox.Show(
                    "Materia modificada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // DELETE: solicita confirmación antes de eliminar.
        private void btnEliminar_Click(
            object? sender, EventArgs e)
        {
            try
            {
                if (dgvMateria.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una materia.");
                    return;
                }

                int idMateria = Convert.ToInt32(
                    dgvMateria.SelectedRows[0]
                    .Cells["idMateria"].Value);

                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar esta materia?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    // La capa de negocio impide eliminar
                    // materias que tengan calificaciones.
                    negocio.Eliminar(idMateria);

                    CargarMaterias();
                    LimpiarCampos();

                    MessageBox.Show(
                        "Materia eliminada correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Al seleccionar una fila, mostramos sus datos
        // en las cajas de texto para facilitar la modificación.
        private void dgvMateria_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila =
                    dgvMateria.Rows[e.RowIndex];

                txtNombreMateria.Text = Convert.ToString(
                    fila.Cells["nombreMateria"].Value);

                txtCreditos.Text = Convert.ToString(
                    fila.Cells["creditos"].Value);
            }
        }
    }
}