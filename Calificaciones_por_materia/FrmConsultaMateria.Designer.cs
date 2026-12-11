using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmConsultaMateria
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
            dgvMateria = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMateria).BeginInit();
            SuspendLayout();

            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(30, 26);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Text = "Buscar";
            lblBuscar.TabIndex = 0;

            txtBuscar.Location = new Point(30, 55);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(600, 30);
            txtBuscar.PlaceholderText = "Buscar por nombre de materia";
            txtBuscar.TabIndex = 1;
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            // Consulta de solo lectura: la cuadrícula no permite editar ni borrar.
            dgvMateria.Location = new Point(30, 105);
            dgvMateria.Name = "dgvMateria";
            dgvMateria.Size = new Size(600, 340);
            dgvMateria.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMateria.AllowUserToAddRows = false;
            dgvMateria.AllowUserToDeleteRows = false;
            dgvMateria.ReadOnly = true;
            dgvMateria.MultiSelect = false;
            dgvMateria.RowHeadersVisible = false;
            dgvMateria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMateria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMateria.BackgroundColor = Color.White;
            dgvMateria.TabIndex = 2;

            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 475);
            MinimumSize = new Size(470, 350);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FrmConsultaMateria";
            Text = "Consulta de materias";
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(dgvMateria);
            Load += FrmConsultaMateria_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMateria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblBuscar = null!;
        private TextBox txtBuscar = null!;
        private DataGridView dgvMateria = null!;
    }
}
