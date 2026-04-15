using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Windows.Forms;

namespace Clase2
{
    public partial class EmpleadoAgregar : Form
    {
        public EmpleadoAgregar()
        {
            InitializeComponent();
            CargarComboBox();
            //btnAgregar.Click += btnAgregar_Click;
            dateTimePicker1.MinDate = DateTime.Now;
        }

        private void CargarComboBox()
        {
            try
            {
                cmbRole.Items.Clear();
                cmbRole.Items.AddRange(new[] { "Empleado", "Visita", "Contratista" });
                cmbRole.SelectedIndex = 0; // Por defecto: Empleado

                cmbCardRfid.Items.Clear();
                using (var context = new NucleoAccessContext())
                {
                    var cardRfidService = new CardRfidService(new CardRfidRepository(context));
                    var cardsRfid = cardRfidService.GetCardRfidsByUnused();
                    for (int i = 0; i < cardsRfid.Count; i++)
                    {
                        cmbCardRfid.Items.Add(cardsRfid[i].CardRfidId);
                    }
                }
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

                if (cmbRole.SelectedIndex == 0)
                {
                    dateTimePicker1.Enabled = false;
                }

                var user = new Users
                {
                    FirstName = txtNombre.Text,
                    LastName = txtApellido.Text,
                    Role = cmbRole.Text,
                    IsActive = true,
                    CardRfidId = cmbCardRfid.Text,
                };

                if (MessageBox.Show($"¿Desea agregar a {txtNombre.Text} {txtApellido.Text}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var context = new NucleoAccessContext())
                    {
                        var userService = new UserService(new UserRepository(context), new CardRfidRepository(context));
                        userService.CreateUsers(user);

                        var cardRfidService = new CardRfidService(new CardRfidRepository(context));
                        var cardRfid = cardRfidService.GetById(cmbCardRfid.Text);
                        cardRfid.InUse = true;
                        cardRfid.CertificationExpiration = dateTimePicker1.Value;
                        cardRfidService.UpdateCardRfid(cardRfid);

                        MessageBox.Show("Empleado agregado correctamente.");
                        Limpiar();
                        //this.Close(); // Cerrar tras agregar
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar usuario: {ex.Message}");
            }
        }
        private void Limpiar()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            cmbRole.SelectedIndex = 0;
            if (cmbCardRfid.Items.Count > 0)
                cmbCardRfid.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }
    }
}

