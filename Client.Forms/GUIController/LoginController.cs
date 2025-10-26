using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.Validators;
using Common.Communication;
using Common.Domain;
using FluentValidation.Results;
using System.Net.Sockets;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class LoginController
    {
        internal void Login(FrmLogin frmLogin)
        {
            LoginValidator validationRules = new LoginValidator();
            ValidationResult validationResult = validationRules.Validate(frmLogin);
            if (!validationResult.IsValid)
            {
                MessageBox.Show(validationResult.Errors[0].ErrorMessage, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string username = frmLogin.TxtUsername.Text;
            string password = frmLogin.TxtPassword.Text;
            frmLogin.DialogResult = DialogResult.OK;
            try
            {
                Zaposleni zaposleni = new Zaposleni
                {
                    Username = username,
                    Password = password
                };
                Communication.Instance.Connect();
                zaposleni = Communication.Instance.SendRequestGetResult<Zaposleni>(Operation.FindEmployee, zaposleni);
                if (zaposleni == null)
                {
                    frmLogin.DialogResult = DialogResult.Cancel;
                }
                else
                {
                    MessageBox.Show($"Uspešno ste se prijavili na sistem", "Dobrodošli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmLogin.DialogResult = DialogResult.OK;
                    Session.SessionData.Instance.Zaposleni = zaposleni;
                }
            }
            catch (SocketException)
            {
                throw new ServerCommunicationException();
            }
            catch (SystemOperationException ex)
            {
                throw new SystemOperationException(ex.Message);
            }
        }
    }
}
