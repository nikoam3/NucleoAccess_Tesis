using NucleoAccess.Data;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace NucleoAccess.Forms.Reportes.Control_de_Accesos
{
    public partial class TrazabilidadXUser : Form
    {

        public TrazabilidadXUser()
        {
            InitializeComponent();
            CargarCombobox();
        }


        private void CargarCombobox()
        {
            try
            {
                cmbEmpleado.Items.Clear();

                var context = new NucleoAccessContext();
                var empleadoService = new UserService(new UserRepository(context), new CardRfidRepository(context));
                var zonaService = new ZoneService(new ZoneRepository(context));

                cmbEmpleado.DataSource = empleadoService.GetEmployeesForComboBox();
                cmbEmpleado.DisplayMember = "Value"; // Muestra "E001 - Juan Perez"
                cmbEmpleado.ValueMember = "Key"; // Almacena "E001"
                cmbEmpleado.SelectedIndex = -1; // Sin selección inicial
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox: {ex.Message}");
            }
        }
        private void TrazabilidadXUser_Load(object sender, EventArgs e)
        {

        }

        private void cmbEmpleado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEmpleado.SelectedValue == null) return;
            CargarTrazabilidad();
        }
        private void CargarTrazabilidad()
        {
            using (var ctx = new NucleoAccessContext())
            {
                var userId = cmbEmpleado.SelectedValue.ToString();
                var desde = dateTimePicker1.Value.Date;
                var hasta = dateTimePicker2.Value.Date.AddDays(1).AddSeconds(-1);

                var logs = ctx.AccessLogs
                    .Where(a => a.UserId == userId && a.Timestamp >= desde && a.Timestamp <= hasta)
                    .OrderBy(a => a.Timestamp)
                    .ToList();

                if (logs.Count == 0) return; // Evitar errores si no hay datos

                chart1.Series.Clear();
                var area = chart1.ChartAreas[0];
                area.AxisX.CustomLabels.Clear();

                // --- 1. AJUSTE DE "ZOOM" (Eliminar espacios en blanco) ---
                // Buscamos la hora más temprana y la más tardía de los logs para cerrar el rango
                double minTime = logs.Min(l => l.Timestamp.TimeOfDay.TotalDays) - 0.01; // -15 min buffer
                double maxTime = logs.Max(l => l.Timestamp.TimeOfDay.TotalDays) + 0.01; // +15 min buffer

                area.AxisY.Minimum = Math.Max(0, minTime);
                area.AxisY.Maximum = Math.Min(1, maxTime);
                area.AxisY.LabelStyle.Format = "HH:mm";
                area.AxisY.IntervalType = DateTimeIntervalType.Minutes;
                area.AxisY.Interval = 30; // Muestra etiquetas cada 30 minutos

                // --- 2. CONFIGURACIÓN DEL EJE DE DÍAS (Vertical) ---
                area.AxisX.Interval = 1;
                area.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64); // Grilla suave
                area.AxisX.LabelStyle.IsEndLabelVisible = false;

                // --- 3. PROCESAR DÍAS ---
                var logsPorDia = logs.GroupBy(l => l.Timestamp.Date).ToList();
                int dayIndex = 1;

                foreach (var dia in logsPorDia)
                {
                    area.AxisX.CustomLabels.Add(dayIndex - 0.5, dayIndex + 0.5, dia.Key.ToString("dd/MM/yyyy"));

                    var listaLogs = dia.ToList();
                    for (int i = 0; i < listaLogs.Count; i++)
                    {
                        var actual = listaLogs[i];
                        // Calculamos duración: si no hay próximo log, le damos 30 min por defecto para que se vea la barra
                        DateTime fin = (i + 1 < listaLogs.Count && listaLogs[i + 1].Timestamp.Date == dia.Key)
                                       ? listaLogs[i + 1].Timestamp
                                       : actual.Timestamp.AddMinutes(10);
                        // 1. Calculamos la duración en minutos
                        double duracionMinutos = (fin - actual.Timestamp).TotalMinutes;

                        string nombreZona = ctx.Zones.FirstOrDefault(z => z.ZoneId == actual.ZoneId)?.ZoneName ?? "Desconocida";

                        if (chart1.Series.FindByName(nombreZona) == null)
                        {
                            var nuevaSerie = new Series(nombreZona);
                            nuevaSerie.ChartType = SeriesChartType.RangeBar;
                            nuevaSerie.YValueType = ChartValueType.Time;
                            nuevaSerie["PointWidth"] = "0.6"; // <--- ESTO HACE LAS BARRAS MÁS GRUESAS
                            // 2. Configuración estética de las etiquetas

                            nuevaSerie.Font = new Font("Arial", 8f, FontStyle.Bold);
                            nuevaSerie.LabelForeColor = Color.Black; // Cambiá a White si tus barras son muy oscuras

                            chart1.Series.Add(nuevaSerie);
                        }
                        // 3. Agregamos el punto y le ponemos el texto
                        int pIndex = chart1.Series[nombreZona].Points.AddXY(dayIndex, actual.Timestamp.TimeOfDay.TotalDays, fin.TimeOfDay.TotalDays);

                        // Si la duración es muy cortita (ej. < 5 min), quizás no convenga poner texto para que no se amontone
                        if (duracionMinutos >= 5)
                        {
                            chart1.Series[nombreZona].Points[pIndex].Label = $"{(int)duracionMinutos} min";
                            chart1.Series[nombreZona].Points[pIndex].LabelForeColor = Color.Black; // Si la barra es de color fuerte
                        }
                        // Mantenemos el ToolTip que es súper útil
                        chart1.Series[nombreZona].Points[pIndex].ToolTip = $"{nombreZona}\nPermanencia: {(int)duracionMinutos} min\nDesde: {actual.Timestamp:HH:mm}\nHasta: {fin:HH:mm}";
                        // X = Posición del día, Y = (Inicio, Fin)
                        chart1.Series[nombreZona].Points.AddXY(dayIndex, actual.Timestamp.TimeOfDay.TotalDays, fin.TimeOfDay.TotalDays);
                        chart1.Series[nombreZona].Points.Last().ToolTip = $"{nombreZona}\nEntrada: {actual.Timestamp:HH:mm}\nSalida: {fin:HH:mm}";
                    }
                    dayIndex++;
                }

                // Ajustamos el límite del eje X para que no sobre espacio arriba ni abajo
                area.AxisX.Minimum = 0.5;
                area.AxisX.Maximum = dayIndex - 0.5;

                chart1.ChartAreas[0].RecalculateAxesScale();
            }
        }
        /*
        private void CargarTrazabilidad()
        {
            using (var ctx = new NucleoAccessContext())
            {
                var userIdSeleccionado = cmbEmpleado.SelectedValue.ToString();
                var desde = dateTimePicker1.Value;
                var hasta = dateTimePicker2.Value;

                // 1. Obtener los datos ordenados
                var trazabilidad = ctx.AccessLogs
                    .Where(a => a.UserId == userIdSeleccionado && (a.Timestamp >= desde && a.Timestamp <= hasta))
                    .OrderBy(a => a.Timestamp)
                    .Select(a => new
                    {
                        Zone = ctx.Zones.FirstOrDefault(z => z.ZoneId == a.ZoneId).ZoneName,
                        a.Timestamp,
                        a.ZoneId // Necesitamos el ID para el Join o para usarlo directamente
                    })
                    .ToList();

                chart1.Series.Clear();
                chart1.Titles.Clear();

                // Configuración para el eje X (Tiempo)
                chart1.ChartAreas[0].AxisX.Title = "Fecha y Hora del Acceso";
                //chart1.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm"; // Formato de hora
                //chart1.ChartAreas[0].AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Hours;

                // Configuración del Eje Y (Zonas)
                chart1.ChartAreas[0].AxisY.Title = "Zonas Recorridas";
                chart1.ChartAreas[0].AxisY.Minimum = 0;
                chart1.ChartAreas[0].AxisY.Maximum = ctx.Zones.Count() + 1;

                // Establecer las etiquetas del Eje Y usando los nombres de las zonas
                chart1.ChartAreas[0].AxisY.CustomLabels.Clear();
                foreach (var kvp in ctx.Zones.ToList())
                {
                    // Agrega una etiqueta personalizada para el valor numérico
                    chart1.ChartAreas[0].AxisY.CustomLabels.Add(kvp.ZoneId - 0.5, kvp.ZoneId + 0.5, kvp.ZoneName);
                }

                // 1. Crear una nueva Serie
                System.Windows.Forms.DataVisualization.Charting.Series serieTrazabilidad = new System.Windows.Forms.DataVisualization.Charting.Series("Recorrido de Zona");

                // Usamos StepLine para visualizar mejor los saltos entre zonas, o Line para una tendencia
                serieTrazabilidad.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StepLine;
                serieTrazabilidad.BorderWidth = 2;
                serieTrazabilidad.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;

                // 2. Cargar los puntos
                foreach (var item in trazabilidad)
                {
                    // El Eje X es el tiempo, el Eje Y es el índice numérico de la zona
                    serieTrazabilidad.Points.AddXY(item.Timestamp.ToString("g"), item.ZoneId);
                    // Opcional: Mostrar el nombre de la zona como etiqueta sobre el punto
                    serieTrazabilidad.Points.Last().Label = item.Timestamp.ToString("T");
                }

                // 3. Agregar la Serie
                chart1.Series.Add(serieTrazabilidad);
                chart1.Titles.Add($"Trazabilidad del Usuario {userIdSeleccionado} \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}");
                chart1.ChartAreas[0].RecalculateAxesScale();
                /*
                chart1.Series.Clear();
                var serieTimeline = new Series("Recorrido");
                serieTimeline.ChartType = SeriesChartType.Point; // O 'Line' para ver el camino unido
                serieTimeline.MarkerSize = 10;
                serieTimeline.MarkerStyle = MarkerStyle.Circle;

                foreach (var log in trazabilidad)
                {
                    // X = Fecha/Hora, Y = Nombre de la Zona
                    serieTimeline.Points.AddXY(log.Timestamp, log.Zone);
                }

                chart1.Series.Add(serieTimeline);

                // Ajuste para que el eje X muestre bien las horas
                chart1.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm";
                chart1.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Hours;
                
            }
        }*/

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
                g.DrawString($"Reporte de Trazabilidad del Usuario {cmbEmpleado.SelectedValue.ToString()} \nDesde: {dateTimePicker1.Value:D} - Hasta: {dateTimePicker2.Value:D}", fuenteNormal, Brushes.Black, margenIzquierdo, margenSuperior + 20);

                // Línea divisoria superior
                g.DrawLine(penLinea, margenIzquierdo, margenSuperior + 55, margenDerecho, margenSuperior + 55);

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
            CargarTrazabilidad();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            CargarTrazabilidad();
        }
    }
}
