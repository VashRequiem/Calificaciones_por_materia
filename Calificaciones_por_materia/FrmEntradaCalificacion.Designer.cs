namespace CapaPresentacion
{
    partial class FrmEntradaCalificacion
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
            dgvCalificacion = new DataGridView();
            btnListar = new Button();
            cboMateria = new ComboBox();
            cboEstudiante = new ComboBox();
            btnAgregar = new Button();
            txtNota = new TextBox();
            lblNota = new Label();
            btnEliminar = new Button();
            btnModificar = new Button();
            lblEstudiante = new Label();
            label2 = new Label();
            lblCalificaciones = new Label();
            btnHabilitar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCalificacion).BeginInit();
            SuspendLayout();
            // 
            // dgvCalificacion
            // 
            dgvCalificacion.BackgroundColor = Color.Linen;
            dgvCalificacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalificacion.Location = new Point(59, 372);
            dgvCalificacion.Margin = new Padding(3, 4, 3, 4);
            dgvCalificacion.Name = "dgvCalificacion";
            dgvCalificacion.RowHeadersWidth = 62;
            dgvCalificacion.Size = new Size(678, 266);
            dgvCalificacion.TabIndex = 0;
            dgvCalificacion.CellClick += dgvCalificacion_CellClick;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(343, 186);
            btnListar.Margin = new Padding(3, 4, 3, 4);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(86, 30);
            btnListar.TabIndex = 1;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // cboMateria
            // 
            cboMateria.FormattingEnabled = true;
            cboMateria.Location = new Point(218, 132);
            cboMateria.Margin = new Padding(3, 4, 3, 4);
            cboMateria.Name = "cboMateria";
            cboMateria.Size = new Size(138, 28);
            cboMateria.TabIndex = 2;
            cboMateria.SelectedIndexChanged += cboMateria_SelectedIndexChanged;
            // 
            // cboEstudiante
            // 
            cboEstudiante.FormattingEnabled = true;
            cboEstudiante.Location = new Point(65, 134);
            cboEstudiante.Margin = new Padding(3, 4, 3, 4);
            cboEstudiante.Name = "cboEstudiante";
            cboEstudiante.Size = new Size(138, 28);
            cboEstudiante.TabIndex = 3;
            cboEstudiante.SelectedIndexChanged += cboEstudiante_SelectedIndexChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(65, 186);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(86, 30);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtNota
            // 
            txtNota.Location = new Point(363, 132);
            txtNota.Margin = new Padding(3, 4, 3, 4);
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(65, 27);
            txtNota.TabIndex = 5;
            // 
            // lblNota
            // 
            lblNota.AutoSize = true;
            lblNota.Location = new Point(363, 108);
            lblNota.Name = "lblNota";
            lblNota.Size = new Size(42, 20);
            lblNota.TabIndex = 6;
            lblNota.Text = "Nota";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.PaleVioletRed;
            btnEliminar.Location = new Point(250, 186);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(86, 30);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(158, 186);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(86, 30);
            btnModificar.TabIndex = 8;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new Point(59, 110);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new Size(78, 20);
            lblEstudiante.TabIndex = 12;
            lblEstudiante.Text = "Estudiante";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(218, 108);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 13;
            label2.Text = "Materia";
            // 
            // lblCalificaciones
            // 
            lblCalificaciones.AutoSize = true;
            lblCalificaciones.BackColor = Color.Snow;
            lblCalificaciones.Location = new Point(59, 336);
            lblCalificaciones.Name = "lblCalificaciones";
            lblCalificaciones.Size = new Size(100, 20);
            lblCalificaciones.TabIndex = 14;
            lblCalificaciones.Text = "Calificaciones";
            // 
            // btnHabilitar
            // 
            btnHabilitar.Location = new Point(435, 187);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(94, 29);
            btnHabilitar.TabIndex = 15;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.UseVisualStyleBackColor = true;
            btnHabilitar.Click += btnHabilitar_Click;
            // 
            // FrmEntradaCalificacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(785, 734);
            Controls.Add(btnHabilitar);
            Controls.Add(lblCalificaciones);
            Controls.Add(label2);
            Controls.Add(lblEstudiante);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(lblNota);
            Controls.Add(txtNota);
            Controls.Add(btnAgregar);
            Controls.Add(cboEstudiante);
            Controls.Add(cboMateria);
            Controls.Add(btnListar);
            Controls.Add(dgvCalificacion);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmEntradaCalificacion";
            Text = "Entrada de calificaciones";
            Load += FrmCalificacion_Load;
            Controls.SetChildIndex(dgvCalificacion, 0);
            Controls.SetChildIndex(btnListar, 0);
            Controls.SetChildIndex(cboMateria, 0);
            Controls.SetChildIndex(cboEstudiante, 0);
            Controls.SetChildIndex(btnAgregar, 0);
            Controls.SetChildIndex(txtNota, 0);
            Controls.SetChildIndex(lblNota, 0);
            Controls.SetChildIndex(btnEliminar, 0);
            Controls.SetChildIndex(btnModificar, 0);
            Controls.SetChildIndex(lblEstudiante, 0);
            Controls.SetChildIndex(label2, 0);
            Controls.SetChildIndex(lblCalificaciones, 0);
            Controls.SetChildIndex(btnHabilitar, 0);
            ((System.ComponentModel.ISupportInitialize)dgvCalificacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCalificacion;
        private Button btnListar;
        private ComboBox cboMateria;
        private ComboBox cboEstudiante;
        private Button btnAgregar;
        private TextBox txtNota;
        private Label lblNota;
        private Button btnEliminar;
        private Button btnModificar;
        private Label lblEstudiante;
        private Label label2;
        private Label lblCalificaciones;
        private Button btnHabilitar;
    }
}