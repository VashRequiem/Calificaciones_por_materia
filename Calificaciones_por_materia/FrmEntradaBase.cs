namespace CapaPresentacion
{
	// NO es abstract: el diseñador de Visual Studio no abre formularios que heredan de una clase abstract.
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

		// Métodos virtuales que cada formulario hijo sobrescribe con override.
		protected virtual void HabilitarCampos() { }
		protected virtual void DeshabilitarCampos() { }
		protected virtual void LimpiarCampos() { }

		// El botón btnHabilitar de cada formulario hijo llama a CambiarModo(true).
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

		// Se llama a CambiarModo(false) ANTES de base.OnLoad(e) para que el formulario nazca bloqueado.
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