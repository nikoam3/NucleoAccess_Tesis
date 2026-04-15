using NucleoAccess.Data;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Reportes.Zona_Controlada
{
    public partial class TareaXDosimetro : Form
    {
        public TareaXDosimetro()
        {
            InitializeComponent();
        }

        private void TareaXDosimetro_Load(object sender, EventArgs e)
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

                    var usoDosimetros = ctx.Dosimeters
                    .Select(d => new
                    {
                        // Usamos el número de serie o modelo para la etiqueta
                        Identificador = d.DosimeterId,
                        // Contamos cuántos logs tiene asociados
                        TotalUsos = ctx.TasksLogs
                        .Where(tl => tl.DosimeterId == d.DosimeterId && tl.Status == "Cerrada" && (tl.StartTime >= desde && tl.EndTime <= hasta))
                        .Count()
                    })
                    .Where(x => x.TotalUsos > 0) // Solo los que se han usado al menos una vez
                    .OrderByDescending(x => x.TotalUsos)
                    .ToList()
                    .AsQueryable();

                    if (cantDatos != "Todos")
                    {
                        usoDosimetros = usoDosimetros.Take(int.Parse(cantDatos));
                    }

                    chart1.Series.Clear();
                    chart1.Titles.Clear();
                    chart1.Titles.Add($"Distribución de Uso por Dosímetro \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}");

                    var seriePie = new System.Windows.Forms.DataVisualization.Charting.Series("Dosímetros");

                    // Cambia a 'Doughnut' si prefieres el estilo de anillo (más moderno)
                    seriePie.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

                    foreach (var item in usoDosimetros)
                    {
                        // Agregamos el punto: X es la etiqueta, Y es la cantidad
                        int puntoIndice = seriePie.Points.AddXY(item.Identificador, item.TotalUsos);

                        // Configuramos la etiqueta para que muestre: "Serie: Valor"
                        seriePie.Points[puntoIndice].Label = "#VALX: #VALY";
                    }

                    chart1.Series.Add(seriePie);

                    // --- Toques estéticos ---

                    // 1. Mostrar las etiquetas afuera de la torta para que no se pisen
                    seriePie["PieLabelStyle"] = "Outside";

                    // 2. Dibujar líneas conectoras hacia las etiquetas
                    seriePie["PieLineColor"] = "Black";

                    // 3. Efecto 3D suave (opcional, le da profundidad)
                    chart1.ChartAreas[0].Area3DStyle.Enable3D = true;
                    chart1.ChartAreas[0].Area3DStyle.Inclination = 45;

                    // 4. Habilitar la leyenda a un costado
                    chart1.Legends[0].Enabled = true;

                    seriePie.ToolTip = "Dosímetro: #VALX\nTotal Usos: #VALY";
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
                g.DrawString($"Reporte de Distribución de Uso por Dosímetro \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}\nCantidad: {comboBox1.SelectedItem}", fuenteNormal, Brushes.Black, margenIzquierdo, margenSuperior + 20);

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
