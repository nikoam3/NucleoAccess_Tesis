using NucleoAccess.Data;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Reportes.Zona_Controlada
{
    public partial class DuracionXTarea : Form
    {
        public DuracionXTarea()
        {
            InitializeComponent();
        }

        private void DuracionXTarea_Load(object sender, EventArgs e)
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
                    var datosDuracion = ctx.Tasks
                        .Select(t => new
                        {
                            NombreTarea = t.Name,
                            // Calculamos el promedio de la diferencia en minutos
                            PromedioMinutos = ctx.TasksLogs
                                .Where(tl => tl.TaskId == t.TaskId && tl.Status == "Cerrada")
                                .Average(tl => (double?)System.Data.Entity.DbFunctions.DiffMinutes(tl.StartTime, tl.EndTime)) ?? 0
                        })
                        .OrderByDescending(x => x.PromedioMinutos)
                        .ToList();
                    
                    chart1.Series.Clear();
                    chart1.Titles.Clear();
                    chart1.Titles.Add($"Duración Promedio por Tarea \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}");

                    var serieDuracion = new System.Windows.Forms.DataVisualization.Charting.Series("Minutos Promedio");
                    serieDuracion.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                    serieDuracion.Color = Color.MediumSeaGreen; // Color que evoca eficiencia

                    // Configurar etiquetas sobre las barras
                    serieDuracion.IsValueShownAsLabel = true;
                    serieDuracion.LabelFormat = "N0"; // Sin decimales para los minutos

                    foreach (var item in datosDuracion)
                    {
                        serieDuracion.Points.AddXY(item.NombreTarea, item.PromedioMinutos);
                    }

                    chart1.Series.Add(serieDuracion);

                    // Ajustes de los Ejes
                    chart1.ChartAreas[0].AxisX.Title = "Tareas";
                    chart1.ChartAreas[0].AxisX.Interval = 1;
                    chart1.ChartAreas[0].AxisY.Title = "Minutos";

                    // Mejorar el aspecto visual (bordes redondeados en las barras)
                    serieDuracion["DrawingStyle"] = "Cylinder";
                    serieDuracion.ToolTip = "Tarea: #VALX\nPromedio: #VALY";
                    chart1.ChartAreas[0].RecalculateAxesScale();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarDatosFechas()
        {
            try
            {
                using (var ctx = new NucleoAccessContext())
                {
                    // Forzamos que 'desde' sea el primer segundo del día (00:00:00)
                    var desde = dateTimePicker1.Value.Date;

                    // Forzamos que 'hasta' sea el último segundo del día (23:59:59)
                    var hasta = dateTimePicker2.Value.Date.AddDays(1).AddSeconds(-1);
                    var cantDatos = comboBox1.SelectedItem.ToString();

                    var datosDuracion = ctx.Tasks
                        .Select(t => new
                        {
                            NombreTarea = t.Name,
                            // Calculamos el promedio de la diferencia en minutos
                            PromedioMinutos = ctx.TasksLogs
                                .Where(tl => tl.TaskId == t.TaskId && tl.Status == "Cerrada" && (tl.StartTime >= desde && tl.EndTime <= hasta))
                                .Average(tl => (double?)System.Data.Entity.DbFunctions.DiffMinutes(tl.StartTime, tl.EndTime)) ?? 0
                        })
                        .OrderByDescending(x => x.PromedioMinutos)
                        .ToList()
                        .AsQueryable();

                    if (cantDatos != "Todos")
                    {
                        datosDuracion = datosDuracion.Take(int.Parse(cantDatos));
                    }

                    chart1.Series.Clear();
                    chart1.Titles.Clear();
                    chart1.Titles.Add($"Duración Promedio por Tarea \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}");

                    var serieDuracion = new System.Windows.Forms.DataVisualization.Charting.Series("Minutos Promedio");
                    serieDuracion.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                    serieDuracion.Color = Color.MediumSeaGreen; // Color que evoca eficiencia

                    // Configurar etiquetas sobre las barras
                    serieDuracion.IsValueShownAsLabel = true;
                    serieDuracion.LabelFormat = "N0"; // Sin decimales para los minutos

                    foreach (var item in datosDuracion)
                    {
                        serieDuracion.Points.AddXY(item.NombreTarea, item.PromedioMinutos);
                    }

                    chart1.Series.Add(serieDuracion);

                    // Ajustes de los Ejes
                    chart1.ChartAreas[0].AxisX.Title = "Tareas";
                    chart1.ChartAreas[0].AxisX.Interval = 1;
                    chart1.ChartAreas[0].AxisY.Title = "Minutos";

                    // Mejorar el aspecto visual (bordes redondeados en las barras)
                    serieDuracion["DrawingStyle"] = "Cylinder";
                    serieDuracion.ToolTip = "Tarea: #VALX\nPromedio: #VALY";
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
                var desde = dateTimePicker1.Value;
                var hasta = dateTimePicker2.Value;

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
                g.DrawString($"Reporte de Duración Promedio por Tarea \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}\nCantidad: {comboBox1.SelectedItem}", fuenteNormal, Brushes.Black, margenIzquierdo, margenSuperior + 20);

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

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            CargarDatosFechas();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            CargarDatosFechas();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatosFechas();
        }
    }
}
