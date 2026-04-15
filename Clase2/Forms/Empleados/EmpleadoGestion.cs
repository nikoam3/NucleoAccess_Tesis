using NucleoAccess;
using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using NucleoAccess.Forms.Empleados;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace Clase2
{
    public partial class EmpleadoGestion : Form
    {
        private int filaActual = 0; // Para rastrear el progreso de impresión

        public EmpleadoGestion()
        {
            InitializeComponent();
            // Configurar DataGridView
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "Matrícula" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FirstName", HeaderText = "Nombre" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LastName", HeaderText = "Apellido" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Role", HeaderText = "Tipo" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CardRfidId", HeaderText = "RFID ID" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CertificationExpiration", HeaderText = "Fecha Expiración", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "Activo" });
            dgvUsers.ReadOnly = true;
            // Cargar usuarios
            CargarUsuarios();
            CargarComboBox();
            dateTimePicker2.Value = DateTime.Now;
        }

        private void CargarComboBox()
        {
            try
            {
                cmbRole.Items.Clear();
                cmbRole.Items.AddRange(new[] { "Empleado", "Visita", "Contratista" });
                cmbRole.SelectedIndex = -1; // Por defecto: Empleado

                cmbCardRfid.Items.Clear();
                using (var context = new NucleoAccessContext())
                {
                    var cardRfidService = new CardRfidService(new CardRfidRepository(context));
                    var cardsRfid = cardRfidService.GetCardRfidsByUse();
                    for (int i = 0; i < cardsRfid.Count; i++)
                    {
                        cmbCardRfid.Items.Add(cardsRfid[i].CardRfidId);
                    }
                }
                cmbCardRfid.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox: {ex.Message}");
            }
        }

        private void CargarUsuarios()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var users = context.Users
                        .Select(u => new UsersDTO
                        {
                            UserId = u.UserId,
                            FirstName = u.FirstName,
                            LastName = u.LastName,
                            Role = u.Role,
                            CardRfidId = u.CardRfidId,
                            CertificationExpiration = context.CardRfids
                            .Where(c => c.CardRfidId == u.CardRfidId)
                            .Select(c => c.CertificationExpiration).FirstOrDefault(),
                            IsActive = u.IsActive
                        }).ToList();
                    dgvUsers.DataSource = users;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}");
            }
        }

        private void btnReporte_Click_1(object sender, EventArgs e)
        {
            try
            {
                // 1. Asignar el PrintDocument al PrintPreviewDialog
                printPreviewDialog1.Document = printDocument1;

                // 2. Mostrar la Vista Previa (Recomendado)
                if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                {
                    // Si el usuario acepta la vista previa, continuar con el PrintDialog
                    printDialog1.Document = printDocument1;

                    // 3. Mostrar el PrintDialog
                    if (printDialog1.ShowDialog() == DialogResult.OK)
                    {
                        // 4. Iniciar la impresión
                        printDocument1.Print();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al imprimir: {ex.Message}");
            }
        }

        private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un usuario para editar.");
                    return;
                }

                var userId = dgvUsers.SelectedRows[0].Cells[0].Value.ToString();

                EmpleadoModificar empleadoModificar = new EmpleadoModificar(userId);
                empleadoModificar.ShowDialog();

                CargarUsuarios(); // Refrescar lista

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir formulario de edición: {ex.Message}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un empleado para eliminar.");
                    return;
                }
                var userId = dgvUsers.SelectedRows[0].Cells[0].Value.ToString();
                if (MessageBox.Show($"¿Está seguro de que desea eliminar al empleado {userId}?", "Confirmar eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var context = new NucleoAccessContext())
                    {
                        var userService = new UserService(new UserRepository(context), new CardRfidRepository(context));
                        userService.DeleteUsers(userId);
                        MessageBox.Show("Usuario eliminado correctamente.");
                        CargarUsuarios(); // Refrescar lista
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar usuario: {ex.Message} {(ex.InnerException != null ? "\nDetalles: " + ex.InnerException.Message : "")}");
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var users = context.Users
                       .Select(u => new UsersDTO
                       {
                           UserId = u.UserId,
                           FirstName = u.FirstName,
                           LastName = u.LastName,
                           Role = u.Role,
                           CardRfidId = u.CardRfidId,
                           CertificationExpiration = context.CardRfids
                           .Where(c => c.CardRfidId == u.CardRfidId)
                           .Select(c => c.CertificationExpiration).FirstOrDefault(),
                           IsActive = u.IsActive
                       }).ToList();

                    if (txtUserId.TextLength > 0)
                        users = users.Where(u => u.UserId.ToLower() == txtUserId.Text.ToLower()).ToList();
                    if (txtFirstName.TextLength > 0)
                        users = users.Where(u => u.FirstName.ToLower() == txtFirstName.Text.ToLower()).ToList();
                    if (txtLastName.TextLength > 0)
                        users = users.Where(u => u.LastName.ToLower() == txtLastName.Text.ToLower()).ToList();
                    if (cmbCardRfid.SelectedIndex != -1)
                        users = users.Where(u => u.CardRfidId == cmbCardRfid.Text).ToList();
                    if (cmbRole.SelectedIndex != -1)
                        users = users.Where(u => u.Role == cmbRole.Text).ToList();
                    if (dateTimePicker2.Checked)
                        users = users.Where(u => u.CertificationExpiration <= dateTimePicker2.Value).ToList();
                    if (checkBox1.Checked)
                        users = users.Where(u => u.IsActive == checkBox1.Checked).ToList();

                    dgvUsers.DataSource = users;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar usuarios: {ex.Message}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtUserId.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            cmbRole.SelectedIndex = -1;
            cmbCardRfid.SelectedIndex = -1; ;
            dateTimePicker2.Checked = false;
            dateTimePicker2.Value = DateTime.Now;
            CargarUsuarios();
        }

        private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var usersWithCard = context.Users
                       .Select(u => new UsersDTO
                       {
                           UserId = u.UserId,
                           FirstName = u.FirstName,
                           LastName = u.LastName,
                           Role = u.Role,
                           CardRfidId = u.CardRfidId,
                           CertificationExpiration = context.CardRfids
                           .Where(c => c.CardRfidId == u.CardRfidId)
                           .Select(c => c.CertificationExpiration).FirstOrDefault(),
                           IsActive = u.IsActive
                       }).ToList();

                    // 3. --- CUERPO (DATOS CON PAGINACIÓN) ---
                    var users = (List<UsersDTO>)dgvUsers.DataSource ?? usersWithCard;

                    Graphics g = e.Graphics;
                    // --- Configuración de Fuentes y Estilos (Igual que en los Charts) ---
                    Font fuenteTitulo = new Font("Arial", 18, FontStyle.Bold);
                    Font fuenteCabeceraTabla = new Font("Arial", 10, FontStyle.Bold);
                    Font fuenteCuerpo = new Font("Arial", 9, FontStyle.Regular);
                    Font fuenteFooter = new Font("Arial", 8, FontStyle.Italic);
                    Pen penLinea = new Pen(Color.Black, 1f);

                    int x = e.MarginBounds.Left;
                    int y = e.MarginBounds.Top;
                    int ancho = e.MarginBounds.Width;
                    int altoMax = e.MarginBounds.Bottom;

                    // 1. --- ENCABEZADO (Mismo diseño que Charts) ---
                    g.DrawString("SISTEMA DE GESTIÓN DE ACCESOS - NUCLEOACCESS", fuenteCabeceraTabla, Brushes.DarkBlue, x, y);
                    g.DrawString("Reporte de Personal", fuenteCuerpo, Brushes.Black, x, y + 20);
                    g.DrawLine(penLinea, x, y + 40, e.MarginBounds.Right, y + 40);

                    y += 60;
                    g.DrawString("HISTORIAL DETALLADO DEL PERSONAL", fuenteTitulo, Brushes.Black, x, y);
                    y += 40;

                    // 2. --- ENCABEZADOS DE TABLA ---
                    // Definimos anchos de columna fijos para que todo quede alineado
                    int[] anchos = { 40, 80, 80, 80, 130, 80, 80 };
                    string[] titulos = { "ID", "Nombre", "Apellido", "Rol", "CardIDRFID", "Fecha Exp", "Activo" };

                    int tempX = x;
                    for (int i = 0; i < titulos.Length; i++)
                    {
                        g.DrawString(titulos[i], fuenteCabeceraTabla, Brushes.Black, tempX, y);
                        tempX += anchos[i];
                    }

                    y += 20;
                    g.DrawLine(penLinea, x, y, e.MarginBounds.Right, y);
                    y += 10;

                    while (filaActual < users.Count)
                    {
                        var user = users[filaActual];
                        tempX = x;

                        // Dibujar cada celda
                        g.DrawString(user.UserId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[0];
                        g.DrawString(user.FirstName.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[1];
                        g.DrawString(user.LastName.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[2];
                        g.DrawString(TruncarTexto(user.Role.ToString(), 15), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[3];
                        g.DrawString(user.CardRfidId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[4];
                        g.DrawString(user.CertificationExpiration?.ToString("dd/MM/yyyy") ?? "N/A", fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[5];
                        g.DrawString(user.IsActive ? "Si" : "No", fuenteCuerpo, Brushes.Black, tempX, y);

                        y += 20;
                        filaActual++;

                        // ¿Nos quedamos sin espacio en esta página? (Dejamos margen para el footer)
                        if (y + 50 > altoMax)
                        {
                            e.HasMorePages = true; // Indica que hay otra página
                            DibujarFooter(g, e);   // Dibujamos el footer antes de irnos
                            return;                // Sale del método y vuelve a entrar para la prox. página
                        }
                    }

                    // Si llegamos aquí, terminamos de imprimir todos los datos
                    e.HasMorePages = false;
                    DibujarFooter(g, e);
                    filaActual = 0; // IMPORTANTE: Reiniciar para la próxima vez que el usuario imprima
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en impresión: {ex.Message}");
            }
        }

        // Función auxiliar para el Footer (Para no repetir código)
        private void DibujarFooter(Graphics g, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font fuenteFooter = new Font("Arial", 8, FontStyle.Italic);
            int x = e.MarginBounds.Left;
            int yFooter = e.MarginBounds.Bottom + 10;
            int margenDerecho = e.MarginBounds.Right;

            g.DrawLine(Pens.Black, x, yFooter, margenDerecho, yFooter);

            string infoUsuario = $"Generado por Matrícula: {UserLoginDTO.Matricula}";
            g.DrawString(infoUsuario, fuenteFooter, Brushes.Black, x, yFooter + 5);

            string fecha = $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}";
            float anchoFecha = g.MeasureString(fecha, fuenteFooter).Width;
            g.DrawString(fecha, fuenteFooter, Brushes.Black, margenDerecho - anchoFecha, yFooter + 5);

            string confidencial = "CONFIDENCIAL - USO INTERNO";
            float anchoConf = g.MeasureString(confidencial, fuenteFooter).Width;
            g.DrawString(confidencial, fuenteFooter, Brushes.Gray, (e.PageBounds.Width / 2) - (anchoConf / 2), yFooter + 15);

        }

        // Función para que el texto no se amontone si es muy largo
        private string TruncarTexto(string texto, int largo)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            return texto.Length <= largo ? texto : texto.Substring(0, largo - 3) + "...";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un usuario para editar.");
                    return;
                }

                var userId = dgvUsers.SelectedRows[0].Cells[0].Value.ToString();

                EmpleadoTarjetaRFID empleadoTarjetaRFID = new EmpleadoTarjetaRFID(userId);
                empleadoTarjetaRFID.ShowDialog();

                CargarUsuarios(); // Refrescar lista

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir formulario de edición: {ex.Message}");
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void EmpleadoGestion_Load(object sender, EventArgs e)
        {

        }
    }
}

