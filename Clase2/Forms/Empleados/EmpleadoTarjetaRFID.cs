using NucleoAccess.Data;
using NucleoAccess.Data.Repository;
using NucleoAccess.Data.Service;
using System;
using System.Windows.Forms;

namespace NucleoAccess.Forms.Empleados
{
    public partial class EmpleadoTarjetaRFID : Form
    {
        private readonly string userId;
        public EmpleadoTarjetaRFID(string UserId)
        {
            InitializeComponent();
            userId = UserId;
            CargarComboBox();
            CargarUsuario();
            dateTimePicker2.Value = DateTime.Now;
        }

        private void CargarComboBox()
        {
            try
            {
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

        private void CargarUsuario()
        {
            try
            {
                using (var context = new NucleoAccessContext())
                {
                    var service = new UserService(new UserRepository(context), new CardRfidRepository(context));
                    var user = service.GetById(userId);
                    var cardRfidService = new CardRfidService(new CardRfidRepository(context));
                    var cardRfid = cardRfidService.GetById(user.CardRfidId);

                    if (user == null)
                    {
                        MessageBox.Show("Usuario no encontrado.");
                        this.Close();
                        return;
                    }

                    txtUserId.Text = user.UserId;

                    if (cardRfid.CertificationExpiration.HasValue)
                    {
                        dateTimePicker2.Value = cardRfid.CertificationExpiration.Value;
                        dateTimePicker2.Checked = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuario: {ex.Message}");
                this.Close();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {

                if (MessageBox.Show($"¿Desea modificar la tarjeta RFID a {txtUserId.Text}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var context = new NucleoAccessContext())
                    {
                        var cardRfidService = new CardRfidService(new CardRfidRepository(context));
                        var service = new UserService(new UserRepository(context), new CardRfidRepository(context));
                        var user = service.GetById(userId);
                        var cardRfidOld = cardRfidService.GetById(user.CardRfidId);
                        cardRfidOld.InUse = false;
                        cardRfidService.UpdateCardRfid(cardRfidOld);

                        var cardRfidNew = cardRfidService.GetById(cmbCardRfid.Text);
                        cardRfidNew.InUse = true;
                        cardRfidNew.CertificationExpiration = dateTimePicker2.Value;
                        cardRfidService.UpdateCardRfid(cardRfidNew);

                        user.CardRfidId = cmbCardRfid.Text;
                        service.UpdateUsers(user);

                        MessageBox.Show("Empleado modificado correctamente.");
                        this.Close(); // Cerrar tras agregar
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar usuario: {ex.Message}");
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
