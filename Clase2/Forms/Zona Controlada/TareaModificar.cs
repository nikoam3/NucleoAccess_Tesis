using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Zona_Controlada
{
    public partial class TareaModificar : Form
    {
        private readonly int taskId;

        public TareaModificar(int TaskId)
        {
            InitializeComponent();
            this.taskId = TaskId;
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var taskService = new TaskService(new TaskRepository(context), new ZoneRepository(context));
                    var task = taskService.GetById(taskId);
                    if (task == null)
                    {
                        MessageBox.Show("Tarea no encontrada.");
                        this.Close();
                        return;
                    }
                    txtName.Text = task.Name;
                    txtDescripcion.Text = task.Description;
                    txtLimit.Text = task.Limit.ToString();
                    clbZonas.Items.Clear();

                    var zoneService = new ZoneService(new ZoneRepository(context));
                    var zones = zoneService.GetZonesControlForComboBox();
                    clbZonas.DataSource = zones;
                    clbZonas.DisplayMember = "Value";
                    clbZonas.ValueMember = "Key";
                    clbZonas.SelectedValue = task.ZoneId;

                    for (int i = 0; i < clbZonas.Items.Count; i++)
                    {
                        if (((KeyValuePair<int, string>)clbZonas.Items[i]).Key == task.ZoneId)
                        {
                            clbZonas.SetItemChecked(i, true);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }

        private void TareaModificar_Load(object sender, EventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedZoneIds = new List<int>();
                foreach (KeyValuePair<int, string> item in clbZonas.CheckedItems)
                {
                    selectedZoneIds.Add(item.Key); // Agrega el int (ZoneId)
                }

                if (selectedZoneIds.Any())
                {
                    using (var context = new NucleoAccessContext())
                    {
                        var taskService = new TaskService(new TaskRepository(context), new ZoneRepository(context));
                        string name = txtName.Text;
                        string description = txtDescripcion.Text;
                        var limit = decimal.Parse(txtLimit.Text);

                        foreach (var zoneId in selectedZoneIds)
                        {
                            var task = new Tasks
                            {
                                TaskId = this.taskId,
                                Name = name,
                                Description = description,
                                ZoneId = zoneId,
                                Limit = limit
                            };

                            taskService.UpdateTask(task); // Ajusta según tu método
                        }
                        MessageBox.Show("Tarea modificada correctamente.");
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("No se seleccionó ninguna tarea.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar tarea: {ex.Message}");
                return;
            }
        }
    }
}
