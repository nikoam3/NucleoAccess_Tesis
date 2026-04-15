using NucleoAccess.Data;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Reportes.Zona_Controlada
{
    public partial class DosisXUser : Form
    {
        public DosisXUser()
        {
            InitializeComponent();
        }

        private void DosisXUser_Load(object sender, EventArgs e)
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

                    var datosDosis = ctx.Users
                    .Select(u => new
                    {
                        NombreCompleto = u.FirstName + " " + u.LastName,
                        // Sumamos la dosis, manejando el posible nulo
                        TotalDose = ctx.TasksLogs
                        .Where(tl => tl.UserId == u.UserId && (tl.StartTime >= desde && tl.EndTime <= hasta))
                        .Sum(tl => (decimal?)tl.AbsorbedDose) ?? 0
                    })
                    .Where(x => x.TotalDose > 0) // Opcional: solo mostrar quienes tengan dosis
                    .OrderByDescending(x => x.TotalDose)
                    .ToList()
                    .AsQueryable();

                    if (cantDatos != "Todos")
                    {
                        datosDosis = datosDosis.Take(int.Parse(cantDatos));
                    }

                    // 1. Limpieza total
                    chart1.Series.Clear();
                    chart1.Titles.Clear();
                    chart1.ChartAreas[0].AxisX.CustomLabels.Clear();

                    // 2. Título del reporte
                    chart1.Titles.Add($"Acumulado de Dosis de Radiación (µSv) por Personal \nDesde: {dateStart.Value:D} - Hasta: {dateEnd.Value:D}");

                    // 3. Crear la Serie
                    var serieDosis = new System.Windows.Forms.DataVisualization.Charting.Series("Dosis Acumulada");

                    // Elegimos 'Bar' para barras horizontales (mejor para leer nombres largos)
                    // O 'Column' para barras verticales tradicionales
                    serieDosis.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
                    serieDosis.Color = Color.Teal; // Un color profesional

                    // Mostrar el valor numérico al final de cada barra
                    serieDosis.IsValueShownAsLabel = true;
                    serieDosis.LabelFormat = "0.00";

                    // 4. Cargar los datos
                    foreach (var item in datosDosis)
                    {
                        serieDosis.Points.AddXY(item.NombreCompleto, item.TotalDose);
                    }

                    // 5. Agregar la serie al control
                    chart1.Series.Add(serieDosis);

                    // 6. Ajustes de estética en los ejes
                    chart1.ChartAreas[0].AxisX.Title = "Personal";
                    chart1.ChartAreas[0].AxisX.Interval = 1; // Fuerza a mostrar todos los nombres
                    chart1.ChartAreas[0].AxisY.Title = "µSv (MicroSieverts)";

                    serieDosis.ToolTip = "Nombre: #VALX\nDosis (µSv): #VALY";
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

        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {

        }

        private void btnImprimir_Click_1(object sender, EventArgs e)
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

        private void printDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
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
                g.DrawString($"Reporte de Acumulado de Dosis de Radiación (µSv) por Personal \nDesde: {dateStart.Value:D} - Hasta: {dateEnd.Value:D}\nCantidad: {comboBox1.SelectedItem}", fuenteNormal, Brushes.Black, margenIzquierdo, margenSuperior + 20);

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

        private void dateStart_ValueChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dateEnd_ValueChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}

