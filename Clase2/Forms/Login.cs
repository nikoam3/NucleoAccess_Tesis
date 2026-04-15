using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Services;
using System;
using System.Windows.Forms;

namespace NucleoAccess.Forms
{
    public partial class Login : Form
    {
        public UsersLogin userLogin { get; private set; }
        public Login()
        {
            InitializeComponent();
            // Habilitar botón solo si ambos campos están llenos
            txtUserId.TextChanged += (s, e) => btnLogin.Enabled = !string.IsNullOrWhiteSpace(txtUserId.Text) && !string.IsNullOrWhiteSpace(txtPassword.Text);
            txtPassword.TextChanged += (s, e) => btnLogin.Enabled = !string.IsNullOrWhiteSpace(txtUserId.Text) && !string.IsNullOrWhiteSpace(txtPassword.Text);
            btnLogin.Enabled = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new UserLoginService(new UserLoginRepository(context));
                    userLogin = service.Authenticate(txtUserId.Text.Trim(), txtPassword.Text);
                    DialogResult = DialogResult.OK;
                    MessageBox.Show("Inicio de sesión exitoso.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        // Mostrar contraseña mientras se mantiene pulsado
        private void btnShowPassword_MouseDown_1(object sender, MouseEventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
        }

        // Asegurar ocultamiento si el cursor sale del botón
        private void btnShowPassword_MouseLeave(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;

        }
        // Volver a ocultar al soltar
        private void btnShowPassword_MouseUp(object sender, MouseEventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;

        }
    }
}
