using NucleoAccess.Data;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Reportes.Zona_Controlada
{
    public partial class DosisVSLimite : Form
    {
        public DosisVSLimite()
        {
            InitializeComponent();
        }
        private void DosisVSLimite_Load(object sender, EventArgs e)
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
                    var desde = dateStart.Value;
                    var hasta = dateEnd.Value;
                    var cantDatos = comboBox1.SelectedItem.ToString();

                    // Corregido: obtener los logs de tareas y agrupar por tarea para calcular el promedio de dosis
                    var datosReporte = ctx.Tasks
                        .Select(t => new
                        {
                            NombreTarea = t.Name,
                            LimiteDosis = t.Limit,
                            PromedioDosis = ctx.TasksLogs
                                .Where(tl => tl.TaskId == t.TaskId && (tl.StartTime >= desde && tl.EndTime <= hasta))
                                .Average(tl => (decimal?)tl.AbsorbedDose) ?? 0
                        }).ToList()
                        .AsQueryable();

                    if (cantDatos != "Todos")
                    {
                        datosReporte = datosReporte.Take(int.Parse(cantDatos));
                    }

                    // 1. Limpieza inicial
                    chart1.Series.Clear();
                    chart1.Titles.Clear();
                    chart1.ChartAreas[0].AxisX.CustomLabels.Clear();
                    chart1.Titles.Add($"Dosis Promedio (µSv) vs. Límite de Seguridad (µSv) por Tarea \nDesde: {dateStart.Value:D} - Hasta: {dateEnd.Value:D}");

                    // 2. Crear la Serie de Columnas (Dosis Real)
                    var serieDosis = new System.Windows.Forms.DataVisualization.Charting.Series("Dosis Promedio");
                    serieDosis.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                    serieDosis.Color = Color.CornflowerBlue;

                    // 3. Crear la Serie de Línea (Límite de Referencia)
                    var serieLimite = new System.Windows.Forms.DataVisualization.Charting.Series("Límite de la Tarea");
                    serieLimite.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                    serieLimite.Color = Color.Red;
                    serieLimite.BorderWidth = 3;
                    serieLimite.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle; // Punto en cada dato

                    // Mostrar el valor numérico al final de cada barra
                    serieDosis.IsValueShownAsLabel = true;
                    serieDosis.LabelFormat = "0.00";

                    // 4. Cargar los datos a las series
                    foreach (var item in datosReporte)
                    {
                        // Añadimos el mismo nombre de tarea en X para que coincidan verticalmente
                        serieDosis.Points.AddXY(item.NombreTarea, item.PromedioDosis);
                        serieLimite.Points.AddXY(item.NombreTarea, item.LimiteDosis);
                    }

                    // 5. Agregar las series al gráfico
                    chart1.Series.Add(serieDosis);
                    chart1.Series.Add(serieLimite);

                    // Opcional: Ajustes de estética para los ejes
                    chart1.ChartAreas[0].AxisX.Title = "Tareas";
                    chart1.ChartAreas[0].AxisY.Title = "Nivel de Radiación (µSv)";
                    chart1.ChartAreas[0].AxisX.Interval = 1;

                    serieDosis.ToolTip = "Tarea: #VALX\nPromedio Dosis (µSv): #VALY";
                    serieLimite.ToolTip = "Tarea: #VALX\nLímite Dosis (µSv): #VALY";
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

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                var desde = dateStart.Value;
                var hasta = dateEnd.Value;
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
                g.DrawString($"Reporte de Dosis Promedio (µSv) vs. Límite de Seguridad por Tarea (µSv) \nDesde: {dateStart.Value:D} - Hasta: {dateEnd.Value:D}\nCantidad: {comboBox1.SelectedItem}", fuenteNormal, Brushes.Black, margenIzquierdo, margenSuperior + 20);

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

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dateStart_ValueChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dateEnd_ValueChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}

