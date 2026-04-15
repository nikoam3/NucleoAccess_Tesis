using NucleoAccess.Data.Models;
using NucleoAccess.Forms.Control_de_Acceso;
using NucleoAccess.Forms.Reportes.Control_de_Accesos;
using NucleoAccess.Forms.Reportes.Zona_Controalada;
using NucleoAccess.Forms.Reportes.Zona_Controlada;
using NucleoAccess.Forms.Zona_Controlada;
using System;
using System.Windows.Forms;

namespace Clase2
{
    public partial class MenuPrincipal : Form
    {
        private readonly UsersLogin usersLogin;
        public MenuPrincipal(UsersLogin usersLogin)
        {
            this.usersLogin = usersLogin;
            InitializeComponent();
            // Configurar MenuStrip según rol
            ConfigureMenuStrip();
        }

        private void ConfigureMenuStrip()
        {
            if (usersLogin == null || string.IsNullOrWhiteSpace(usersLogin.ROLE))
            {
                foreach (ToolStripItem it in menuStrip1.Items)
                    it.Visible = false;
                return;
            }

            var role = usersLogin.ROLE.Trim();

            // Admin ve todo
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                foreach (ToolStripItem it in menuStrip1.Items)
                    it.Visible = true;
                return;
            }

            // Definir qué items top-level son visibles por rol
            var allowed = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (string.Equals(role, "AccessControl", StringComparison.OrdinalIgnoreCase))
            {
                allowed.Add("sistemaToolStripMenuItem");
                allowed.Add("controlDeAccesoToolStripMenuItem");
                allowed.Add("empleadoToolStripMenuItem");
                // HABILITAMOS el padre para que pueda ver el submenú
                allowed.Add("reportesToolStripMenuItem");

                // OCULTAMOS específicamente el submenú que no debe ver
                zonaControladaToolStripMenuItem.Visible = false;
                controlDeAccesosToolStripMenuItem.Visible = true;
            }
            else if (string.Equals(role, "ControlledZones", StringComparison.OrdinalIgnoreCase))
            {
                allowed.Add("sistemaToolStripMenuItem");
                allowed.Add("tareasToolStripMenuItem");

                // HABILITAMOS el padre para que pueda ver el submenú
                allowed.Add("reportesToolStripMenuItem");

                // OCULTAMOS específicamente el submenú que no debe ver
                controlDeAccesosToolStripMenuItem.Visible = false;
                zonaControladaToolStripMenuItem.Visible = true;
            }
            else if (string.Equals(role, "Reports", StringComparison.OrdinalIgnoreCase))
            {
                allowed.Add("sistemaToolStripMenuItem");
                allowed.Add("reportesToolStripMenuItem");
            }

            foreach (ToolStripItem item in menuStrip1.Items)
            {
                // Sólo deshabilitar en lugar de ocultar, usar item.Enabled = allowed.Contains(item.Name);
                item.Visible = allowed.Contains(item.Name);
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AcercaDe acercaDe = new AcercaDe();
            acercaDe.Show();
        }

        private void listarEmpleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmpleadoGestion empleadoListar = new EmpleadoGestion();
            empleadoListar.Show();
        }

        private void agregarEmpleadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmpleadoAgregar empleadoAgregar = new EmpleadoAgregar();
            empleadoAgregar.Show();
        }

        private void agregarNuevaTareaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TareaAgregar tareaAgregar = new TareaAgregar();
            tareaAgregar.Show();
        }

        private void listarTareasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TareaIniciaManual tareaIniciaManual = new TareaIniciaManual();
            tareaIniciaManual.Show();
        }

        private void modificarEmpleadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmpleadoGestion empleadoListar = new EmpleadoGestion();
            empleadoListar.Show();
        }

        private void eliminarTareaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TareaGestion tareaGestion = new TareaGestion();
            tareaGestion.Show();
        }

        private void históricosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccessLogsHist logs = new AccessLogsHist();
            logs.Show();
        }

        private void verEnVivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccessLogsEnVivo accessLogsEnVivo = new AccessLogsEnVivo();
            accessLogsEnVivo.Show();
        }

        private void agregarZonaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AgregarZona agregarZona = new AgregarZona();
            agregarZona.Show();
        }

        private void gestiónDeAccesosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GestionAccesos gestionAccesos = new GestionAccesos();
            gestionAccesos.Show();
        }

        private void gestiónZonasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GestiondeZonas gestiondeZonas = new GestiondeZonas();
            gestiondeZonas.Show();
        }

        private void historialTareasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cerrarTareaManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TareaCerrarManual tareaCerrarManual = new TareaCerrarManual();
            tareaCerrarManual.Show();
        }

        private void históricosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TasksLogsHist tasksLogsHist = new TasksLogsHist();
            tasksLogsHist.Show();
        }

        private void zonaControladaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void controlDeAccesosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void enVivoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void reportesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TasksLogsHist tasksLogsHist = new TasksLogsHist();
            tasksLogsHist.Show();
        }

        private void reportesToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            AccessLogsHist accessLogsHist = new AccessLogsHist();
            accessLogsHist.Show();
        }

        private void simulaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Simulación simulación = new Simulación();
            simulación.Show();
        }

        private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Simulación test = new Simulación();
            test.Show();
        }

        private void accessoPorZonaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void intentosFallidosPorUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccesoDenegadoXUser intentoFallidoXUser = new AccesoDenegadoXUser();
            intentoFallidoXUser.Show();
        }

        private void tasaDeÉxtitosFallidosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TasaExitoFallo tasaExitoFallo = new TasaExitoFallo();
            tasaExitoFallo.Show();
        }

        private void tráficoDiarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TraficoDiario traficoDiario = new TraficoDiario();
            traficoDiario.Show();
        }

        private void tráficoPorZonasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TraficoZona traficoZona = new TraficoZona();
            traficoZona.Show();
        }

        private void tráficoPorZRCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TrazabilidadXUser trazabilidadXUser = new TrazabilidadXUser();
            trazabilidadXUser.Show();
        }

        private void traficoPorHoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TraficoHorario traficoHorario = new TraficoHorario();
            traficoHorario.Show();
        }

        private void historialControlDeAccesosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccessLogsHist accessLogsHist = new AccessLogsHist();
            accessLogsHist.Show();
        }

        private void topsUsuariosPorZonasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TopUsersXZona topUsersXZona = new TopUsersXZona();
            topUsersXZona.Show();
        }

        private void historialTareasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TasksLogsHist tasksLogsHist = new TasksLogsHist();
            tasksLogsHist.Show();
        }

        private void dosisLímiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DosisVSLimite dosisVSLimite = new DosisVSLimite();
            dosisVSLimite.Show();
        }

        private void dosisPorPersonalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DosisXUser dosisXUser = new DosisXUser();
            dosisXUser.Show();
        }

        private void duracionPorTareaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DuracionXTarea duracionXTarea = new DuracionXTarea();
            duracionXTarea.Show();
        }

        private void dosisPorTareaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DosisXTarea dosisXTarea = new DosisXTarea();
            dosisXTarea.Show();
        }

        private void tareaPorDosímetroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TareaXDosimetro tareaXDosimetro = new TareaXDosimetro();
            tareaXDosimetro.Show();
        }

        private void tendendiaPorTareaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TendenciaDiariaXTarea tendenciaDiariaXTarea = new TendenciaDiariaXTarea();
            tendenciaDiariaXTarea.Show();
        }

        private void tráficoPorZRCToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TraficoXZRC traficoXZRC = new TraficoXZRC();
            traficoXZRC.Show();
        }
    }
}
