using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Component;
using Client.Forms.Validators;
using Common.Communication;
using Common.Domain;
using FluentValidation.Results;
using System;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class AddComponentController
    {
        private UCAddComponent uCAddComponent;

        public AddComponentController(UCAddComponent uCAddComponent)
        {
            this.uCAddComponent = uCAddComponent;
            
        }

        public void Init()
        {
            uCAddComponent.CbComponentType.DataSource = Enum.GetValues(typeof(VrstaKomponente));
        }

        internal void AddComponent()
        {
            if(uCAddComponent.CbComponentType.SelectedIndex == -1)
            {
                MessageBox.Show("Sistem ne može da kreira komponentu! Niste lepo odabrali tip komponente! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Komponenta component = new Komponenta
                {
                    VrstaKomponente = (VrstaKomponente)uCAddComponent.CbComponentType.SelectedItem,
                    Opis = uCAddComponent.RtbDescription.Text
                };
                ComponentValidator validationRules = new ComponentValidator();
                ValidationResult validationResult = validationRules.Validate(component);
                if (!validationResult.IsValid)
                {
                    MessageBox.Show("Sistem ne može da doda komponentu! " + validationResult.Errors[0].ErrorMessage, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Communication.Instance.SendRequestNoResult(Operation.AddComponent, component);
                MessageBox.Show("Sistem je kreirao komponentu!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearData();
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da kreira komponentu!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        private void ClearData()
        {
            uCAddComponent.CbComponentType.SelectedIndex = 0;
            uCAddComponent.RtbDescription.Clear();
            
        }
    }
}
