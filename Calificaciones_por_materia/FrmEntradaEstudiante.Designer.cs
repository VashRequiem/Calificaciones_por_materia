namespace CapaPresentacion
{
    partial class FrmEntradaEstudiante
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
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            txtMatricula = new TextBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            dgvEstudiante = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEstudiante).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 105);
            label1.Name = "label1";
            label1.Size = new Size(186, 23);
            label1.TabIndex = 0;
            label1.Text = "Nombre del estudiante";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(365, 105);
            label2.Name = "label2";
            label2.Size = new Size(81, 23);
            label2.TabIndex = 1;
            label2.Text = "Matricula";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(74, 323);
            label4.Name = "label4";
            label4.Size = new Size(0, 23);
            label4.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(40, 131);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(248, 30);
            txtNombre.TabIndex = 4;
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(382, 131);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(248, 30);
            txtMatricula.TabIndex = 5;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(40, 182);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(186, 37);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(241, 182);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(186, 37);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Crimson;
            btnEliminar.Location = new Point(444, 182);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(186, 37);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // dgvEstudiante
            // 
            dgvEstudiante.AllowUserToAddRows = false;
            dgvEstudiante.AllowUserToDeleteRows = false;
            dgvEstudiante.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEstudiante.BackgroundColor = Color.Linen;
            dgvEstudiante.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstudiante.Location = new Point(40, 251);
            dgvEstudiante.MultiSelect = false;
            dgvEstudiante.Name = "dgvEstudiante";
            dgvEstudiante.ReadOnly = true;
            dgvEstudiante.RowHeadersVisible = false;
            dgvEstudiante.RowHeadersWidth = 51;
            dgvEstudiante.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudiante.Size = new Size(590, 188);
            dgvEstudiante.TabIndex = 9;
            // 
            // FrmEntradaEstudiante
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(660, 473);
            Controls.Add(dgvEstudiante);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnAgregar);
            Controls.Add(txtMatricula);
            Controls.Add(txtNombre);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MaximizeBox = false;
            Name = "FrmEntradaEstudiante";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Entrada de estudiantes";
            Load += FrmEntradaEstudiante_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEstudiante).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label4;
        private TextBox txtNombre;
        private TextBox txtMatricula;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private DataGridView dgvEstudiante;
    }
}