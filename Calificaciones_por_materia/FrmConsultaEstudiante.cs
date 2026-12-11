using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaEstudiante : Form
    {
        private readonly EstudianteNegocio negocio = new EstudianteNegocio();

        // Se conserva la tabla para filtrar en memoria al escribir.
        private DataTable? tabla;

        public FrmConsultaEstudiante()
        {
            InitializeComponent();
            BackColor = Tema.Fondo;
            ForeColor = Tema.Texto;
            dgvEstudiante.ColumnHeadersDefaultCellStyle.BackColor = Tema.Encabezado;
            dgvEstudiante.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Texto;
            dgvEstudiante.EnableHeadersVisualStyles = false;
        }

        // READ: solo se consulta la base de datos al abrir el formulario.
        private void FrmConsultaEstudiante_Load(object? sender, EventArgs e)
        {
            try
            {
                tabla = negocio.Listar();
                tabla.CaseSensitive = false;
                dgvEstudiante.DataSource = tabla.DefaultView;

                // El ID sigue disponible, pero no hace falta mostrarlo al usuario.
                if (dgvEstudiante.Columns["idEstudiante"] is DataGridViewColumn columnaId)
                    columnaId.Visible = false;

                if (dgvEstudiante.Columns["nombreEstudiante"] is DataGridViewColumn columnaNombre)
                    columnaNombre.HeaderText = "Estudiante";

                if (dgvEstudiante.Columns["matricula"] is DataGridViewColumn columnaDetalle)
                    columnaDetalle.HeaderText = "Matrícula";

                AplicarFiltro();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la lista de estudiantes: " + ex.Message);
            }
        }

        // TextChanged se ejecuta con cada letra sin hacer nuevas consultas SQL.
        private void txtBuscar_TextChanged(object? sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (tabla == null)
                return;

            string texto = EscaparFiltro(txtBuscar.Text.Trim());

            // Si la búsqueda está vacía, mostramos todos los estudiantes.
            if (texto.Length == 0)
            {
                tabla.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                // Busca coincidencias por nombre o matrícula.
                tabla.DefaultView.RowFilter =
                    $"nombreEstudiante LIKE '%{texto}%' OR matricula LIKE '%{texto}%'";
            }
        }

        // RowFilter usa una expresión propia de DataTable, no una consulta SQL.
        // Escapamos apóstrofes y comodines para buscar texto literal.
        // TODO: Unificar EscaparFiltro en una clase auxiliar
        // para reutilizarlo en los formularios de consulta.
        private static string EscaparFiltro(string texto)
        {
            var resultado = new StringBuilder();
            foreach (char letra in texto)
            {
                switch (letra)
                {
                    case '\'': resultado.Append("''"); break;
                    case '%': resultado.Append("[%]"); break;
                    case '*': resultado.Append("[*]"); break;
                    case '[': resultado.Append("[[]"); break;
                    case ']': resultado.Append("[]]"); break;
                    default: resultado.Append(letra); break;
                }
            }
            return resultado.ToString();
        }
    }
}
