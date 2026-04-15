using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using NucleoAccess.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Zona_Controlada
{
    public partial class TareaIniciaManual : Form
    {
        public TareaIniciaManual()
        {
            InitializeComponent();
            CargarCheckList();
        }

        private void CargarCheckList()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var taskService = new TaskService(new TaskRepository(context), new ZoneRepository(context));
                    var dosimeterService = new DosimeterService(new DosimeterRepository(context));

                    var tasks = taskService.GetAllTasksForComboBox();
                    clbTareas.DataSource = null;
                    clbTareas.DataSource = tasks;
                    clbTareas.DisplayMember = "Value";
                    clbTareas.ValueMember = "Key";

                    var dosimeter = dosimeterService.GetAllDosimetersInUseForComboBox();
                    clbDosimetros.DataSource = null;
                    clbDosimetros.DataSource = dosimeter;
                    clbDosimetros.DisplayMember = "Value";
                    clbDosimetros.ValueMember = "Key";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar CheckList: {ex.Message}");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (clbDosimetros.CheckedItems.Count > 1)
                {
                    MessageBox.Show("Debe seleccionar solo un dosímetro");
                    return;
                }

                if (clbTareas.CheckedItems.Count > 1)
                {
                    MessageBox.Show("Debe seleccionar solo una tarea");
                    return;
                }

                using (var context = new NucleoAccessContext())
                {
                    var service = new TaskLogsService(new TaskLogsRepository(context), new TaskRepository(context), new ZoneRepository(context), new UserRepository(context), new DosimeterRepository(context));
                    var serviceDosimeter = new DosimeterService(new DosimeterRepository(context));

                    var taskId = ((KeyValuePair<int, string>)clbTareas.CheckedItems[0]).Key; // Solo el primer seleccionado
                    var userId = txtMatricula.Text; // Ejemplo, obtén el UserId seleccionado
                    var dosimeterId = ((KeyValuePair<int, string>)clbDosimetros.CheckedItems[0]).Key; // Solo el primer seleccionado
                    var startTime = DateTime.Now;

                    var taskLog = new TasksLogs
                    {
                        TaskId = taskId,
                        UserId = userId,
                        DosimeterId = dosimeterId,
                        StartTime = startTime,
                        Notes = txtNota.Text,
                        Status = "Abierta"
                    };

                    Console.WriteLine("TaskId: {0}, UserId: {1}, DosimeterId: {2}", taskLog.TaskId, taskLog.UserId, taskLog.DosimeterId);

                    Console.WriteLine(taskLog.TaskId.ToString(), taskLog.UserId.ToString(), taskLog.DosimeterId.ToString());

                    var dosimeter = new Dosimeters
                    {
                        DosimeterId = dosimeterId,
                        InUse = true
                    };

                    serviceDosimeter.UpdateDosimeter(dosimeter); // Marca el dosímetro como en uso
                    service.AddTasksLogs(taskLog); // Ajusta según tu método
                }
                MessageBox.Show("Tarea agregada correctamente.");

                txtMatricula.Clear();
                txtNombre.Clear();
                txtNota.Clear();
                CargarCheckList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar tarea: {ex.Message}");
                return;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new UserService(new UserRepository(context), new CardRfidRepository(context));

                    var user = service.GetById(txtMatricula.Text);
                    if (user == null)
                    {
                        MessageBox.Show("Matrícula no encontrada.");
                        return;
                    }

                    txtNombre.Text = $"{user.FirstName} {user.LastName}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void txtMatricula_TextChanged(object sender, EventArgs e)
        {
            btnBuscar.Enabled = !string.IsNullOrWhiteSpace(txtMatricula.Text);
        }

        private void txtTarea_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new TaskService(new TaskRepository(context), new ZoneRepository(context));

                    var tasks = service.GetAllTasksForComboBox();
                    tasks = tasks.Where(t => t.Value.Contains(txtTarea.Text)).ToList();
                    if (tasks == null)
                    {
                        MessageBox.Show("Tarea no encontrada.");
                        return;
                    }
                    clbTareas.DataSource = tasks;
                    clbTareas.DisplayMember = "Value";
                    clbTareas.ValueMember = "Key";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new DosimeterService(new DosimeterRepository(context));

                    var dosimeters = service.GetAllDosimetersInUseForComboBox();
                    dosimeters = dosimeters.Where(d => d.Value.Contains(txtDosimetro.Text)).ToList();
                    if (dosimeters == null)
                    {
                        MessageBox.Show("Dosímetro no encontrado.");
                        return;
                    }
                    clbDosimetros.DataSource = dosimeters;
                    clbDosimetros.DisplayMember = "Value";
                    clbDosimetros.ValueMember = "Key";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

