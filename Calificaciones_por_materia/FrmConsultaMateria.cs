using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaMateria : Form
    {
        private readonly MateriaNegocio negocio = new MateriaNegocio();

        // Se conserva la tabla para filtrar en memoria al escribir.
        private DataTable? tabla;

        public FrmConsultaMateria()
        {
            InitializeComponent();
            BackColor = Tema.Fondo;
            ForeColor = Tema.Texto;
            dgvMateria.ColumnHeadersDefaultCellStyle.BackColor = Tema.Encabezado;
            dgvMateria.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Texto;
            dgvMateria.EnableHeadersVisualStyles = false;
        }

        // READ: solo se consulta la base de datos al abrir el formulario.
        private void FrmConsultaMateria_Load(object? sender, EventArgs e)
        {
            try
            {
                tabla = negocio.Listar();
                tabla.CaseSensitive = false;
                dgvMateria.DataSource = tabla.DefaultView;

                // El ID sigue disponible, pero no hace falta mostrarlo al usuario.
                if (dgvMateria.Columns["idMateria"] is DataGridViewColumn columnaId)
                    columnaId.Visible = false;

                if (dgvMateria.Columns["nombreMateria"] is DataGridViewColumn columnaNombre)
                    columnaNombre.HeaderText = "Materia";

                if (dgvMateria.Columns["creditos"] is DataGridViewColumn columnaDetalle)
                    columnaDetalle.HeaderText = "Créditos";

                AplicarFiltro();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la lista de materias: " + ex.Message);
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

            // Si no hay texto, mostramos todas las materias.
            if (texto.Length == 0)
            {
                tabla.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                tabla.DefaultView.RowFilter =
                    $"nombreMateria LIKE '%{texto}%'";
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
