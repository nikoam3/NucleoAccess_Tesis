using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Control_de_Acceso
{
    public partial class GestionAccesos : Form
    {
        private int filaActual = 0; // Para rastrear el progreso de impresión

        public GestionAccesos()
        {
            InitializeComponent();
            dgvAccesos.AutoGenerateColumns = false;
            dgvAccesos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "Matrícula" });
            dgvAccesos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ZoneId", HeaderText = "ID Zona" });
            dgvAccesos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AccessStartDate", HeaderText = "Fecha Expedido" });
            dgvAccesos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AccessEndDate", HeaderText = "Fecha Expiración" });
            dgvAccesos.ReadOnly = true;
            CargarAccessos();
            CargarCombobox();
            CargarCheckList();
        }


        private void CargarCheckList()
        {
            try
            {
                clbZonas.Items.Clear();
                var context = new NucleoAccessContext();
                var service = new ZoneService(new ZoneRepository(context));
                var zones = service.GetAllZonesForComboBox();
                clbZonas.DataSource = zones;
                clbZonas.DisplayMember = "Value";
                clbZonas.ValueMember = "Key";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar CheckList: {ex.Message}");
            }
        }

        private void CargarCombobox()
        {
            try
            {
                cmbEmpleado.Items.Clear();
                cmbZona.Items.Clear();

                var context = new NucleoAccessContext();
                var empleadoService = new UserService(new UserRepository(context), new CardRfidRepository(context));
                var zonaService = new ZoneService(new ZoneRepository(context));

                cmbEmpleado.DataSource = empleadoService.GetEmployeesForComboBox();
                cmbEmpleado.DisplayMember = "Value"; // Muestra "E001 - Juan Perez"
                cmbEmpleado.ValueMember = "Key"; // Almacena "E001"
                cmbEmpleado.SelectedIndex = -1; // Sin selección inicial

                cmbZona.DataSource = zonaService.GetAllZonesForComboBox();
                cmbZona.DisplayMember = "Value";
                cmbZona.ValueMember = "Key";
                cmbZona.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox: {ex.Message}");
            }
        }

        private void CargarAccessos()
        {
            try
            {
                var context = new NucleoAccessContext();
                var service = new UserZoneAccessService(new UserZoneAccessRepository(context), new UserRepository(context), new ZoneRepository(context));
                dgvAccesos.DataSource = service.GetAllUserZoneAccess();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar accesos: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new UserService(new UserRepository(context), new CardRfidRepository(context));

                    var user = service.GetById(txtMatricula.Text);
                    if (user == null)
                    {
                        MessageBox.Show("Matrícula no encontrada.");
                        return;
                    }

                    txtNombre.Text = user.FirstName;
                    txtApellido.Text = user.LastName;
                    txtTipo.Text = user.Role;
                    btnLimpiar.Enabled = true;
                    btnAgregar.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void txtMatricula_TextChanged(object sender, EventArgs e)
        {
            btnBuscar.Enabled = !string.IsNullOrWhiteSpace(txtMatricula.Text);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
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
                        string userId = txtMatricula.Text; // Ejemplo, obtén el UserId seleccionado

                        foreach (var zoneId in selectedZoneIds)
                        {
                            var userZoneAccess = new UsersZonesAccess
                            {
                                UserId = userId,
                                ZoneId = zoneId,
                                AccessStartDate = DateTime.Now,
                                AccessEndDate = dtpFechaFin.Value
                            };
                            accessService.CreateUserZoneAccess(userZoneAccess); // Ajusta según tu método
                        }
                        MessageBox.Show("Accesos agregados correctamente.");
                        Limpiar();
                        CargarAccessos();
                    }
                }
                else
                {
                    MessageBox.Show("No se seleccionó ningún acceso.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar accesos: {ex.Message}");
                return;
            }
        }
        private void Limpiar()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtTipo.Text = "";
            txtMatricula.Text = "";
            btnLimpiar.Enabled = false;
            btnBuscar.Enabled = false;
            btnAgregar.Enabled = false;
            clbZonas.ClearSelected();
            cmbEmpleado.SelectedIndex = -1;
            cmbZona.SelectedIndex = -1;
            CargarAccessos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAccesos.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un acceso para eliminar.");
                    return;
                }

                var ZoneId = dgvAccesos.SelectedRows[0].Cells[1].Value.ToString();
                var ZoneIdInt = int.Parse(ZoneId);
                var UserId = dgvAccesos.SelectedRows[0].Cells[0].Value.ToString();

                if (MessageBox.Show($"¿Está seguro de que desea eliminar el acceso de {UserId} con la zona {ZoneId}?", "Confirmar eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var context = new NucleoAccessContext())
                    {
                        var accessService = new UserZoneAccessService(new UserZoneAccessRepository(context), new UserRepository(context), new ZoneRepository(context));
                        accessService.DeleteUserZoneAccess(UserId, ZoneIdInt);
                        MessageBox.Show("Acceso eliminado correctamente.");
                        Limpiar();
                        CargarAccessos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar zona: {ex.Message}");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAccesos.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un acceso para modificar.");
                    return;
                }
                var ZoneId = dgvAccesos.SelectedRows[0].Cells[1].Value.ToString();
                var ZoneIdInt = int.Parse(ZoneId);
                var UserId = dgvAccesos.SelectedRows[0].Cells[0].Value.ToString();
                ModificarAccesos modificarAcceso = new ModificarAccesos(ZoneIdInt, UserId);
                modificarAcceso.FormClosed += (s, args) => CargarAccessos(); // Recargar zonas al cerrar el formulario
                modificarAcceso.Show();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar zona: {ex.Message}");
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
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

        private void cmbEmpleado_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (var context = new NucleoAccessContext())
            {
                var accessService = new UserZoneAccessService(new UserZoneAccessRepository(context), new UserRepository(context), new ZoneRepository(context));
                var accessZones = accessService.GetAllUserZoneAccess();

                if (cmbEmpleado.SelectedIndex >= 0)
                    accessZones = accessZones.Where(u => u.UserId == cmbEmpleado.SelectedValue.ToString()).ToList();
                dgvAccesos.DataSource = accessZones;
            }

        }

        private void cmbZona_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (var context = new NucleoAccessContext())
            {
                var accessService = new UserZoneAccessService(new UserZoneAccessRepository(context), new UserRepository(context), new ZoneRepository(context));
                var accessZones = accessService.GetAllUserZoneAccess();

                if (cmbZona.SelectedIndex >= 0)
                    accessZones = accessZones.Where(u => u.ZoneId == (cmbZona.SelectedIndex + 1)).ToList();
                dgvAccesos.DataSource = accessZones;

            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CargarAccessos();
            cmbEmpleado.SelectedIndex = -1;
            cmbZona.SelectedIndex = -1;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var accessService = new UserZoneAccessService(new UserZoneAccessRepository(context), new UserRepository(context), new ZoneRepository(context));

                    var accessZones = (List<UsersZonesAccess>)dgvAccesos.DataSource ?? accessService.GetAllUserZoneAccess();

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
                    g.DrawString("Reporte de Accesos Personal/Zona", fuenteCuerpo, Brushes.Black, x, y + 20);
                    g.DrawLine(penLinea, x, y + 40, e.MarginBounds.Right, y + 40);

                    y += 60;
                    g.DrawString("HISTORIAL DETALLADO DEL ACCESOS PERSONAL/ZONA", fuenteTitulo, Brushes.Black, x, y);
                    y += 40;

                    // 2. --- ENCABEZADOS DE TABLA ---
                    // Definimos anchos de columna fijos para que todo quede alineado
                    int[] anchos = { 80, 80, 130, 130 };
                    string[] titulos = { "Matrícula", "ZonaID", "Fecha Expedido", "Fecha Expiración" };

                    int tempX = x;
                    for (int i = 0; i < titulos.Length; i++)
                    {
                        g.DrawString(titulos[i], fuenteCabeceraTabla, Brushes.Black, tempX, y);
                        tempX += anchos[i];
                    }

                    y += 20;
                    g.DrawLine(penLinea, x, y, e.MarginBounds.Right, y);
                    y += 10;

                    while (filaActual < accessZones.Count)
                    {
                        var accessZone = accessZones[filaActual];
                        tempX = x;

                        // Dibujar cada celda
                        g.DrawString(accessZone.UserId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[0];
                        g.DrawString(accessZone.ZoneId.ToString(), fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[1];
                        g.DrawString(accessZone.AccessStartDate.ToString("dd/MM/yyyy") ?? "N/A", fuenteCuerpo, Brushes.Black, tempX, y);
                        tempX += anchos[2];
                        g.DrawString(accessZone.AccessEndDate?.ToString("dd/MM/yyyy") ?? "N/A", fuenteCuerpo, Brushes.Black, tempX, y);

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

        private void GestionAccesos_Load(object sender, EventArgs e)
        {

        }
    }
}
