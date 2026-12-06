namespace CapaPresentacion
{
    partial class FrmConsultaCalificacion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCondicion = new Label();
            lblPromedio = new Label();
            btnConsultar = new Button();
            cboEstudiante = new ComboBox();
            dgvCalificacion = new DataGridView();
            lblEstudiante = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCalificacion).BeginInit();
            SuspendLayout();
            // 
            // lblCondicion
            // 
            lblCondicion.AutoSize = true;
            lblCondicion.Location = new Point(733, 203);
            lblCondicion.Margin = new Padding(4, 0, 4, 0);
            lblCondicion.Name = "lblCondicion";
            lblCondicion.Size = new Size(92, 25);
            lblCondicion.TabIndex = 16;
            lblCondicion.Text = "Condicion";
            // 
            // lblPromedio
            // 
            lblPromedio.AutoSize = true;
            lblPromedio.Location = new Point(733, 178);
            lblPromedio.Margin = new Padding(4, 0, 4, 0);
            lblPromedio.Name = "lblPromedio";
            lblPromedio.Size = new Size(90, 25);
            lblPromedio.TabIndex = 15;
            lblPromedio.Text = "Promedio";
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(714, 127);
            btnConsultar.Margin = new Padding(4, 5, 4, 5);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(123, 38);
            btnConsultar.TabIndex = 14;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // cboEstudiante
            // 
            cboEstudiante.FormattingEnabled = true;
            cboEstudiante.Location = new Point(74, 137);
            cboEstudiante.Margin = new Padding(4, 5, 4, 5);
            cboEstudiante.Name = "cboEstudiante";
            cboEstudiante.Size = new Size(171, 33);
            cboEstudiante.TabIndex = 13;
            // 
            // dgvCalificacion
            // 
            dgvCalificacion.BackgroundColor = Color.Linen;
            dgvCalificacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalificacion.Location = new Point(42, 343);
            dgvCalificacion.Margin = new Padding(4, 5, 4, 5);
            dgvCalificacion.Name = "dgvCalificacion";
            dgvCalificacion.RowHeadersWidth = 62;
            dgvCalificacion.Size = new Size(847, 333);
            dgvCalificacion.TabIndex = 12;
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new Point(74, 107);
            lblEstudiante.Margin = new Padding(4, 0, 4, 0);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new Size(94, 25);
            lblEstudiante.TabIndex = 17;
            lblEstudiante.Text = "Estudiante";
            // 
            // FrmConsultaCalificacion
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 894);
            Controls.Add(lblEstudiante);
            Controls.Add(lblCondicion);
            Controls.Add(lblPromedio);
            Controls.Add(btnConsultar);
            Controls.Add(cboEstudiante);
            Controls.Add(dgvCalificacion);
            Name = "FrmConsultaCalificacion";
            Text = "Consulta de calificaciones";
            Load += FrmConsultaCalificacion_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCalificacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCondicion;
        private Label lblPromedio;
        private Button btnConsultar;
        private ComboBox cboEstudiante;
        private DataGridView dgvCalificacion;
        private Label lblEstudiante;
    }
}