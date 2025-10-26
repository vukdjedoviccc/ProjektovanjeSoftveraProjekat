using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Client;
using Common.Communication;
using Common.Domain;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class FindClientsController
    {
        private UCFindClients uCFindClients;
        public FindClientsController(UCFindClients uCFindClients)
        {
            this.uCFindClients = uCFindClients;
        }

        internal void FindClients()
        {
            CleanData();
            uCFindClients.DgvClients.DataSource = null;
            try
            {
                Klijent client = new Klijent
                {
                    FindCondition = $"WHERE LOWER(NazivKlijenta) LIKE '%{uCFindClients.TxtClientNameSearch.Text.ToLower()}%'"
                };
                BindingList<Klijent> clients = new BindingList<Klijent>(Communication.Instance.SendRequestGetResult<List<Klijent>>(Operation.FindClients, client));
                if (clients.Count == 0)
                {
                    MessageBox.Show("Sistem ne može da nađe klijente po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    uCFindClients.DgvClients.DataSource = null;
                    return;
                }
                uCFindClients.DgvClients.DataSource = clients;
                MessageBox.Show("Sistem je našao klijente po zadatoj vrednosti!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da nađe klijente po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        private void CleanData()
        {
            uCFindClients.TxtPIB.Clear();
            uCFindClients.TxtClientName.Clear();
            uCFindClients.TxtEmail.Clear();
            uCFindClients.TxtPhoneNumber.Clear();
        }

        internal void LoadClient()
        {
            if (uCFindClients.DgvClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sistem ne može da učita klijenta! Niste odabrali nijednog klijenta! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Klijent client = (Klijent)uCFindClients.DgvClients.SelectedRows[0].DataBoundItem;
                client.FindCondition = $"where KlijentID = {client.KlijentID}";
                client = Communication.Instance.SendRequestGetResult<Klijent>(Operation.LoadClient, client);
                uCFindClients.TxtPIB.Text = client.PIB;
                uCFindClients.TxtClientName.Text = client.NazivKlijenta;
                uCFindClients.TxtEmail.Text = client.Email;
                uCFindClients.TxtPhoneNumber.Text = client.BrojTelefona;
                MessageBox.Show("Sistem je učitao klijenta!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da učita klijenta!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }
    }
}
