using Calificaciones_por_materia;
using CapaNegocio;

namespace CapaPresentacion
{
	public partial class FrmPrincipal : Form
	{
		public FrmPrincipal()
		{
			InitializeComponent();
			BackColor = Tema.Fondo;
			picLogo.Image = Properties.Resources.Logo;
			lblLogo.Visible = false;
		}

		private void FrmPrincipal_Shown(object sender, EventArgs e)
		{
			using (var login = new FrmLogin())
			{
				if (login.ShowDialog(this) != DialogResult.OK)
				{
					Close();
					return;
				}
			}

			lblUsuario.Text = "Usuario: " + Sesion.NombreUsuario;
			ActualizarEstado();
		}

		private void ActualizarEstado()
		{
			lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

			if (Sesion.ConexionActiva())
			{
				lblConexion.Text = "Conexion: activa";
				lblConexion.BackColor = Tema.Aprobado;
			}
			else
			{
				lblConexion.Text = "Conexion: sin respuesta";
				lblConexion.BackColor = Tema.Reprobado;
			}
		}

		private void tmrEstado_Tick(object sender, EventArgs e)
		{
			ActualizarEstado();
		}

		private void AbrirDialogo(Form formulario)
		{
			try
			{
				using (formulario)
				{
					formulario.ShowDialog(this);
				
			}
			}
			catch (Exception ex)
			{
				MessageBox.Show("No se pudo abrir el formulario: " + ex.Message);
			}
		}

		private void mnuEntradaEstudiantes_Click(object sender, EventArgs e)
		{
			AbrirDialogo(new FrmEntradaEstudiante());
		}

		private void mnuEntradaMaterias_Click(object sender, EventArgs e)
		{
			AbrirDialogo(new FrmEntradaMateria());
		}

		private void mnuEntradaCalificaciones_Click(object sender, EventArgs e)
		{
			AbrirDialogo(new FrmEntradaCalificacion());
		}

		private void mnuConsultaEstudiantes_Click(object sender, EventArgs e)
		{
			// TODO: abrir FrmConsultaEstudiante cuando exista
			MessageBox.Show("Esta consulta aún no está disponible.", "Información");
		}

		private void mnuConsultaMaterias_Click(object sender, EventArgs e)
		{    
		// TODO: abrir FrmConsultaMateria cuando exista
			MessageBox.Show("Esta consulta aún no está disponible.", "Información");
		}

		private void mnuConsultaCalificaciones_Click(object sender, EventArgs e)
		{
			AbrirDialogo(new FrmConsultaCalificacion());
		}

		private void mnuSistemaAcercaDe_Click(object sender, EventArgs e)
		{
			AbrirDialogo(new FrmAcercaDe());
		}
	}
}