using Calificaciones_por_materia;

namespace CapaPresentacion
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();

			using (var login = new FrmLogin())
			{
				if (login.ShowDialog() == DialogResult.OK)
				{
					Application.Run(new FrmCalificacion());
				}
			}
		}
	}
}