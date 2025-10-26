using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Client;
using Client.Forms.Validators;
using Common.Communication;
using Common.Domain;
using FluentValidation.Results;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class EditClientController
    {
        private UCEditClient uCEditClient;
        public Klijent SelectedClient { get; set; }

        public EditClientController(UCEditClient uCEditClient)
        {
            this.uCEditClient = uCEditClient;

        }

        internal void FindClients()
        {
            try
            {
                Klijent client = new Klijent
                {
                    FindCondition = $"where lower(NazivKlijenta) like '%{uCEditClient.TxtClientNameSearch.Text.ToLower()}%'"
                };
                BindingList<Klijent> clients = new BindingList<Klijent>(Communication.Instance.SendRequestGetResult<List<Klijent>>(Operation.FindClients, client));
                if (clients.Count == 0)
                {
                    MessageBox.Show("Sistem ne može da nađe klijente po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    uCEditClient.DgvClients.DataSource = null;
                    return;
                }
                uCEditClient.DgvClients.DataSource = clients;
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
            uCEditClient.TxtClientNameSearch.Clear();
            uCEditClient.DgvClients.DataSource = null;
            uCEditClient.TxtPIB.Clear();
            uCEditClient.TxtClientName.Clear();
            uCEditClient.TxtEmail.Clear();
            uCEditClient.TxtPhoneNumber.Clear();
        }

        internal void LoadClient()
        {
            if (uCEditClient.DgvClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sistem ne može da učita klijenta! Niste odabrali nijednog klijenta! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Klijent client = (Klijent)uCEditClient.DgvClients.SelectedRows[0].DataBoundItem;
                client.FindCondition = $"where KlijentID = {client.KlijentID}";
                client = Communication.Instance.SendRequestGetResult<Klijent>(Operation.LoadClient, client);
                uCEditClient.TxtPIB.Text = client.PIB;
                uCEditClient.TxtClientName.Text = client.NazivKlijenta;
                uCEditClient.TxtEmail.Text = client.Email;
                uCEditClient.TxtPhoneNumber.Text = client.BrojTelefona;
                MessageBox.Show("Sistem je učitao klijenta!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SelectedClient = client;
                uCEditClient.BtnEditClient.Enabled = true;
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da učita klijenta!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        internal void EditClient()
        {
            try
            {
                Klijent client = new Klijent
                {
                    KlijentID = SelectedClient.KlijentID,
                    PIB = uCEditClient.TxtPIB.Text,
                    NazivKlijenta = uCEditClient.TxtClientName.Text,
                    Email = uCEditClient.TxtEmail.Text,
                    BrojTelefona = uCEditClient.TxtPhoneNumber.Text
                };
                ClientValidator validationRules = new ClientValidator();
                ValidationResult validationResult = validationRules.Validate(client);
                if (!validationResult.IsValid)
                {
                    MessageBox.Show("Sistem ne može da doda klijenta! " + validationResult.Errors[0].ErrorMessage, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Communication.Instance.SendRequestNoResult(Operation.EditClient, client);
                MessageBox.Show("Sistem je izmenio klijenta!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CleanData();
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da izmeni klijenta", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        internal void Init()
        {
            uCEditClient.BtnEditClient.Enabled = false;
        }
    }
}
