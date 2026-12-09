using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmEntradaMateria
    {
        private System.ComponentModel.IContainer components = null;

        // Libera los recursos utilizados por el formulario.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblNombreMateria = new Label();
            lblCreditos = new Label();
            lblMaterias = new Label();

            txtNombreMateria = new TextBox();
            txtCreditos = new TextBox();

            btnHabilitar = new Button();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();

            dgvMateria = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)
                dgvMateria).BeginInit();

            SuspendLayout();

            // Etiqueta del nombre de la materia.
            lblNombreMateria.AutoSize = true;
            lblNombreMateria.Location = new Point(40, 105);
            lblNombreMateria.Name = "lblNombreMateria";
            lblNombreMateria.Text = "Nombre de la materia";

            // Etiqueta de los créditos.
            lblCreditos.AutoSize = true;
            lblCreditos.Location = new Point(420, 105);
            lblCreditos.Name = "lblCreditos";
            lblCreditos.Text = "Créditos";

            // Campo para escribir el nombre.
            txtNombreMateria.Location = new Point(40, 135);
            txtNombreMateria.Name = "txtNombreMateria";
            txtNombreMateria.Size = new Size(350, 30);
            txtNombreMateria.TabIndex = 1;

            // Campo para introducir los créditos.
            txtCreditos.Location = new Point(420, 135);
            txtCreditos.Name = "txtCreditos";
            txtCreditos.Size = new Size(210, 30);
            txtCreditos.TabIndex = 2;

            // Habilita el modo de captura.
            btnHabilitar.Location = new Point(40, 50);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(186, 37);
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.TabIndex = 0;
            btnHabilitar.UseVisualStyleBackColor = true;
            btnHabilitar.Click += btnHabilitar_Click;

            // Botón Agregar.
            btnAgregar.Location = new Point(40, 185);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(186, 37);
            btnAgregar.Text = "Agregar";
            btnAgregar.TabIndex = 3;
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;

            // Botón Modificar.
            btnModificar.Location = new Point(241, 185);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(186, 37);
            btnModificar.Text = "Modificar";
            btnModificar.TabIndex = 4;
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;

            // Botón Eliminar.
            btnEliminar.Location = new Point(444, 185);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(186, 37);
            btnEliminar.Text = "Eliminar";
            btnEliminar.TabIndex = 5;
            btnEliminar.BackColor = Color.PaleVioletRed;
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;

            // Etiqueta de la tabla.
            lblMaterias.AutoSize = true;
            lblMaterias.Location = new Point(40, 240);
            lblMaterias.Name = "lblMaterias";
            lblMaterias.Text = "Materias registradas";

            // Configuración de la cuadrícula.
            // Solo permite visualizar y seleccionar registros.
            dgvMateria.Location = new Point(40, 270);
            dgvMateria.Name = "dgvMateria";
            dgvMateria.Size = new Size(590, 220);
            dgvMateria.BackgroundColor = Color.Linen;
            dgvMateria.ReadOnly = true;
            dgvMateria.MultiSelect = false;
            dgvMateria.AllowUserToAddRows = false;
            dgvMateria.AllowUserToDeleteRows = false;
            dgvMateria.RowHeadersVisible = false;
            dgvMateria.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvMateria.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvMateria.TabIndex = 6;
            dgvMateria.CellClick += dgvMateria_CellClick;

            // Configuración general del formulario.
            // Los primeros 40 píxeles quedan libres
            // para el indicador heredado de FrmEntradaBase.
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;

            BackColor = Color.Beige;
            ClientSize = new Size(660, 520);

            Font = new Font(
                "Segoe UI", 10.2F,
                FontStyle.Regular, GraphicsUnit.Point);

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Name = "FrmEntradaMateria";
            Text = "Entrada de materias";

            Controls.Add(lblNombreMateria);
            Controls.Add(lblCreditos);
            Controls.Add(lblMaterias);
            Controls.Add(txtNombreMateria);
            Controls.Add(txtCreditos);
            Controls.Add(btnHabilitar);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvMateria);

            Load += FrmEntradaMateria_Load;

            ((System.ComponentModel.ISupportInitialize)
                dgvMateria).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreMateria;
        private Label lblCreditos;
        private Label lblMaterias;

        private TextBox txtNombreMateria;
        private TextBox txtCreditos;

        private Button btnHabilitar;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;

        private DataGridView dgvMateria;
    }
}