namespace CapaPresentacion
{
	partial class FrmLogin
	{
		private System.ComponentModel.IContainer components = null;
		private Label lblUsuario;
		private TextBox txtUsuario;
		private Label lblClave;
		private TextBox txtClave;
		private Button btnIngresar;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			lblUsuario = new Label();
			txtUsuario = new TextBox();
			lblClave = new Label();
			txtClave = new TextBox();
			btnIngresar = new Button();
			SuspendLayout();
			// 
			// lblUsuario
			// 
			lblUsuario.AutoSize = true;
			lblUsuario.Location = new Point(40, 35);
			lblUsuario.Name = "lblUsuario";
			lblUsuario.Size = new Size(50, 15);
			lblUsuario.TabIndex = 4;
			lblUsuario.Text = "Usuario:";
			// 
			// txtUsuario
			// 
			txtUsuario.Location = new Point(40, 55);
			txtUsuario.Name = "txtUsuario";
			txtUsuario.Size = new Size(280, 23);
			txtUsuario.TabIndex = 3;
			txtUsuario.TextChanged += txtUsuario_TextChanged;
			// 
			// lblClave
			// 
			lblClave.AutoSize = true;
			lblClave.Location = new Point(40, 95);
			lblClave.Name = "lblClave";
			lblClave.Size = new Size(70, 15);
			lblClave.TabIndex = 2;
			lblClave.Text = "Contraseña:";
			// 
			// txtClave
			// 
			txtClave.Location = new Point(40, 115);
			txtClave.Name = "txtClave";
			txtClave.Size = new Size(280, 23);
			txtClave.TabIndex = 1;
			txtClave.UseSystemPasswordChar = true;
			// 
			// btnIngresar
			// 
			btnIngresar.Location = new Point(40, 160);
			btnIngresar.Name = "btnIngresar";
			btnIngresar.Size = new Size(280, 36);
			btnIngresar.TabIndex = 0;
			btnIngresar.Text = "Ingresar";
			btnIngresar.UseVisualStyleBackColor = true;
			btnIngresar.Click += btnIngresar_Click;
			// 
			// FrmLogin
			// 
			AcceptButton = btnIngresar;
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(364, 221);
			Controls.Add(btnIngresar);
			Controls.Add(txtClave);
			Controls.Add(lblClave);
			Controls.Add(txtUsuario);
			Controls.Add(lblUsuario);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			Name = "FrmLogin";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Inicio de sesión";
			ResumeLayout(false);
			PerformLayout();
		}
	}
}