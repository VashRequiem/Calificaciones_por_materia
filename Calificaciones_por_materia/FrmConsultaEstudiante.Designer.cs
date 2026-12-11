using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmConsultaEstudiante
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            dgvEstudiante = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEstudiante).BeginInit();
            SuspendLayout();

            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(30, 26);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Text = "Buscar";
            lblBuscar.TabIndex = 0;

            txtBuscar.Location = new Point(30, 55);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(600, 30);
            txtBuscar.PlaceholderText = "Buscar por nombre o matrícula";
            txtBuscar.TabIndex = 1;
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            // Consulta de solo lectura: la cuadrícula no permite editar ni borrar.
            dgvEstudiante.Location = new Point(30, 105);
            dgvEstudiante.Name = "dgvEstudiante";
            dgvEstudiante.Size = new Size(600, 340);
            dgvEstudiante.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEstudiante.AllowUserToAddRows = false;
            dgvEstudiante.AllowUserToDeleteRows = false;
            dgvEstudiante.ReadOnly = true;
            dgvEstudiante.MultiSelect = false;
            dgvEstudiante.RowHeadersVisible = false;
            dgvEstudiante.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEstudiante.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudiante.BackgroundColor = Color.White;
            dgvEstudiante.TabIndex = 2;

            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 475);
            MinimumSize = new Size(470, 350);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FrmConsultaEstudiante";
            Text = "Consulta de estudiantes";
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(dgvEstudiante);
            Load += FrmConsultaEstudiante_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEstudiante).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblBuscar = null!;
        private TextBox txtBuscar = null!;
        private DataGridView dgvEstudiante = null!;
    }
}
