using System;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
	public partial class FrmPrincipal : Form
	{
		private Panel panelMenu;
		private Panel panelContenedor;
		private Label lblUsuario;
		private Button btnCalificaciones;
		private Button btnCerrarSesion;

		public FrmPrincipal()
		{
			InitializeComponent();
			ConfigurarInterfaz();
			AplicarTema();
		}

		private void ConfigurarInterfaz()
		{
			Text = "Calificaciones por materia - Panel Principal";
			Size = new Size(1050, 650);
			StartPosition = FormStartPosition.CenterScreen;
			MinimumSize = new Size(850, 520);

			panelMenu = new Panel
			{
				Dock = DockStyle.Left,
				Width = 230
			};

			panelContenedor = new Panel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(20)
			};

			lblUsuario = new Label
			{
				Text = $"Usuario: {Sesion.NombreUsuario}",
				Dock = DockStyle.Top,
				Height = 60,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(15, 0, 10, 0),
				Font = new Font("Segoe UI", 10F, FontStyle.Bold)
			};

			btnCalificaciones = new Button
			{
				Text = "Calificaciones",
				Dock = DockStyle.Top,
				Height = 46,
				FlatStyle = FlatStyle.Flat,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(18, 0, 0, 0),
				Cursor = Cursors.Hand
			};
			btnCalificaciones.FlatAppearance.BorderSize = 0;
			btnCalificaciones.Click += BtnCalificaciones_Click;

			btnCerrarSesion = new Button
			{
				Text = "Cerrar sesión",
				Dock = DockStyle.Bottom,
				Height = 46,
				FlatStyle = FlatStyle.Flat,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(18, 0, 0, 0),
				Cursor = Cursors.Hand
			};
			btnCerrarSesion.FlatAppearance.BorderSize = 0;
			btnCerrarSesion.Click += BtnCerrarSesion_Click;

			// El orden en Controls con DockStyle.Top importa: se apilan de arriba hacia abajo
			panelMenu.Controls.Add(btnCalificaciones);
			panelMenu.Controls.Add(lblUsuario);
			panelMenu.Controls.Add(btnCerrarSesion);

			var lblBienvenida = new Label
			{
				Text = "Bienvenido al sistema de Calificaciones por materia.\nSelecciona una opción del menú para comenzar.",
				Dock = DockStyle.Top,
				Height = 70,
				Font = new Font("Segoe UI", 12F, FontStyle.Regular)
			};
			panelContenedor.Controls.Add(lblBienvenida);

			Controls.Add(panelContenedor);
			Controls.Add(panelMenu);
		}

		private void AplicarTema()
		{
			BackColor = Tema.Fondo;
			panelContenedor.BackColor = Tema.Fondo;
			panelMenu.BackColor = Tema.Primario;

			lblUsuario.ForeColor = Color.White;
			btnCalificaciones.BackColor = Tema.Primario;
			btnCalificaciones.ForeColor = Color.White;

			btnCerrarSesion.BackColor = Tema.Secundario;
			btnCerrarSesion.ForeColor = Color.White;

			foreach (Control ctrl in panelContenedor.Controls)
			{
				if (ctrl is Label lbl)
					lbl.ForeColor = Tema.Texto;
			}
		}

		private void BtnCalificaciones_Click(object sender, EventArgs e)
		{
			var frm = new FrmCalificacion
			{
				TopLevel = false,
				FormBorderStyle = FormBorderStyle.None,
				Dock = DockStyle.Fill
			};

			panelContenedor.Controls.Clear();
			panelContenedor.Controls.Add(frm);
			frm.Show();
		}

		private void BtnCerrarSesion_Click(object sender, EventArgs e)
		{
			Application.Restart();
		}
	}
}