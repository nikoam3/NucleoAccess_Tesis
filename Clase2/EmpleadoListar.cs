using Clase5;
using NucleoAccess.Data;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Windows.Forms;

namespace Clase2
{
    public partial class EmpleadoListar : Form
    {
        private readonly UserService userService;

        public EmpleadoListar()
        {
            InitializeComponent();
            /*using (var context = new NucleoAccessContext())
            {
                userService = new UserService(new UserRepository(context));
            }
            this.Load += (sender, e) => CargarEmpleados();
            comboBoxRole.Items.AddRange(new[] { "Employee", "Visitor" });
            comboBoxRole.SelectedIndex = 0;*/
        }

        private void EmpleadoListar_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new UserService(new UserRepository(context));
                    dataGridViewEmpleado.DataSource = service.GetAll();
                    dataGridViewEmpleado.Columns["FingerprintData"].Visible = false;
                    dataGridViewEmpleado.Columns["CertificationExpiration"].HeaderText = "Vencimiento Certificación";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleados: {ex.Message}");
            }
        }


        private void btnReporte_Click(object sender, EventArgs e)
        {
            SaveFileDialog cuadroDialogo = new SaveFileDialog();
            cuadroDialogo.RestoreDirectory = true;
            cuadroDialogo.ShowDialog();

            ClaseEmpleado objEmpleado = new ClaseEmpleado();
            objEmpleado.Reporte(cuadroDialogo.FileName);
        }

        private void btnGrafico_Click(object sender, EventArgs e)
        {
            ReporteDosisPersona reporteDosisPersona = new ReporteDosisPersona();
            reporteDosisPersona.Show();
        }
    }
}
