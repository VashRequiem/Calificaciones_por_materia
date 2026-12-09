namespace CapaPresentacion
{
	public class FrmAcercaDe : Form
	{
		public FrmAcercaDe()
		{
			Text = "Acerca de";
			StartPosition = FormStartPosition.CenterParent;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			ClientSize = new Size(420, 280);
			BackColor = Tema.Fondo;

			var lblDetalle = new Label
			{
				Text = "Proyecto final de Programación\nVersión 1.0\n\nIntegrantes:\nGardenia\nJosé Carlos\nMichelle",
				Font = new Font("Segoe UI", 11F),
				ForeColor = Tema.Texto,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleCenter
			};

			var btnCerrar = new Button
			{
				Text = "Cerrar",
				DialogResult = DialogResult.OK,
				Dock = DockStyle.Bottom,
				Height = 40,
				BackColor = Tema.Encabezado,
				ForeColor = Tema.Texto,
				FlatStyle = FlatStyle.Flat
			};

			var lblTitulo = new Label
			{
				Text = "Calificaciones por materia",
				Font = new Font("Segoe UI", 16F, FontStyle.Bold),
				ForeColor = Tema.Texto,
				Dock = DockStyle.Top,
				Height = 60,
				TextAlign = ContentAlignment.MiddleCenter
			};

			Controls.Add(lblDetalle);
			Controls.Add(btnCerrar);
			Controls.Add(lblTitulo);
			AcceptButton = btnCerrar;
		}
	}
}