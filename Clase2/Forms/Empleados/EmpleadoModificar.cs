using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Empleados
{
    public partial class EmpleadoModificar : Form
    {
        private readonly string userId;
        public EmpleadoModificar(string UserId)
        {
            InitializeComponent();
            userId = UserId;

            // Configurar ComboBox
            CargarComboBox();

            // Cargar datos del usuario
            CargarUsuario();

        }
        private void CargarComboBox()
        {
            try
            {
                cmbRole.Items.Clear();
                cmbRole.Items.AddRange(new[] { "Empleado", "Visita", "Contratista" });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox: {ex.Message}");
            }
        }

        private void CargarUsuario()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new UserService(new UserRepository(context), new CardRfidRepository(context));
                    var user = service.GetById(userId);
                    if (user == null)
                    {
                        MessageBox.Show("Usuario no encontrado.");
                        this.Close();
                        return;
                    }
                    txtUserId.Text = user.UserId;
                    txtUserId.ReadOnly = true;
                    txtFirstName.Text = user.FirstName;
                    txtLastName.Text = user.LastName;
                    cmbRole.Text = user.Role;
                    checkBox1.Checked = user.IsActive;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuario: {ex.Message}");
                this.Close();
            }
        }
        private void EmpleadoModificar_Load(object sender, EventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new UserService(new UserRepository(context), new CardRfidRepository(context));
                    var userUpdate = service.GetById(userId);
                    var user = new Users
                    {
                        UserId = txtUserId.Text,
                        FirstName = txtFirstName.Text,
                        LastName = txtLastName.Text,
                        Role = cmbRole.Text,
                        IsActive = checkBox1.Checked,
                        CardRfidId = userUpdate.CardRfidId
                    };

                    if (MessageBox.Show($"¿Desea modificar a {txtFirstName.Text} {txtLastName.Text}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        service.UpdateUsers(user);
                        MessageBox.Show("Usuario actualizado correctamente.");
                        this.Close();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar usuario: {ex.Message} {(ex.InnerException != null ? "\nDetalles: " + ex.InnerException.Message : "")}");
            }
        }
    }
}
