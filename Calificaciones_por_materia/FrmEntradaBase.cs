namespace CapaPresentacion
{
	public class FrmEntradaBase : Form
	{
		private readonly Label lblModo = new Label();

		public FrmEntradaBase()
		{
			lblModo.AutoSize = false;
			lblModo.Size = new Size(190, 26);
			lblModo.TextAlign = ContentAlignment.MiddleCenter;
			lblModo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			Controls.Add(lblModo);
			lblModo.BringToFront();
			MostrarModo(false);
		}

		protected virtual void HabilitarCampos() { }
		protected virtual void DeshabilitarCampos() { }
		protected virtual void LimpiarCampos() { }

		protected void CambiarModo(bool captura)
		{
			if (captura)
			{
				HabilitarCampos();
			}
			else
			{
				DeshabilitarCampos();
			}
			MostrarModo(captura);
		}

		private void MostrarModo(bool captura)
		{
			if (captura)
			{
				lblModo.Text = "Modo: Captura activa";
				lblModo.BackColor = Tema.Captura;
			}
			else
			{
				lblModo.Text = "Modo: Solo lectura";
				lblModo.BackColor = Tema.SoloLectura;
			}
			lblModo.ForeColor = Tema.Texto;
		}

		protected override void OnLoad(EventArgs e)
		{
			lblModo.Location = new Point(ClientSize.Width - lblModo.Width - 12, 8);
			if (!DesignMode)
			{
				CambiarModo(false);
			}
			base.OnLoad(e);
		}
	}
}
