using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Clase2
{
    public partial class TareaAgregar : Form
    {
        public TareaAgregar()
        {
            InitializeComponent();
            CargarCheckList();
            txtName.TextChanged += CheckFields;
            txtDescripcion.TextChanged += CheckFields;
            txtLimit.TextChanged += CheckFields;
            clbZonas.ItemCheck += CheckFields;
            CheckFields(null, null);
        }
        private void CheckFields(object sender, EventArgs e)
        {
            btnAgregar.Enabled = !string.IsNullOrWhiteSpace(txtName.Text) &&
                !string.IsNullOrWhiteSpace(txtDescripcion.Text) &&
                !string.IsNullOrWhiteSpace(txtLimit.Text) &&
                clbZonas.CheckedItems.Count >= 0;
        }

        private void CargarCheckList()
        {
            try
            {
                clbZonas.Items.Clear();
                using (var context = new NucleoAccessContext())
                {
                    var service = new ZoneService(new ZoneRepository(context));
                    var zones = service.GetZonesControlForComboBox();
                    clbZonas.DataSource = zones;
                    clbZonas.DisplayMember = "Value";
                    clbZonas.ValueMember = "Key";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar CheckList: {ex.Message}");
            }
        }

        private void Limpiar()
        {
            txtName.Clear();
            txtDescripcion.Clear();
            txtLimit.Clear();
            for (int i = 0; i < clbZonas.Items.Count; i++)
            {
                clbZonas.SetItemChecked(i, false);
            }
        }

        private void TareaAgregar_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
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
                        string name = txtName.Text; // Ejemplo, obtén el UserId seleccionado
                        string description = txtDescripcion.Text; // Ejemplo, obtén el UserId seleccionado
                        var limit = decimal.Parse(txtLimit.Text);

                        foreach (var zoneId in selectedZoneIds)
                        {
                            var task = new Tasks
                            {
                                Name = name,
                                Description = description,
                                ZoneId = zoneId,
                                Limit = limit
                            };

                            taskService.CreateTask(task); // Ajusta según tu método
                        }
                        MessageBox.Show("Tarea agregada correctamente.");
                        Limpiar();
                    }
                }
                else
                {
                    MessageBox.Show("No se seleccionó ninguna zona.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar tarea: {ex.Message}");
                return;
            }
        }
    }
}

