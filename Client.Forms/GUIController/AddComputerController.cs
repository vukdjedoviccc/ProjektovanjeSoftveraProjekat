using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Component;
using Client.Forms.UserControls.Computer;
using Client.Forms.Validators;
using Common.Communication;
using Common.Domain;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class AddComputerController
    {
        private UCAddComputer uCAddComputer;
        private List<Komponenta> components = new List<Komponenta>();

        public AddComputerController(UCAddComputer uCAddComputer)
        {
            this.uCAddComputer = uCAddComputer;
           
        }

        internal void AddComponent()
        {
            if(uCAddComputer.DgvComponents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sistem ne može da doda komponentu! Niste odabrali nijednu komponentu! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Komponenta component = (Komponenta)uCAddComputer.DgvComponents.SelectedRows[0].DataBoundItem;
            if(components.Any(c => c.VrstaKomponente == component.VrstaKomponente))
            {
                MessageBox.Show("Sistem ne može da doda komponentu! Već ste dodali ovu vrstu komponente! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            components.Add(component);
            MessageBox.Show("Komponenta je dodata!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (components.Count == uCAddComputer.CbComponentType.Items.Count)
            {
                
                uCAddComputer.BtnAddComputer.Enabled = true;
            }
        }

        internal void AddComputer()
        {
            if (uCAddComputer.CbComputerMark.SelectedIndex == -1)
            {
                MessageBox.Show("Sistem ne može da kreira računar! Niste lepo odabrali marku računara! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = new Racunar
                {
                    NazivRacunara = uCAddComputer.TxtComputerName.Text,
                    MarkaRacunara = (MarkaRacunara)uCAddComputer.CbComputerMark.SelectedItem,
                    Opis = uCAddComputer.TxtComputerDescription.Text,
                    Komponente = components
                };
                if (uCAddComputer.TxtComputerPrice.Text.Contains(',') && CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator == ".")
                {
                    computer.Cena = Convert.ToDouble(uCAddComputer.TxtComputerPrice.Text.Replace(',', '.'));
                }
                else if (uCAddComputer.TxtComputerPrice.Text.Contains('.') && CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator == ",")
                {
                    computer.Cena = Convert.ToDouble(uCAddComputer.TxtComputerPrice.Text.Replace('.', ','));
                }
                else
                {
                    computer.Cena = Convert.ToDouble(uCAddComputer.TxtComputerPrice.Text);
                }
                ComputerValidator validationRules = new ComputerValidator();
                ValidationResult validationResult = validationRules.Validate(computer);
                if (!validationResult.IsValid)
                {
                    MessageBox.Show("Sistem ne može da doda računar! " + validationResult.Errors[0].ErrorMessage, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Communication.Instance.SendRequestNoResult(Operation.AddComputer, computer);
                MessageBox.Show("Sistem je kreirao računar!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearData();

            }
            catch (FormatException)
            {
                MessageBox.Show("Sistem ne može da kreira računar! Niste uneli cenu računara! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da kreira računar!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        private void ClearData()
        {
            uCAddComputer.TxtComputerName.Clear();
            uCAddComputer.TxtComputerDescription.Clear();
            uCAddComputer.TxtComputerPrice.Clear();
            uCAddComputer.CbComputerMark.SelectedIndex = 0;
            uCAddComputer.DgvComponents.DataSource = null;
            components = new List<Komponenta>();
            uCAddComputer.CbComponentType.SelectedIndex = 0;
        }

        internal void FindComponents()
        {
            if (uCAddComputer.CbComponentType.SelectedIndex == -1)
            {
                MessageBox.Show("Sistem ne može da pronađe komponente! Niste lepo odabrali tip komponente! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Komponenta component = new Komponenta
                {
                    FindCondition = $"WHERE VrstaKomponente = '{uCAddComputer.CbComponentType.SelectedItem.ToString()}'"
                };
                BindingList<Komponenta> components = new BindingList<Komponenta>(Communication.Instance.SendRequestGetResult<List<Komponenta>>(Operation.FindComponents, component));
                if (components.Count == 0)
                {
                    MessageBox.Show("Sistem ne može da nađe komponente po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    uCAddComputer.DgvComponents.DataSource = null;
                    return;
                }
                uCAddComputer.DgvComponents.DataSource = components;
                MessageBox.Show("Sistem je našao komponente po zadatoj vrednosti!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da nađe komponente po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        internal void Init()
        {
            uCAddComputer.CbComputerMark.DataSource = Enum.GetValues(typeof(MarkaRacunara));
            uCAddComputer.CbComponentType.DataSource = Enum.GetValues(typeof(VrstaKomponente));
            uCAddComputer.BtnAddComputer.Enabled = false;
        }
    }
}
