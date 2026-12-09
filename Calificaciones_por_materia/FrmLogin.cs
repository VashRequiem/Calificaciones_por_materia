using CapaNegocio;

namespace CapaPresentacion
{
	public partial class FrmLogin : Form
	{
		private readonly UsuarioNegocio _usuarioNegocio = new UsuarioNegocio();

		public FrmLogin()
		{
			InitializeComponent();
			AplicarTema();
		}

		private void AplicarTema()
		{
			this.BackColor = Tema.Fondo;
			btnIngresar.BackColor = Tema.Encabezado;
			btnIngresar.ForeColor = Color.White;
			btnIngresar.FlatStyle = FlatStyle.Flat;
			btnIngresar.FlatAppearance.BorderSize = 0;
		}

		private void btnIngresar_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Sesion.ConexionActiva())
				{
					MessageBox.Show("No hay conexión con SQL Server. Verifique que el servicio esté activo.",
						"Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				bool acceso = _usuarioNegocio.IniciarSesion(txtUsuario.Text, txtClave.Text);

				if (acceso)
				{
					this.DialogResult = DialogResult.OK;
					this.Close();
				}
				else
				{
					MessageBox.Show("Usuario o contraseña incorrectos.",
						"Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					txtClave.Clear();
					txtClave.Focus();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void txtUsuario_TextChanged(object sender, EventArgs e)
		{

		}
	}
}