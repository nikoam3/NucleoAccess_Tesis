using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Control_de_Acceso
{
    public partial class ModificarAccesos : Form
    {
        private readonly string matricula;
        private readonly int zonaId;

        public ModificarAccesos(int ZonaId, string Matricula)
        {
            InitializeComponent();
            this.matricula = Matricula;
            this.zonaId = ZonaId;
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var zoneService = new ZoneService(new ZoneRepository(context));

                    var zones = zoneService.GetAllZonesForComboBox();
                    clbZonas.DataSource = zones;
                    clbZonas.DisplayMember = "Value";
                    clbZonas.ValueMember = "Key";
                    clbZonas.SelectedValue = zonaId;
                    for (int i = 0; i < clbZonas.Items.Count; i++)
                    {
                        if (((KeyValuePair<int, string>)clbZonas.Items[i]).Key == zonaId)
                        {
                            clbZonas.SetItemChecked(i, true);
                            break;
                        }
                    }

                    var userService = new UserService(new UserRepository(context), new CardRfidRepository(context));
                    var user = userService.GetById(matricula);
                    if (user == null)
                    {
                        MessageBox.Show("Matrícula no encontrada.");
                        return;
                    }
                    txtNombre.Text = user.FirstName;
                    txtApellido.Text = user.LastName;
                    txtTipo.Text = user.Role;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los datos: {ex.Message}");
                this.Close();
            }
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
                        var accessService = new UserZoneAccessService(new UserZoneAccessRepository(context), new UserRepository(context), new ZoneRepository(context));

                        foreach (var zoneId in selectedZoneIds)
                        {
                            var userZoneAccess = new UsersZonesAccess
                            {
                                UserId = this.matricula,
                                ZoneId = zoneId,
                                AccessStartDate = DateTime.Now,
                                AccessEndDate = dtpFechaFin.Value
                            };
                            accessService.UpdateUserZoneAccess(userZoneAccess); // Ajusta según tu método
                        }
                        MessageBox.Show("Acceso modificado correctamente.");
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("No se seleccionó ningún acceso.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar acceso: {ex.Message}");

            }
        }
    }
}

