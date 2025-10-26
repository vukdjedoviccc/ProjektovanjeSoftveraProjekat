using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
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
    public class EditComputerController
    {
        private UCEditComputer uCEditComputer;
        public Racunar SelectedComputer { get; set; }

        public EditComputerController(UCEditComputer uCEditComputer)
        {
            this.uCEditComputer = uCEditComputer;
        }

        internal void EditComputer()
        {
            try
            {
                if (uCEditComputer.TxtComputerPrice.Text.Contains(',') && CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator == ".")
                {
                    SelectedComputer.Cena = Convert.ToDouble(uCEditComputer.TxtComputerPrice.Text.Replace(',', '.'));
                }
                else if (uCEditComputer.TxtComputerPrice.Text.Contains('.') && CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator == ",")
                {
                    SelectedComputer.Cena = Convert.ToDouble(uCEditComputer.TxtComputerPrice.Text.Replace('.', ','));
                }
                else
                {
                    SelectedComputer.Cena = Convert.ToDouble(uCEditComputer.TxtComputerPrice.Text);
                }
                ComputerValidator validationRules = new ComputerValidator();
                ValidationResult validationResult = validationRules.Validate(SelectedComputer);
                if (!validationResult.IsValid)
                {
                    MessageBox.Show("Sistem ne može da doda računar! " + validationResult.Errors[0].ErrorMessage, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Communication.Instance.SendRequestNoResult(Operation.EditComputer, SelectedComputer);
                MessageBox.Show("Sistem je izmenio računar!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CleanData();
            }
            catch (FormatException)
            {
                MessageBox.Show("Sistem ne može da izmeni računar! Niste uneli cenu računara! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da izmeni računar", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }

        }

        private void CleanData()
        {
            uCEditComputer.DgvComputers.DataSource = null;
            uCEditComputer.TxtComputerPrice.Clear();
            uCEditComputer.TxtComputerName.Clear();
            uCEditComputer.TxtComputerMark.Clear();
            uCEditComputer.TxtComputerDescription.Clear();
            uCEditComputer.CbComputerMark.SelectedIndex = 0;
        }

        internal void FindComputers()
        {
            if (uCEditComputer.CbComputerMark.SelectedIndex == -1)
            {
                MessageBox.Show("Sistem ne može da pronađe računare! Niste lepo odabrali marku računara! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = new Racunar
                {
                    FindCondition = $"WHERE MarkaRacunara =  '{uCEditComputer.CbComputerMark.SelectedItem.ToString()}'"
                };
                BindingList<Racunar> computers = new BindingList<Racunar>(Communication.Instance.SendRequestGetResult<List<Racunar>>(Operation.FindComputers, computer));
                if (computers.Count == 0)
                {
                    MessageBox.Show("Sistem ne može da nađe računare po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                uCEditComputer.DgvComputers.DataSource = computers;
                MessageBox.Show("Sistem je našao računare po zadatoj vrednosti!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da nađe računare po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        internal void Init()
        {
            uCEditComputer.CbComputerMark.DataSource = Enum.GetValues(typeof(MarkaRacunara));
            uCEditComputer.BtnEditComputer.Enabled = false;
        }

        internal void LoadComputer()
        {
            if (uCEditComputer.DgvComputers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sistem ne može da učita računar! Niste odabrali nijedan računar! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = (Racunar)uCEditComputer.DgvComputers.SelectedRows[0].DataBoundItem;
                computer.FindCondition = $"WHERE RacunarID = {computer.RacunarID}";
                computer = Communication.Instance.SendRequestGetResult<Racunar>(Operation.LoadComputer, computer);
                uCEditComputer.TxtComputerMark.Text = computer.MarkaRacunara.ToString();
                uCEditComputer.TxtComputerName.Text = computer.NazivRacunara;
                uCEditComputer.TxtComputerDescription.Text = computer.Opis;
                uCEditComputer.TxtComputerPrice.Text = computer.Cena.ToString();
                MessageBox.Show("Sistem je učitao računar!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SelectedComputer = computer;
                uCEditComputer.BtnEditComputer.Enabled = true;
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da učita računar!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }
    }
}
