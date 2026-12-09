namespace CapaPresentacion
{
	partial class FrmPrincipal
	{
		private System.ComponentModel.IContainer components = null;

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
			components = new System.ComponentModel.Container();
			mnuPrincipal = new MenuStrip();
			mnuEntrada = new ToolStripMenuItem();
			mnuEntradaEstudiantes = new ToolStripMenuItem();
			mnuEntradaMaterias = new ToolStripMenuItem();
			mnuEntradaCalificaciones = new ToolStripMenuItem();
			mnuConsulta = new ToolStripMenuItem();
			mnuConsultaEstudiantes = new ToolStripMenuItem();
			mnuConsultaMaterias = new ToolStripMenuItem();
			mnuConsultaCalificaciones = new ToolStripMenuItem();
			mnuSistema = new ToolStripMenuItem();
			mnuSistemaAcercaDe = new ToolStripMenuItem();
			stbEstado = new StatusStrip();
			lblUsuario = new ToolStripStatusLabel();
			lblConexion = new ToolStripStatusLabel();
			lblFecha = new ToolStripStatusLabel();
			picLogo = new PictureBox();
			lblLogo = new Label();
			tmrEstado = new System.Windows.Forms.Timer(components);
			mnuPrincipal.SuspendLayout();
			stbEstado.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
			picLogo.SuspendLayout();
			SuspendLayout();
			//
			// mnuPrincipal
			//
			mnuPrincipal.Items.AddRange(new ToolStripItem[] { mnuEntrada, mnuConsulta, mnuSistema });
			mnuPrincipal.Location = new Point(0, 0);
			mnuPrincipal.Name = "mnuPrincipal";
			mnuPrincipal.Size = new Size(1000, 24);
			mnuPrincipal.TabIndex = 0;
			//
			// mnuEntrada
			//
			mnuEntrada.DropDownItems.AddRange(new ToolStripItem[] { mnuEntradaEstudiantes, mnuEntradaMaterias, mnuEntradaCalificaciones });
			mnuEntrada.Name = "mnuEntrada";
			mnuEntrada.Text = "Entrada";
			//
			// mnuEntradaEstudiantes
			//
			mnuEntradaEstudiantes.Name = "mnuEntradaEstudiantes";
			mnuEntradaEstudiantes.Text = "Estudiantes";
			mnuEntradaEstudiantes.Click += mnuEntradaEstudiantes_Click;
			//
			// mnuEntradaMaterias
			//
			mnuEntradaMaterias.Name = "mnuEntradaMaterias";
			mnuEntradaMaterias.Text = "Materias";
			mnuEntradaMaterias.Click += mnuEntradaMaterias_Click;
			//
			// mnuEntradaCalificaciones
			//
			mnuEntradaCalificaciones.Name = "mnuEntradaCalificaciones";
			mnuEntradaCalificaciones.Text = "Calificaciones";
			mnuEntradaCalificaciones.Click += mnuEntradaCalificaciones_Click;
			//
			// mnuConsulta
			//
			mnuConsulta.DropDownItems.AddRange(new ToolStripItem[] { mnuConsultaEstudiantes, mnuConsultaMaterias, mnuConsultaCalificaciones });
			mnuConsulta.Name = "mnuConsulta";
			mnuConsulta.Text = "Consulta";
			//
			// mnuConsultaEstudiantes
			//
			mnuConsultaEstudiantes.Name = "mnuConsultaEstudiantes";
			mnuConsultaEstudiantes.Text = "Estudiantes";
			mnuConsultaEstudiantes.Click += mnuConsultaEstudiantes_Click;
			//
			// mnuConsultaMaterias
			//
			mnuConsultaMaterias.Name = "mnuConsultaMaterias";
			mnuConsultaMaterias.Text = "Materias";
			mnuConsultaMaterias.Click += mnuConsultaMaterias_Click;
			//
			// mnuConsultaCalificaciones
			//
			mnuConsultaCalificaciones.Name = "mnuConsultaCalificaciones";
			mnuConsultaCalificaciones.Text = "Calificaciones";
			mnuConsultaCalificaciones.Click += mnuConsultaCalificaciones_Click;
			//
			// mnuSistema
			//
			mnuSistema.DropDownItems.AddRange(new ToolStripItem[] { mnuSistemaAcercaDe });
			mnuSistema.Name = "mnuSistema";
			mnuSistema.Text = "Sistema";
			//
			// mnuSistemaAcercaDe
			//
			mnuSistemaAcercaDe.Name = "mnuSistemaAcercaDe";
			mnuSistemaAcercaDe.Text = "Acerca de";
			mnuSistemaAcercaDe.Click += mnuSistemaAcercaDe_Click;
			//
			// stbEstado
			//
			stbEstado.Items.AddRange(new ToolStripItem[] { lblUsuario, lblConexion, lblFecha });
			stbEstado.Location = new Point(0, 578);
			stbEstado.Name = "stbEstado";
			stbEstado.Size = new Size(1000, 22);
			stbEstado.TabIndex = 1;
			//
			// lblUsuario
			//
			lblUsuario.Name = "lblUsuario";
			lblUsuario.Text = "Usuario: ";
			//
			// lblConexion
			//
			lblConexion.Name = "lblConexion";
			lblConexion.Text = "Conexion: ";
			//
			// lblFecha
			//
			lblFecha.Name = "lblFecha";
			lblFecha.Text = "Fecha: ";
			//
			// picLogo
			//
			picLogo.Controls.Add(lblLogo);
			picLogo.Dock = DockStyle.Fill;
			picLogo.Name = "picLogo";
			picLogo.SizeMode = PictureBoxSizeMode.Zoom;
			picLogo.TabStop = false;
			//
			// lblLogo
			//
			lblLogo.BackColor = Color.Transparent;
			lblLogo.Dock = DockStyle.Fill;
			lblLogo.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
			lblLogo.Name = "lblLogo";
			lblLogo.Text = "LOGO";
			lblLogo.TextAlign = ContentAlignment.MiddleCenter;
			//
			// tmrEstado
			//
			tmrEstado.Enabled = true;
			tmrEstado.Interval = 30000;
			tmrEstado.Tick += tmrEstado_Tick;
			//
			// FrmPrincipal
			//
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1000, 600);
			Controls.Add(picLogo);
			Controls.Add(stbEstado);
			Controls.Add(mnuPrincipal);
			MainMenuStrip = mnuPrincipal;
			Name = "FrmPrincipal";
			Text = "Calificaciones por materia";
			WindowState = FormWindowState.Maximized;
			Shown += FrmPrincipal_Shown;
			mnuPrincipal.ResumeLayout(false);
			mnuPrincipal.PerformLayout();
			stbEstado.ResumeLayout(false);
			stbEstado.PerformLayout();
			((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
			picLogo.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private MenuStrip mnuPrincipal;
		private ToolStripMenuItem mnuEntrada;
		private ToolStripMenuItem mnuEntradaEstudiantes;
		private ToolStripMenuItem mnuEntradaMaterias;
		private ToolStripMenuItem mnuEntradaCalificaciones;
		private ToolStripMenuItem mnuConsulta;
		private ToolStripMenuItem mnuConsultaEstudiantes;
		private ToolStripMenuItem mnuConsultaMaterias;
		private ToolStripMenuItem mnuConsultaCalificaciones;
		private ToolStripMenuItem mnuSistema;
		private ToolStripMenuItem mnuSistemaAcercaDe;
		private StatusStrip stbEstado;
		private ToolStripStatusLabel lblUsuario;
		private ToolStripStatusLabel lblConexion;
		private ToolStripStatusLabel lblFecha;
		private PictureBox picLogo;
		private Label lblLogo;
		private System.Windows.Forms.Timer tmrEstado;
	}
}