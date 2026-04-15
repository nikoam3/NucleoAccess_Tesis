using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Brushes = System.Drawing.Brushes;
using Color = System.Drawing.Color;
using Pen = System.Drawing.Pen;

namespace NucleoAccess.Forms.Control_de_Acceso
{
    public partial class GestiondeZonas : Form
    {

        private int filaActual = 0; // Variable para controlar la fila actual en la impresión
        public GestiondeZonas()
        {
            InitializeComponent();
            dgvZonas.AutoGenerateColumns = false;
            dgvZonas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ZoneId", HeaderText = "ID" });
            dgvZonas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ZoneName", HeaderText = "Nombre" });
            dgvZonas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Descripción" });
            dgvZonas.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsControlled", HeaderText = "Zona Controlada" });
            CargarZonas();
        }
        private void CargarZonas()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new ZoneService(new ZoneRepository(context));
                    dgvZonas.DataSource = service.GetAllZones();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar zonas: {ex.Message}");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvZonas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una zona para modificar.");
                    return;
                }
                var selectedZone = dgvZonas.SelectedRows[0].Cells[0].Value.ToString();
                var selectedZoneInt = int.Parse(selectedZone);
                ModificarZona modificarZona = new ModificarZona(selectedZoneInt);
                modificarZona.FormClosed += (s, args) => CargarZonas(); // Recargar zonas al cerrar el formulario
                modificarZona.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar zona: {ex.Message}");
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Asignar el PrintDocument al PrintPreviewDialog
                printPreviewDialog1.Document = printDocument1;

                // 2. Mostrar la Vista Previa (Recomendado)
                if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                {
                    // Si el usuario acepta la vista previa, continuar con el PrintDialog
                    printDialog1.Document = printDocument1;

                    // 3. Mostrar el PrintDialog
                    if (printDialog1.ShowDialog() == DialogResult.OK)
                    {
                        // 4. Iniciar la impresión
                        printDocument1.Print();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al imprimir: {ex.Message}");
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new ZoneService(new ZoneRepository(context));

                    var zonas = (List<Zones>)dgvZonas.DataSource ?? service.GetAllZones();

                    Graphics g = e.Graphics;
                    // --- Configuración de Fuentes y Estilos (Igual que en los Charts) ---
                    Font fuenteTitulo = new Font("Arial", 18, FontStyle.Bold);
                    Font fuenteCabeceraTabla = new Font("Arial", 10, FontStyle.Bold);
                    Font fuenteCuerpo = new Font("Arial", 9, FontStyle.Regular);
                    Font fuenteFooter = new Font("Arial", 8, FontStyle.Italic);
                    Pen penLinea = new Pen(Color.Black, 1f);

                    int x = e.MarginBounds.Left;
                    int y = e.MarginBounds.Top;
                    int ancho = e.MarginBounds.Width;
                    int altoMax = e.MarginBounds.Bottom;

                    // 1. --- ENCABEZADO (Mismo diseño que Charts) ---
                    g.DrawString("SISTEMA DE GESTIÓN DE ACCESOS - NUCLEOACCESS", fuenteCabeceraTabla, Brushes.DarkBlue, x, y);
                    g.DrawString("Reporte de Zonas", fuenteCuerpo, Brushes.Black, x, y + 20);
                    g.DrawLine(penLinea, x, y + 40, e.MarginBounds.Right, y + 40);

                    y += 60;
                    g.DrawString("HISTORIAL DETALLADO DE ZONAS", fuenteTitulo, Brushes.Black, x, y);
                    y += 40;

                    // 2. --- ENCABEZADOS DE TABLA ---
                    // Definimos anchos de columna fijos para que todo quede alineado
                    int[] anchos = { 80, 180, 250, 80 };
                    string[] titulos = { "ID", "Nombre", "Descripción", "Zona Controlada" };

                    int tempX = x;
                    for (int i = 0; i < titulos.Length; i++)
                    {
                        g.DrawString(titulos[i], fuenteCabeceraTabla, Brushes.Black, tempX, y);
                        tempX += anchos[i];
                    }

                    y += 20;
                    g.DrawLine(penLinea, x, y, e.MarginBounds.Right, y);
                    y += 10;

                    while (filaActual < zonas.Count)
                    {
                        var zona = zonas[filaActual];
                        tempX = x;

                        // Dibujar cada celda
                        g.DrawString(zona.ZoneId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[0];
                        g.DrawString(zona.ZoneName.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[1];
                        g.DrawString(zona.Description.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[2];
                        e.Graphics.DrawString(zona.IsControlled ? "Sí" : "No", fuenteCuerpo, Brushes.Black, tempX, y);

                        y += 20;
                        filaActual++;

                        // ¿Nos quedamos sin espacio en esta página? (Dejamos margen para el footer)
                        if (y + 50 > altoMax)
                        {
                            e.HasMorePages = true; // Indica que hay otra página
                            DibujarFooter(g, e);   // Dibujamos el footer antes de irnos
                            return;                // Sale del método y vuelve a entrar para la prox. página
                        }
                    }

                    // Si llegamos aquí, terminamos de imprimir todos los datos
                    e.HasMorePages = false;
                    DibujarFooter(g, e);
                    filaActual = 0; // IMPORTANTE: Reiniciar para la próxima vez que el usuario imprima
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en impresión: {ex.Message}");
            }
        }

        // Función auxiliar para el Footer (Para no repetir código)
        private void DibujarFooter(Graphics g, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font fuenteFooter = new Font("Arial", 8, FontStyle.Italic);
            int x = e.MarginBounds.Left;
            int yFooter = e.MarginBounds.Bottom + 10;
            int margenDerecho = e.MarginBounds.Right;

            g.DrawLine(Pens.Black, x, yFooter, margenDerecho, yFooter);

            string infoUsuario = $"Generado por Matrícula: {UserLoginDTO.Matricula}";
            g.DrawString(infoUsuario, fuenteFooter, Brushes.Black, x, yFooter + 5);

            string fecha = $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}";
            float anchoFecha = g.MeasureString(fecha, fuenteFooter).Width;
            g.DrawString(fecha, fuenteFooter, Brushes.Black, margenDerecho - anchoFecha, yFooter + 5);

            string confidencial = "CONFIDENCIAL - USO INTERNO";
            float anchoConf = g.MeasureString(confidencial, fuenteFooter).Width;
            g.DrawString(confidencial, fuenteFooter, Brushes.Gray, (e.PageBounds.Width / 2) - (anchoConf / 2), yFooter + 15);

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvZonas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una zona para eliminar.");
                    return;
                }

                var ZoneId = dgvZonas.SelectedRows[0].Cells[0].Value.ToString();
                var ZoneIdInt = int.Parse(ZoneId);
                if (MessageBox.Show($"¿Está seguro de que desea eliminar la zona {ZoneId}?", "Confirmar eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var context = new NucleoAccessContext())
                    {
                        var service = new ZoneService(new ZoneRepository(context));
                        service.DeleteZone(ZoneIdInt);
                        MessageBox.Show("Zona eliminada correctamente.");
                        CargarZonas(); // Refrescar lista
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar zona: {ex.Message}");
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            using (var context = new NucleoAccessContext())
            {
                var service = new ZoneService(new ZoneRepository(context));

                var zones = service.GetAllZones();

                if (txtNombreZona.TextLength > 0)
                    zones = zones.Where(u => u.ZoneName.ToLower() == txtNombreZona.Text.ToLower()).ToList();
                if (txtDescripcion.TextLength > 0)
                    zones = zones.Where(u => u.Description.ToLower().Contains(txtDescripcion.Text.ToLower())).ToList();
                if (checkBox1.Checked)
                    zones = zones.Where(u => u.IsControlled == checkBox1.Checked).ToList();

                dgvZonas.DataSource = zones;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtDescripcion.Text = "";
            txtNombreZona.Text = "";
            checkBox1.Checked = false;
            CargarZonas();
        }

        private void dgvZonas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
