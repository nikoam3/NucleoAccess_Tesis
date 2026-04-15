using NucleoAccess;
using System;
using System.Windows.Forms;

namespace Clase2
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var loginForm = new NucleoAccess.Forms.Login())
            {
                var result = loginForm.ShowDialog();
                if (result != DialogResult.OK && loginForm.userLogin == null)
                {
                    return; // Salir si el inicio de sesión falla o se cancela
                }
                else
                {
                    UserLoginDTO.Role = loginForm.userLogin.ROLE; // Establecer el usuario actual en la sesión
                    UserLoginDTO.Matricula = loginForm.userLogin.UserId;
                    Application.Run(new MenuPrincipal(loginForm.userLogin));
                }
            }
        }
    }
}
