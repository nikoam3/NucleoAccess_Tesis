using NucleoAccess.Data;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Reportes.Zona_Controlada
{
    public partial class TendenciaDiariaXTarea : Form
    {
        public TendenciaDiariaXTarea()
        {
            InitializeComponent();
        }

        private void TendenciaDiariaXTarea_Load(object sender, EventArgs e)
        {
            CargarCombo();
            CargarDatos();
        }

        private void CargarCombo()
        {
            try
            {
                comboBox1.Items.Clear();
                comboBox1.Items.AddRange(new[] { "10", "50", "100", "Todos" });
                comboBox1.SelectedIndex = 3;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el ComboBox: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            try
            {
                using (var ctx = new NucleoAccessContext())
                {
                    var desde = dateTimePicker1.Value;
                    var hasta = dateTimePicker2.Value;
                    var cantDatos = comboBox1.SelectedItem.ToString();

                    var tendenciaCarga = ctx.TasksLogs
                        .Where(tl => tl.StartTime >= desde && tl.Status == "Cerrada" && (tl.StartTime >= desde && tl.EndTime <= hasta))
                        .GroupBy(tl => System.Data.Entity.DbFunctions.TruncateTime(tl.EndTime))
                        .Select(g => new
                        {
                            Fecha = g.Key, // Esto será el día sin la hora
                            Cantidad = g.Count()
                        })
                        .OrderBy(x => x.Fecha)
                        .ToList()
                        .AsQueryable();

                    if (cantDatos != "Todos")
                    {
                        tendenciaCarga = tendenciaCarga.Take(int.Parse(cantDatos));
                    }

                    chart1.Series.Clear();
                    chart1.Titles.Clear();
                    chart1.Titles.Add($"Tendencia de Tareas Finalizadas por Días \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}");

                    // 1. Crear la Serie de tipo Área (se ve más "lleno" que la línea sola)
                    var serieTrend = new System.Windows.Forms.DataVisualization.Charting.Series("Tareas");
                    serieTrend.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Area;

                    // Configuración estética
                    serieTrend.Color = Color.FromArgb(120, Color.RoyalBlue); // Azul con transparencia
                    serieTrend.BorderColor = Color.RoyalBlue;
                    serieTrend.BorderWidth = 3;

                    // Añadimos marcadores en cada punto para que se vea el valor exacto
                    serieTrend.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
                    serieTrend.MarkerSize = 8;
                    serieTrend.MarkerColor = Color.White;
                    serieTrend.MarkerBorderColor = Color.RoyalBlue;

                    // 2. Cargar los datos
                    foreach (var item in tendenciaCarga)
                    {
                        // Usamos .Value porque TruncateTime devuelve un DateTime? (nullable)
                        DateTime fechaLabel = item.Fecha ?? DateTime.Now;
                        serieTrend.Points.AddXY(fechaLabel.ToShortDateString(), item.Cantidad);
                    }

                    chart1.Series.Add(serieTrend);

                    // 3. Ajustes de los Ejes
                    chart1.ChartAreas[0].AxisX.Title = "Día del Mes";
                    chart1.ChartAreas[0].AxisX.Interval = 1; // Mostrar todos los días
                    chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45; // Rotar fechas para que no se pisen

                    chart1.ChartAreas[0].AxisY.Title = "Cantidad de Tareas";
                    chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

                    serieTrend.ToolTip = "Fecha: #VALX\nTotal: #VALY";
                    chart1.ChartAreas[0].RecalculateAxesScale();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnImprimir_Click(object sender, EventArgs e)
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
                MessageBox.Show("Error al preparar la impresión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;

                // 1. Configuración de Fuentes y Pinceles
                Font fuenteSubtitulo = new Font("Arial", 12, FontStyle.Bold);
                Font fuenteNormal = new Font("Arial", 10, FontStyle.Regular);
                Font fuenteFooter = new Font("Arial", 8, FontStyle.Italic);
                Pen penLinea = new Pen(Color.Black, 1.5f);

                // Definir márgenes y áreas
                int margenIzquierdo = e.MarginBounds.Left;
                int margenDerecho = e.MarginBounds.Right;
                int margenSuperior = e.MarginBounds.Top;
                int margenInferior = e.MarginBounds.Bottom;
                int anchoPagina = e.MarginBounds.Width;

                // --- ENCABEZADO ---
                // Nombre de la Organización / Sistema
                g.DrawString("SISTEMA DE GESTIÓN DE ACCESOS - NUCLEOACCESS", fuenteSubtitulo, Brushes.DarkBlue, margenIzquierdo, margenSuperior);
                g.DrawString($"Reporte de Tendencia de Tareas Finalizadas por Días \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}\nCantidad: {comboBox1.SelectedItem}", fuenteNormal, Brushes.Black, margenIzquierdo, margenSuperior + 20);

                // Línea divisoria superior
                g.DrawLine(penLinea, margenIzquierdo, margenSuperior + 70, margenDerecho, margenSuperior + 70);

                // --- CUERPO (EL GRÁFICO) ---
                // Dibujamos el gráfico en el centro de la hoja
                // Ajustamos el tamaño para que quepa bien (ej: 700x400)
                Rectangle rectGrafico = new Rectangle(margenIzquierdo, margenSuperior + 120, anchoPagina, 400);
                chart1.Printing.PrintPaint(g, rectGrafico);

                // --- PIE DE PÁGINA (FOOTER) ---
                int yFooter = margenInferior - 30; // Posición vertical del pie de página

                // Línea divisoria inferior
                g.DrawLine(penLinea, margenIzquierdo, yFooter - 5, margenDerecho, yFooter - 5);

                // Información del Usuario (Izquierda)
                string infoUsuario = $"Generado por Matrícula: {UserLoginDTO.Matricula}";
                g.DrawString(infoUsuario, fuenteFooter, Brushes.Black, margenIzquierdo, yFooter);

                // Fecha y Hora (Derecha)
                string fechaTexto = $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                // Calculamos el ancho del texto para alinearlo a la derecha
                float anchoFecha = g.MeasureString(fechaTexto, fuenteFooter).Width;
                g.DrawString(fechaTexto, fuenteFooter, Brushes.Black, margenDerecho - anchoFecha, yFooter);

                // Indicador de confidencialidad (Centro)
                string confidencial = "CONFIDENCIAL - USO INTERNO";
                float anchoConf = g.MeasureString(confidencial, fuenteFooter).Width;
                g.DrawString(confidencial, fuenteFooter, Brushes.Gray, (e.PageBounds.Width / 2) - (anchoConf / 2), yFooter + 15);

                // Indicamos que no hay más páginas
                e.HasMorePages = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error durante la impresión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
