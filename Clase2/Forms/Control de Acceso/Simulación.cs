using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Control_de_Acceso
{
    public partial class Simulación : Form
    {

        private readonly Dictionary<string, PictureBox> _zonePanels = new Dictionary<string, PictureBox>();

        private Image _closedDoor, _openDoor;
        private Timer _movementTimer;
        private Random _random = new Random();

        public Simulación()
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
            InitializeUI();
            StartMovementSimulation();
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

                    int x = 40, y = 40;
                    int spacingX = 140, spacingY = 160;

                    // Rutas de imágenes
                    string folder = Path.Combine(Application.StartupPath, "Images", "Zonas");
                    string closedDoorPath = Path.Combine(folder, "door_close.png");
                    string openDoorPath = Path.Combine(folder, "door_open.png");

                    _closedDoor = File.Exists(closedDoorPath) ? Image.FromFile(closedDoorPath) : CreateDefaultDoorImage(false);
                    _openDoor = File.Exists(openDoorPath) ? Image.FromFile(openDoorPath) : CreateDefaultDoorImage(true);

                    foreach (var zone in zones)
                    {
                        // === PICTUREBOX ===
                        var pictureBox = new PictureBox
                        {
                            Size = new Size(100, 100),
                            Location = new Point(x, y),
                            SizeMode = PictureBoxSizeMode.StretchImage,
                            BorderStyle = BorderStyle.FixedSingle,
                            Tag = zone.ZoneId,
                            Image = _closedDoor // ← Puerta cerrada por defecto
                        };

                        // === LABEL SUPERIOR (Nombre) ===
                        var nameLabel = new Label
                        {
                            Text = zone.ZoneName,
                            Location = new Point(0, 10),
                            Size = new Size(100, 20),
                            TextAlign = ContentAlignment.MiddleCenter,
                            ForeColor = Color.Black,
                            BackColor = Color.FromArgb(0, 0, 0, 180),
                            Font = new Font("Segoe UI", 11, FontStyle.Bold),
                            Parent = pictureBox
                        };

                        // === USER LABEL (opcional) ===
                        var userLabel = new Label
                        {
                            Name = "userLabel",
                            Text = "",
                            Location = new Point(0, 70),
                            Size = new Size(100, 25),
                            TextAlign = ContentAlignment.MiddleCenter,
                            ForeColor = Color.Yellow,
                            BackColor = Color.FromArgb(0, 0, 0, 150),
                            Visible = false,
                            Font = new Font("Arial", 9, FontStyle.Bold),
                            Parent = pictureBox
                        };

                        // === AGREGAR ===
                        this.Controls.Add(pictureBox);
                        pictureBox.Controls.Add(nameLabel);
                        pictureBox.Controls.Add(userLabel);
                        pictureBox.BringToFront();

                        _zonePanels[zone.ZoneId.ToString()] = pictureBox;

                        // === POSICIÓN SIGUIENTE ===
                        x += spacingX;
                        if (x > this.ClientSize.Width - 750)
                        {
                            x = 40;
                            y += spacingY;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar UI: " + ex.Message);
            }
        }

        private Image CreateDefaultDoorImage(bool open)
        {
            var bmp = new Bitmap(100, 100);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(open ? Color.Lime : Color.Gray))
                using (var pen = new Pen(Color.Black, 3))
                {
                    g.FillRectangle(brush, 20, 10, 60, 80);
                    g.DrawRectangle(pen, 20, 10, 60, 80);
                    if (!open) g.FillEllipse(Brushes.Black, 70, 50, 8, 8); // pomo
                }
            }
            return bmp;
        }

        private Image TintImage(Image original, Color tint)
        {
            var bmp = new Bitmap(original.Width, original.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                var matrix = new ColorMatrix(new float[][]
                {
            new float[] {1, 0, 0, 0, 0},
            new float[] {0, 1, 0, 0, 0},
            new float[] {0, 0, 1, 0, 0},
            new float[] {0, 0, 0, 0.7f, 0},
            new float[] {tint.R/255f, tint.G/255f, tint.B/255f, 0, 1}
                });
                var attributes = new ImageAttributes();
                attributes.SetColorMatrix(matrix);
                g.DrawImage(original, new Rectangle(0, 0, original.Width, original.Height),
                            0, 0, original.Width, original.Height, GraphicsUnit.Pixel, attributes);
            }
            return bmp;
        }

        private void StartMovementSimulation()
        {
            var interval = _random.Next(1, 5) * 1000;

            _movementTimer = new Timer { Interval = 2500 };
            _movementTimer.Tick += async (s, e) =>
            {
                using (var context = new NucleoAccessContext())
                {
                    var users = context.Users.Select(u => u.UserId).ToList();
                    if (!users.Any()) return;

                    // Elegir 1-5 operarios al azar para simular concurrencia
                    int count = _random.Next(1, 5);
                    var selectedUsers = users.OrderBy(x => _random.Next()).Take(count).ToList();

                    // LANZAR EN PARALELO
                    var tasks = selectedUsers.Select(userId => StartUserJourney(userId)).ToArray();
                    await Task.WhenAll(tasks);
                }
            };
            _movementTimer.Start();
        }

        private async Task<Task> StartUserJourney(string userId)
        {

            var errorMessage = "";
            bool success = true;

            using (var context = new NucleoAccessContext())
            {
                var userZoneAccessService = new UserZoneAccessService(
                    new UserZoneAccessRepository(context),
                    new UserRepository(context),
                    new ZoneRepository(context)
                );

                var accessLogService = new AccessLogService(
                    new AccessLogRepository(context),
                    new UserRepository(context),
                    new ZoneRepository(context)
                );

                var zoneService = new ZoneService(new ZoneRepository(context));

                // Generar acceso aleatorio
                var zones = zoneService.GetAllZones();

                var zone = zones[_random.Next(zones.Count)];

                // Verifico acceso
                bool hasAccess = userZoneAccessService.GetUserZoneAccessByUserId(userId)
                    .Any(uza => uza.ZoneId == zone.ZoneId && uza.AccessStartDate <= DateTime.Now &&
                        (uza.AccessEndDate == null || uza.AccessEndDate >= DateTime.Now));

                // Valido secuencia
                bool validateSequence = accessLogService.ValidateAccessSequence(userId, zone.ZoneId);

                if (userZoneAccessService.GetUserZoneAccessByUserId(userId)
                    .Any(uza => uza.AccessEndDate <= DateTime.Now))
                {
                    errorMessage = "Acceso Denegado: Credencial expirada (AccessEndDate vencido).";
                    success = false;
                }
                else if (!hasAccess)
                {
                    errorMessage = "Permiso Denegado: El usuario no cuenta con permisos para la zona.";
                    success = false;
                }
                else if (!validateSequence)
                {
                    errorMessage = "Secuencia Inválida: No se permite el paso desde zona a otra.";
                    success = false;
                    return Task.CompletedTask;
                }
                else
                {
                    errorMessage = "";
                }

                var log = new AccessLogs
                {
                    UserId = userId,
                    ZoneId = zone.ZoneId,
                    Timestamp = DateTime.Now,
                    Success = success,
                    ErrorMessage = errorMessage
                };
                accessLogService.CreateAccessLog(log);

                _ = UpdateDoors(zone.ZoneId, success, userId);

                CargarDatos();

                if (!success)
                {
                    MessageBox.Show($"Personal: {userId}, {errorMessage}", "Atención, permiso denegado.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                await Task.Delay(1000);
            }

            return Task.CompletedTask;
        }
        private async Task UpdateDoors(int zoneId, bool success, string userId)
        {
            PictureBox pictureBox = _zonePanels[zoneId.ToString()] as PictureBox;
            if (pictureBox == null) return;

            var userLabel = pictureBox.Controls.Find("userLabel", true).FirstOrDefault() as Label;

            if (success)
            {
                // === PUERTA ABIERTA ===
                var originalImage = pictureBox.Image;
                pictureBox.Image = _openDoor;

                // Mostrar usuario
                if (userLabel != null)
                {
                    userLabel.Text = userId;
                    userLabel.Visible = true;
                }

                await Task.Delay(500); // 1 segundo abierta

                // === VOLVER A CERRADA ===
                pictureBox.Image = _closedDoor;
                if (userLabel != null) userLabel.Visible = false;
            }
            else
            {
                // Acceso denegado: flash rojo
                var original = pictureBox.Image;
                pictureBox.Image = TintImage(original, Color.Red);
                if (userLabel != null)
                {
                    userLabel.Text = "DENEGADO";
                    userLabel.ForeColor = Color.Red;
                    userLabel.Visible = true;
                }
                await Task.Delay(500);
                pictureBox.Image = original;
                if (userLabel != null) userLabel.Visible = false;
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Detener el Timer principal
            if (_movementTimer != null)
            {
                _movementTimer.Stop(); // Desuscribir evento
                _movementTimer.Dispose();
            }
        }
        private void test_Load(object sender, EventArgs e)
        {

        }

    }
}
