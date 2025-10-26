using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Client;
using Client.Forms.Validators;
using Common.Communication;
using Common.Domain;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class AddClientController
    {
        private UCAddClient uCAddClient;

        public AddClientController(UCAddClient uCAddClient)
        {
            this.uCAddClient = uCAddClient;
        }

        internal void AddClient()
        {
            try
            {
                Klijent client = new Klijent
                {
                    PIB = uCAddClient.TxtPIB.Text,
                    NazivKlijenta = uCAddClient.TxtClientName.Text,
                    Email = uCAddClient.TxtEmail.Text,
                    BrojTelefona = uCAddClient.TxtPhoneNumber.Text
                };
                ClientValidator validationRules = new ClientValidator();
                ValidationResult validationResult = validationRules.Validate(client);
                if(!validationResult.IsValid)
                {
                    MessageBox.Show("Sistem ne može da doda klijenta! " + validationResult.Errors[0].ErrorMessage, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Communication.Instance.SendRequestNoResult(Operation.AddClient, client);
                MessageBox.Show("Sistem je kreirao klijenta!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearData();
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da kreira klijenta!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        private void ClearData()
        {
            uCAddClient.TxtPIB.Clear();
            uCAddClient.TxtClientName.Clear();
            uCAddClient.TxtEmail.Clear();
            uCAddClient.TxtPhoneNumber.Clear();
        }
    }
}
