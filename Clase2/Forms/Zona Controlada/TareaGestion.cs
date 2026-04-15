using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Zona_Controlada
{
    public partial class TareaGestion : Form
    {
        private int filaActual = 0; // Para controlar la impresión paginada
        public TareaGestion()
        {
            InitializeComponent();
            dgvTareas.AutoGenerateColumns = false;
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TaskId", HeaderText = "ID" });
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Nombre" });
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ZoneId", HeaderText = "Zona ID" });
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Descripción" });
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Limit", HeaderText = "Límite Dosis (µSv)" });
            CargarTareas();
            CargarCombobox();
        }
        private void CargarCombobox()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new ZoneService(new ZoneRepository(context));
                    cmbZones.DataSource = service.GetZonesControlForComboBox();
                    cmbZones.DisplayMember = "Value";
                    cmbZones.ValueMember = "Key";
                    cmbZones.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox: {ex.Message}");
            }
        }

        private void CargarTareas()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new TaskService(new TaskRepository(context), new ZoneRepository(context));
                    dgvTareas.DataSource = service.GetAllTasks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tareas: {ex.Message}");
            }
        }

        private void Limpiar()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtLimite.Text = "";
            cmbZones.SelectedIndex = -1;
            CargarTareas();
        }

        private void TareaGestion_Load(object sender, EventArgs e)
        {

        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            using (var context = new NucleoAccessContext())
            {
                var service = new TaskService(new TaskRepository(context), new ZoneRepository(context));

                var tasks = service.GetAllTasks();

                if (txtId.TextLength > 0)
                    tasks = tasks.Where(t => t.TaskId == int.Parse(txtId.Text)).ToList();
                if (txtName.TextLength > 0)
                    tasks = tasks.Where(t => t.Name.ToLower().Contains(txtName.Text.ToLower())).ToList();
                if (cmbZones.SelectedIndex >= 0)
                    tasks = tasks.Where(t => t.ZoneId == int.Parse(cmbZones.SelectedValue.ToString())).ToList();
                if (txtLimite.TextLength > 0)
                    tasks = tasks.Where(t => t.Limit <= decimal.Parse(txtLimite.Text)).ToList();

                dgvTareas.DataSource = tasks;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTareas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una tarea para eliminar.");
                    return;
                }

                var TaskId = dgvTareas.SelectedRows[0].Cells[0].Value.ToString();
                var TaskIdInt = int.Parse(TaskId);

                if (MessageBox.Show($"¿Está seguro de que desea eliminar la tarea {TaskIdInt}?", "Confirmar eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var context = new NucleoAccessContext())
                    {
                        var service = new TaskService(new TaskRepository(context), new ZoneRepository(context));
                        service.DeleteTask(TaskIdInt);
                        MessageBox.Show("Tarea eliminada correctamente.");
                        Limpiar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar la tarea: {ex.Message}");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTareas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una tarea para modificar.");
                    return;
                }

                var TaskId = dgvTareas.SelectedRows[0].Cells[0].Value.ToString();
                var TaskIdInt = int.Parse(TaskId);

                TareaModificar tareaModificar = new TareaModificar(TaskIdInt);
                tareaModificar.FormClosed += (s, args) => CargarTareas();
                tareaModificar.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar tarea: {ex.Message}");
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
                    var service = new TaskService(new TaskRepository(context), new ZoneRepository(context));

                    var tasks = (List<Tasks>)dgvTareas.DataSource ?? service.GetAllTasks();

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
                    g.DrawString("HISTORIAL DETALLADO DE TAREAS", fuenteTitulo, Brushes.Black, x, y);
                    y += 40;

                    // 2. --- ENCABEZADOS DE TABLA ---
                    // Definimos anchos de columna fijos para que todo quede alineado
                    int[] anchos = { 50, 200, 80, 250 };
                    string[] titulos = { "ID", "Nombre", "ZonaID", "Descripcion" };

                    int tempX = x;
                    for (int i = 0; i < titulos.Length; i++)
                    {
                        g.DrawString(titulos[i], fuenteCabeceraTabla, Brushes.Black, tempX, y);
                        tempX += anchos[i];
                    }

                    y += 20;
                    g.DrawLine(penLinea, x, y, e.MarginBounds.Right, y);
                    y += 10;

                    while (filaActual < tasks.Count)
                    {
                        var task = tasks[filaActual];
                        tempX = x;

                        // Dibujar cada celda
                        g.DrawString(task.TaskId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[0];
                        g.DrawString(task.Name.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[1];
                        g.DrawString(task.TaskId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[2];
                        e.Graphics.DrawString(task.Description.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        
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
    }
}

