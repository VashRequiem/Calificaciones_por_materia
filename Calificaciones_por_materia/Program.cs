using Calificaciones_por_materia;

namespace CapaPresentacion
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();

			Application.Run(new FrmPrincipal());
		}
	}
}