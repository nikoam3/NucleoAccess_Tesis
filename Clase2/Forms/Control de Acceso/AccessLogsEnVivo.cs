using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Control_de_Acceso
{
    public partial class AccessLogsEnVivo : Form
    {
        private readonly Timer _timer;
        private readonly Random _random;
        private readonly Dictionary<string, Panel> _zonePanels;
        private string errorMessage;

        public AccessLogsEnVivo()
        {
            InitializeComponent();

            dgvAccessLogs.AutoGenerateColumns = false;
            dgvAccessLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LogId", HeaderText = "ID" });
            dgvAccessLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "Usuario" });
            dgvAccessLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ZoneId", HeaderText = "Zona" });
            dgvAccessLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Timestamp", HeaderText = "Fecha y Hora" });
            dgvAccessLogs.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Success", HeaderText = "Éxito" });
            dgvAccessLogs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ErrorMessage", HeaderText = "Mensaje de Error" });
            CargarDatos();

            _random = new Random();
            _zonePanels = new Dictionary<string, Panel>();
            _timer = new Timer { Interval = 10000 }; // 10 segundos
            _timer.Tick += Timer_Tick;
            _timer.Start();
            InitializeUI();
        }

        private void CargarDatos()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var accessLogService = new AccessLogService(new AccessLogRepository(context), new UserRepository(context), new ZoneRepository(context));
                    var logs = accessLogService.GetAllAccessLogs();
                    dgvAccessLogs.DataSource = logs.OrderByDescending(l => l.Timestamp).Take(50).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeUI()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var zoneService = new ZoneService(new ZoneRepository(context));
                    var zones = zoneService.GetAllZones();
                    int x = 20, y = 20;
                    foreach (var zone in zones)
                    {
                        var panel = new Panel
                        {
                            Size = new Size(100, 100),
                            Location = new Point(x, y),
                            BorderStyle = BorderStyle.FixedSingle
                        };
                        var label = new Label
                        {
                            Text = zone.ZoneName,
                            Location = new Point(10, 10),
                            Size = new Size(80, 20)
                        };

                        var userLabel = new Label
                        {
                            Name = "userLabel",
                            Text = "",
                            Location = new Point(80, 35),
                            Size = new Size(80, 20),
                            TextAlign = ContentAlignment.MiddleCenter,
                            Visible = false
                        };

                        panel.Controls.Add(label);
                        panel.Controls.Add(userLabel);
                        panel.Tag = zone.ZoneId;
                        this.Controls.Add(panel);
                        _zonePanels[zone.ZoneId.ToString()] = panel;

                        x += 120;
                        if (x > this.ClientSize.Width - 120)
                        {
                            x = 20;
                            y += 140;
                        }

                        // Dibujar círculo gris por defecto
                        panel.Paint += (s, e) =>
                        {
                            e.Graphics.FillEllipse(Brushes.DarkGray, 40, 40, 20, 20);
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar UI: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var userService = new UserService(new UserRepository(context), new CardRfidRepository(context));
                    var zoneService = new ZoneService(new ZoneRepository(context));
                    var accessLogService = new AccessLogService(new AccessLogRepository(context), new UserRepository(context), new ZoneRepository(context));
                    var userZoneAccessService = new UserZoneAccessService(new UserZoneAccessRepository(context), new UserRepository(context), new ZoneRepository(context));

                    // Generar acceso aleatorio
                    var users = userService.GetAll();
                    var zones = zoneService.GetAllZones();
                    if (users.Any() && zones.Any())
                    {
                        var user = users[_random.Next(users.Count)];
                        var zone = zones[_random.Next(zones.Count)];

                        var userZoneAccess = userZoneAccessService.GetUserZoneAccessByUserId(user.UserId);

                        bool hasAccess = userZoneAccess.Any(uza =>
                            uza.ZoneId == zone.ZoneId &&
                            uza.AccessStartDate <= DateTime.Now &&
                            (uza.AccessEndDate == null || uza.AccessEndDate >= DateTime.Now));

                        if (userZoneAccess.Any(uza => uza.AccessEndDate <= DateTime.Now))
                        {
                            errorMessage = "Permiso vencido";
                        }
                        else if (!hasAccess)
                        {
                            errorMessage = "Acceso denegado";
                        }
                        else
                        {
                            errorMessage = "";
                        }

                        // Mostrar alerta si falló
                        if (!hasAccess)
                        {
                            MessageBox.Show($"Acceso fallido: {user.UserId} intentó acceder a {zone.ZoneName}. Error: {errorMessage}",
                                "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        var log = new AccessLogs
                        {
                            UserId = user.UserId,
                            ZoneId = zone.ZoneId,
                            Timestamp = DateTime.Now,
                            Success = hasAccess,
                            ErrorMessage = errorMessage
                        };

                        accessLogService.CreateAccessLog(log);
                        // Actualizar UI
                        _ = UpdateAccessLogs(log.ZoneId, log.Success, log.UserId);
                        CargarDatos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al simular acceso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateAccessLogs(int zoneId, bool success, string userId)
        {
            try
            {
                var panel = _zonePanels[zoneId.ToString()];
                using (var g = panel.CreateGraphics())
                {
                    var brush = success ? Brushes.Green : Brushes.Red;
                    g.FillEllipse(brush, 40, 40, 20, 20);

                    /*await Task.Delay(1000); // Mantener el color por 2 segundos
                    g.FillEllipse(Brushes.DarkGray, 40, 40, 20, 20);*/
                    // Mostrar label temporal
                    var status = panel.Controls.Find("userLabel", false).FirstOrDefault() as Label;
                    if (status != null)
                    {
                        status.Text = $"{userId}";
                        status.ForeColor = success ? Color.Lime : Color.Red;
                        status.Visible = true;
                        status.BringToFront();
                    }

                    await Task.Delay(1000); // Mantener 1 segundo

                    // Ocultar label y restaurar dibujo por repaint (gris)
                    if (status != null)
                    {
                        status.Visible = false;
                    }

                    // Forzar repintado en hilo UI
                    if (panel.IsHandleCreated)
                    {
                        if (panel.InvokeRequired)
                            panel.BeginInvoke((Action)(() => panel.Invalidate()));
                        else
                            panel.Invalidate();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar UI: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Detener el Timer principal
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= Timer_Tick; // Desuscribir evento
                _timer.Dispose();
            }
        }

        // En el lector RFID (o simulador)
        /*private void SimularMarcacion(string userId, string zoneId)
        {
            try
            {
                var service = new AccessLogService();

                // Detectar si es SALIDA (marcó 2 veces en misma zona)
                var lastLog = service.GetLastAccess(userId);
                bool isExit = lastLog != null && lastLog.ZoneId == zoneId && !lastLog.IsExit;

                service.RegisterAccess(userId, zoneId, isExit);

                MostrarAccesoConcedido(zoneId, isExit ? "SALIDA" : "ENTRADA");
            }
            catch (Exception ex)
            {
                MostrarAccesoDenegado(ex.Message);
            }
        }*/

        private void AccessLogsEnVivo_Load(object sender, EventArgs e)
        {

        }
    }
}
