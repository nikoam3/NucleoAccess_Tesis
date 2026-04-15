using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Control_de_Acceso
{
    public partial class AgregarZona : Form
    {
        public AgregarZona()
        {
            InitializeComponent();
            CargarComboBox();
        }

        private void Label4_Click(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {

        }
        private void CargarComboBox()
        {
            try
            {
                cmbTipo.Items.Clear();
                cmbTipo.Items.AddRange(new[] { "Zona Controlada", "Zona Convencional" });
                cmbTipo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox: {ex.Message}");
            }
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                bool isControlled = false;
                if (cmbTipo.SelectedIndex == 0) isControlled = true;

                // Lógica para agregar la zona
                var zone = new Zones
                {
                    ZoneName = txtNombreZona.Text,
                    Description = txtDescripcion.Text,
                    IsControlled = isControlled
                };

                if (MessageBox.Show($"¿Desea agregar {txtNombreZona.Text}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)

                    using (var context = new NucleoAccessContext())
                    {
                        var zoneService = new ZoneService(new ZoneRepository(context));
                        zoneService.CreateZone(zone);

                        MessageBox.Show("Zona agregada correctamente.");
                        this.Close(); // Cerrar tras agregar
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar la zona: {ex.Message}");
            }
        }
    }
}
