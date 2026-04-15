using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using NucleoAccess.Services;
using System;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Zona_Controlada
{
    public partial class TareaCerrarManual : Form
    {
        public TareaCerrarManual()
        {
            InitializeComponent();
            dgvTareaHist.AutoGenerateColumns = false;
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TaskLogsId", HeaderText = "Historial ID" });
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TaskId", HeaderText = "Tarea ID" });
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "Usuario ID" });
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DosimeterId", HeaderText = "Dosimetro ID" });
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StartTime", HeaderText = "Fecha/Hora Inicio" });
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EndTime", HeaderText = "Fecha/Hora Fin" });
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Estado" });
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AbsorbedDose", HeaderText = "Dosis Absorbida (µSv)" });
            dgvTareaHist.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Notes", HeaderText = "Notas" });
            CargarTareas();
        }

        private void CargarTareas()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new TaskLogsService(new TaskLogsRepository(context), new TaskRepository(context), new ZoneRepository(context), new UserRepository(context), new DosimeterRepository(context));
                    dgvTareaHist.DataSource = service.GetAllOpen();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar historial de tareas: {ex.Message}");
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTareaHist.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una tarea para cerrar.");
                    return;
                }

                var TaskLogsId = dgvTareaHist.SelectedRows[0].Cells[0].Value.ToString();
                var TaskLogsIdInt = int.Parse(TaskLogsId);
                var TaskId = dgvTareaHist.SelectedRows[0].Cells[1].Value.ToString();
                var AbsorbedDose = decimal.Parse(dgvTareaHist.SelectedRows[0].Cells[7].Value.ToString());
                var Notes = dgvTareaHist.SelectedRows[0].Cells[8].Value.ToString();

                if (MessageBox.Show($"¿Está seguro de que desea cerrar la tarea {TaskId}?", "Confirmar eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var context = new NucleoAccessContext())
                    {
                        var serviceTaskLog = new TaskLogsService(new TaskLogsRepository(context), new TaskRepository(context), new ZoneRepository(context), new UserRepository(context), new DosimeterRepository(context));
                        var serviceDosimeter = new DosimeterService(new DosimeterRepository(context));
                        var serviceTask = new TaskService(new TaskRepository(context), new ZoneRepository(context));
                        
                        var taskLog = serviceTaskLog.GetById(TaskLogsIdInt);
                        var dosimeter = serviceDosimeter.GetById(taskLog.DosimeterId);
                        var task = serviceTask.GetById(int.Parse(TaskId));

                        dosimeter.RadiationLevel += AbsorbedDose; //actualizamos el nivel de radiación del dosímetro sumando la dosis absorbida de la tarea que se cierra

                        if (AbsorbedDose >= task.Limit)
                        {
                            MessageBox.Show("Atención! La dosis absorbida es mayor al límite de dosis de la tarea.", "Contactarse con supervisor!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }

                        var taskLogUpdate = new TasksLogs
                        {
                            TaskLogsId = taskLog.TaskLogsId,
                            TaskId = taskLog.TaskId,
                            UserId = taskLog.UserId,
                            DosimeterId = taskLog.DosimeterId,
                            StartTime = taskLog.StartTime,
                            EndTime = DateTime.Now,
                            Status = "Cerrada",
                            AbsorbedDose = AbsorbedDose,
                            Notes = Notes
                        };

                        var dosimeterUpdate = new Dosimeters
                        {
                            DosimeterId = dosimeter.DosimeterId,
                            RadiationLevel = dosimeter.RadiationLevel,
                            InUse = false
                        };

                        serviceTaskLog.UpdateTasksLogs(taskLogUpdate);
                        serviceDosimeter.UpdateDosimeter(dosimeterUpdate);
                        MessageBox.Show("Tarea cerrada correctamente.");
                        CargarTareas();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cerrar la tarea: {ex.Message}");
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
