using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using NucleoAccess.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Reportes.Zona_Controalada
{
    public partial class TasksLogsHist : Form
    {

        private int filaActual = 0; // Para llevar el control de la fila actual en la impresión
        public TasksLogsHist()
        {
            InitializeComponent();
            dgvTasksLogsHist.AutoGenerateColumns = false;
            dgvTasksLogsHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TaskLogsId", HeaderText = "ID" });
            dgvTasksLogsHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TaskId", HeaderText = "Tarea ID" });
            dgvTasksLogsHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "Matrícula" });
            dgvTasksLogsHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DosimeterId", HeaderText = "Dosímetro ID" });
            dgvTasksLogsHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StartTime", HeaderText = "Fecha/Hora Inicio" });
            dgvTasksLogsHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EndTime", HeaderText = "Fecha/Hora Fin" });
            dgvTasksLogsHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AbsorbedDose", HeaderText = "Dosis (µSv)" });
            dgvTasksLogsHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Notes", HeaderText = "Notas" });
            CargarComboBoxes();
            CargarLogs();
        }

        private void CargarComboBoxes()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var userService = new UserService(new UserRepository(context), new CardRfidRepository(context));
                    var taskService = new TaskService(new TaskRepository(context), new ZoneRepository(context));
                    var zoneService = new ZoneService(new ZoneRepository(context));
                    var dosimeterService = new DosimeterService(new DosimeterRepository(context));

                    comboUser.Items.Clear();
                    comboUser.DataSource = userService.GetEmployeesForComboBox();
                    comboUser.DisplayMember = "Value";
                    comboUser.ValueMember = "Key";
                    comboUser.SelectedIndex = -1;

                    cmbTarea.Items.Clear();
                    cmbTarea.DataSource = taskService.GetAllTasksForComboBox();
                    cmbTarea.DisplayMember = "Value";
                    cmbTarea.ValueMember = "Key";
                    cmbTarea.SelectedIndex = -1;

                    comboZone.Items.Clear();
                    comboZone.DataSource = zoneService.GetZonesControlForComboBox();
                    comboZone.DisplayMember = "Value";
                    comboZone.ValueMember = "Key";
                    comboZone.SelectedIndex = -1;

                    cmbDosimetro.Items.Clear();
                    cmbDosimetro.DataSource = dosimeterService.GetAllDosimetersForComboBox();
                    cmbDosimetro.DisplayMember = "Value";
                    cmbDosimetro.ValueMember = "Key";
                    cmbDosimetro.SelectedIndex = -1;

                    cmbEstado.Items.Clear();
                    cmbEstado.Items.AddRange(new[] { "Abierta", "Cerrada" });
                    cmbEstado.SelectedIndex = -1;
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
                    var service = new TaskLogsService(new TaskLogsRepository(context), new TaskRepository(context), new ZoneRepository(context), new UserRepository(context), new DosimeterRepository(context));
                    var logs = service.GetAllTasksLogss();
                    dgvTasksLogsHist.DataSource = logs;
                    dateStart.Value = (DateTime)logs.Min(l => l.StartTime);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar historial de tareas: {ex.Message}");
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
                    var service = new TaskLogsService(new TaskLogsRepository(context), new TaskRepository(context), new ZoneRepository(context), new UserRepository(context), new DosimeterRepository(context));

                    var tasksLogs = (List<TasksLogs>)dgvTasksLogsHist.DataSource ?? service.GetAllTasksLogss();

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
                    g.DrawString("Reporte de Tareas", fuenteCuerpo, Brushes.Black, x, y + 20);
                    g.DrawLine(penLinea, x, y + 40, e.MarginBounds.Right, y + 40);

                    y += 60;
                    g.DrawString("HISTORIAL DETALLADO DEL TAREAS", fuenteTitulo, Brushes.Black, x, y);
                    y += 40;

                    // 2. --- ENCABEZADOS DE TABLA ---
                    // Definimos anchos de columna fijos para que todo quede alineado
                    int[] anchos = { 50, 50, 50, 50, 85, 85, 50, 80 };
                    string[] titulos = { "ID", "Tarea", "Matric", "Dosim", "Fecha/Hora\nInicio", "Fecha/Hora\nFin", "Dosis\n(µSv)", "Notas" };

                    int tempX = x;
                    for (int i = 0; i < titulos.Length; i++)
                    {
                        g.DrawString(titulos[i], fuenteCabeceraTabla, Brushes.Black, tempX, y);
                        tempX += anchos[i];
                    }

                    y += 40;
                    g.DrawLine(penLinea, x, y, e.MarginBounds.Right, y);
                    y += 10;

                    while (filaActual < tasksLogs.Count)
                    {
                        var taskLog = tasksLogs[filaActual];
                        tempX = x;

                        // Dibujar cada celda
                        g.DrawString(taskLog.TaskLogsId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[0];
                        g.DrawString(taskLog.TaskId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[1];
                        g.DrawString(taskLog.UserId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[2];
                        g.DrawString(taskLog.DosimeterId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[3];
                        g.DrawString(taskLog.StartTime?.ToString("dd/MM/yyyy") ?? "N/A", fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[4];
                        g.DrawString(taskLog.EndTime?.ToString("dd/MM/yyyy") ?? "N/A", fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[5];
                        g.DrawString(taskLog.AbsorbedDose.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[6];
                        g.DrawString(taskLog.Notes?.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);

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
        private void button1_Click(object sender, EventArgs e)
        {
            using (var context = new NucleoAccessContext())
            {
                var serviceTaskLogs = new TaskLogsService(new TaskLogsRepository(context), new TaskRepository(context), new ZoneRepository(context), new UserRepository(context), new DosimeterRepository(context));
                var serviceTask = new TaskService(new TaskRepository(context), new ZoneRepository(context));
                var serviceDosimeter = new DosimeterService(new DosimeterRepository(context));

                var logs = serviceTaskLogs.GetAllTasksLogss();
                var tasks = serviceTask.GetAllTasks();
                var dosimeter = serviceDosimeter.GetAllDosimeters();

                if (comboUser.SelectedIndex != -1)
                    logs = logs.Where(l => l.UserId == comboUser.SelectedValue.ToString()).ToList();
                if (cmbTarea.SelectedIndex != -1)
                    logs = logs.Where(l => l.TaskId == (int)cmbTarea.SelectedValue).ToList();
                if (comboZone.SelectedIndex != -1)
                {
                    tasks = tasks.Where(t => t.ZoneId == (int)comboZone.SelectedValue).ToList();
                    var taskIds = tasks.Select(t => t.TaskId).ToList();
                    logs = logs.Where(l => taskIds.Contains(l.TaskId)).ToList();
                }
                if (dateStart.Checked)
                    logs = logs.Where(l => l.StartTime >= dateStart.Value).ToList();
                if (dateEnd.Checked)
                    logs = logs.Where(l => l.EndTime <= dateEnd.Value).ToList();
                if (cmbDosimetro.SelectedIndex != -1)
                    logs = logs.Where(l => l.DosimeterId == (int)cmbDosimetro.SelectedValue).ToList();
                if (cmbEstado.SelectedIndex != -1)
                {
                    if (cmbEstado.SelectedIndex == 0) // Pendiente
                        logs = logs.Where(l => l.Status == "Abierta").ToList();
                    else if (cmbEstado.SelectedIndex == 1) // En Progreso
                        logs = logs.Where(l => l.Status == "Cerrada").ToList();
                }

                dgvTasksLogsHist.DataSource = logs;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            comboUser.SelectedIndex = -1;
            comboZone.SelectedIndex = -1;
            cmbTarea.SelectedIndex = -1;
            cmbDosimetro.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;
            dateStart.Checked = false;
            dateStart.Value = DateTime.Now;
            dateEnd.Checked = false;
            dateStart.Value = DateTime.Now;
            CargarLogs();
        }

        private void button5_Click(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TasksLogsHist_Load(object sender, EventArgs e)
        {

        }
    }
}
