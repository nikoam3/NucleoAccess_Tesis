using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Control_de_Acceso
{
    public partial class AccessLogsHist : Form
    {
        // Campos nuevos para controlar la paginación al imprimir
        private int filaActual = 0;

        public AccessLogsHist()
        {
            InitializeComponent();

            dataGridViewLogs.AutoGenerateColumns = false;
            dataGridViewLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LogId", HeaderText = "ID" });
            dataGridViewLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "Usuario" });
            dataGridViewLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ZoneId", HeaderText = "Zona" });
            dataGridViewLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Timestamp", HeaderText = "Fecha y Hora" });
            dataGridViewLogs.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Success", HeaderText = "Éxito" });
            dataGridViewLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ErrorMessage", HeaderText = "Mensaje de Error" });
            CargarComboBoxes();
            CargarLogs();
        }


        private void Logs_Load(object sender, EventArgs e)
        {
            //CargarLogs();
        }
        private void CargarComboBoxes()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var userService = new UserService(new UserRepository(context), new CardRfidRepository(context));
                    var zoneService = new ZoneService(new ZoneRepository(context));
                    // Llenar ComboBox de usuarios
                    comboUser.DataSource = userService.GetEmployeesForComboBox();
                    comboUser.DisplayMember = "Value"; // Muestra "E001 - Juan Perez"
                    comboUser.ValueMember = "Key"; // Almacena "E001"
                    comboUser.SelectedIndex = -1; // Sin selección inicial

                    // Llenar ComboBox de zonas
                    comboZone.DataSource = zoneService.GetAllZonesForComboBox();
                    comboZone.DisplayMember = "Value"; // Muestra "ZRC"
                    comboZone.ValueMember = "Key"; // Almacena 1
                    comboZone.SelectedIndex = -1; // Sin selección inicial


                    // Configurar ComboBox para éxito/fallo
                    comboSuccess.Items.AddRange(new[] { "Todos", "Éxito", "Fallo" });
                    comboSuccess.SelectedIndex = 0; // "Todos" por defecto
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox: {ex.Message}");
            }
        }

        private void CargarLogs()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new AccessLogService(
                        new AccessLogRepository(context),
                        new UserRepository(context),
                        new ZoneRepository(context));

                    var logs = service.GetAllAccessLogs();

                    dataGridViewLogs.DataSource = logs;
                    dateStart.Value = logs.Min(l => l.Timestamp);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar logs: {ex.Message}");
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

        private void PrintDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new AccessLogService(
                        new AccessLogRepository(context),
                        new UserRepository(context),
                        new ZoneRepository(context));

                    var accessLogs = (List<AccessLogs>)dataGridViewLogs.DataSource ?? service.GetAllAccessLogs();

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
                    g.DrawString("Reporte de Accesos Logs", fuenteCuerpo, Brushes.Black, x, y + 20);
                    g.DrawLine(penLinea, x, y + 40, e.MarginBounds.Right, y + 40);

                    y += 60;
                    g.DrawString("HISTORIAL DETALLADO DE ACCESOS", fuenteTitulo, Brushes.Black, x, y);
                    y += 40;

                    // 2. --- ENCABEZADOS DE TABLA ---
                    // Definimos anchos de columna fijos para que todo quede alineado
                    int[] anchos = { 50, 50, 40, 130, 50, 130 };
                    string[] titulos = { "ID", "Matrí", "Zona", "Fecha/Hora", "Estado", "Mensaje" };

                    int tempX = x;
                    for (int i = 0; i < titulos.Length; i++)
                    {
                        g.DrawString(titulos[i], fuenteCabeceraTabla, Brushes.Black, tempX, y);
                        tempX += anchos[i];
                    }

                    y += 20;
                    g.DrawLine(penLinea, x, y, e.MarginBounds.Right, y);
                    y += 10;

                    while (filaActual < accessLogs.Count)
                    {
                        var accessLog = accessLogs[filaActual];
                        tempX = x;

                        // Dibujar cada celda
                        g.DrawString(accessLog.LogId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[0];
                        g.DrawString(accessLog.UserId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[1];
                        g.DrawString(accessLog.ZoneId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[2];
                        g.DrawString(accessLog.Timestamp.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[3];
                        g.DrawString(accessLog.Success ? "OK" : "ERROR", fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[4];
                        g.DrawString(accessLog.ErrorMessage?.ToString() ?? "N/A", fuenteCuerpo, Brushes.Black, tempX, y);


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
        private void button2_Click(object sender, EventArgs e)
        {
            comboUser.SelectedIndex = -1;
            comboZone.SelectedIndex = -1;
            comboSuccess.SelectedIndex = 0;
            dateStart.Checked = false;
            dateStart.Value = DateTime.Now;
            dateEnd.Checked = false;
            dateStart.Value = DateTime.Now;
            CargarLogs();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var context = new NucleoAccessContext())
            {
                var service = new AccessLogService(
                    new AccessLogRepository(context),
                    new UserRepository(context),
                    new ZoneRepository(context));

                var logs = (List<AccessLogs>)dataGridViewLogs.DataSource ?? service.GetAllAccessLogs();

                if (comboUser.SelectedIndex != -1)
                    logs = logs.Where(l => l.UserId == comboUser.SelectedValue.ToString()).ToList();
                if (comboZone.SelectedIndex != -1)
                    logs = logs.Where(l => l.ZoneId == (int)comboZone.SelectedValue).ToList();
                if (dateStart.Checked)
                    logs = logs.Where(l => l.Timestamp >= dateStart.Value).ToList();
                if (dateEnd.Checked)
                    logs = logs.Where(l => l.Timestamp <= dateEnd.Value).ToList();
                if (comboSuccess.SelectedIndex > 0)
                {
                    if (comboSuccess.SelectedIndex == 1)
                        logs = logs.Where(l => l.Success).ToList();
                    if (comboSuccess.SelectedIndex == 2)
                        logs = logs.Where(l => !l.Success).ToList();
                }
                dataGridViewLogs.DataSource = logs;
            }
        }

        private void comboUser_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}

