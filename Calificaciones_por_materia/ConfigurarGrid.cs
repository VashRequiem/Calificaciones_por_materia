using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace CapaPresentacion
{
    // TODO: Configuracion del grid de calificaciones compartida por FrmEntradaCalificacion
    // y FrmConsultaCalificacion. Asi la presentacion del grid se cambia en un solo lugar
    internal static class ConfigurarGrid
    {
        // TODO: Recibe el grid como parametro (y ya no usa dgvCalificacion directo) porque cada
        // formulario tiene su propio grid; asi el mismo metodo sirve para los dos.
        public static void MostrarCalificaciones(DataGridView grid, DataTable tabla) 
        {
            grid.DataSource = tabla;
            //reparte el ancho del grid entre las columnas visibles, para
            //que el nombre no se corte
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //evita que la fila vacía de “nueva fila” se pinte de rosa en el semáforo.
            grid.AllowUserToAddRows = false;
            // TODO: Los ids se necesitan para modificar y eliminar pero no se muestran al usuario.
            // Los nombres de columna deben coincidir con los alias del SELECT en CalificacionDatos.
            grid.Columns["idCalificaciones"].Visible = false;
            grid.Columns["idEstudiante"].Visible = false;
            // TODO: El nombre del estudiante va de primero porque es lo que identifica la fila.
            grid.Columns["nombreEstudiante"].DisplayIndex = 0;
        }
    }
}
