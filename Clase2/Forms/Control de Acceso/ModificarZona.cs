using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Control_de_Acceso
{
    public partial class ModificarZona : Form
    {
        private readonly int zoneId;
        public ModificarZona(int ZoneId)
        {
            InitializeComponent();
            zoneId = ZoneId;
            CargarZona();
        }

        private void CargarZona()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new ZoneService(new ZoneRepository(context));
                    var zone = service.GetById(zoneId);
                    if (zone == null)
                    {
                        MessageBox.Show("Zona no encontrada.");
                        this.Close();
                        return;
                    }
                    txtNombreZona.Text = zone.ZoneName;
                    txtDescripcion.Text = zone.Description;
                    checkBox1.Checked = zone.IsControlled;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuario: {ex.Message}");
                this.Close();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                // Lógica para agregar la zona
                var zone = new Zones
                {
                    ZoneId = zoneId,
                    ZoneName = txtNombreZona.Text,
                    Description = txtDescripcion.Text,
                    IsControlled = checkBox1.Checked
                };

                if (MessageBox.Show($"¿Desea modificar {txtNombreZona.Text}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)

                    using (var context = new NucleoAccessContext())
                    {
                        var zoneService = new ZoneService(new ZoneRepository(context));
                        zoneService.UpdateZone(zone);

                        MessageBox.Show("Zona modificada correctamente.");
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
