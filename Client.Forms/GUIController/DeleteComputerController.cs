using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Computer;
using Common.Communication;
using Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class DeleteComputerController
    {
        private UCDeleteComputer uCDeleteComputer;
        public Racunar SelectedComputer { get; set; }

        public DeleteComputerController(UCDeleteComputer uCDeleteComputer)
        {
            this.uCDeleteComputer = uCDeleteComputer;
        }

        internal void DeleteComputer()
        {
            string result = "";
            try
            {
                DialogResult dialogResult = MessageBox.Show("Da li želite da obrišete ovaj računar?", "Obaveštenje", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (dialogResult == DialogResult.Yes)
                {
                    result = Communication.Instance.SendRequestGetResult<string>(Operation.DeleteComputer, SelectedComputer);
                }
                else if (dialogResult == DialogResult.No)
                {
                    return;
                }
                if (result == "Uspesno brisanje")
                {
                    MessageBox.Show("Sistem je obrisao računar!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Sistem ne može da obriše računar! Računar se nalazi na nekoj od stavki računa!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CleanData();
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da obriše računar", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        internal void FindComputers()
        {
            if (uCDeleteComputer.CbComputerMark.SelectedIndex == -1)
            {
                MessageBox.Show("Sistem ne može da pronađe računare! Niste lepo odabrali marku računara! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = new Racunar
                {
                    FindCondition = $"WHERE MarkaRacunara =  '{uCDeleteComputer.CbComputerMark.SelectedItem.ToString()}'"
                };
                BindingList<Racunar> computers = new BindingList<Racunar>(Communication.Instance.SendRequestGetResult<List<Racunar>>(Operation.FindComputers, computer));
                if (computers.Count == 0)
                {
                    MessageBox.Show("Sistem ne može da nađe računare po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                uCDeleteComputer.DgvComputers.DataSource = computers;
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
            uCDeleteComputer.CbComputerMark.DataSource = Enum.GetValues(typeof(MarkaRacunara));
            uCDeleteComputer.BtnDeleteComputer.Enabled = false;
        }

        internal void LoadComputer()
        {
            if (uCDeleteComputer.DgvComputers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sistem ne može da učita računar! Niste odabrali nijedan računar! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = (Racunar)uCDeleteComputer.DgvComputers.SelectedRows[0].DataBoundItem;
                computer.FindCondition = $"WHERE RacunarID = {computer.RacunarID}";
                computer = Communication.Instance.SendRequestGetResult<Racunar>(Operation.LoadComputer, computer);
                uCDeleteComputer.TxtComputerMark.Text = computer.MarkaRacunara.ToString();
                uCDeleteComputer.TxtComputerName.Text = computer.NazivRacunara;
                uCDeleteComputer.TxtComputerDescription.Text = computer.Opis;
                uCDeleteComputer.TxtComputerPrice.Text = computer.Cena.ToString();
                MessageBox.Show("Sistem je učitao računar!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SelectedComputer = computer;
                uCDeleteComputer.BtnDeleteComputer.Enabled = true;
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da učita računar!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        private void CleanData()
        {
            uCDeleteComputer.DgvComputers.DataSource = null;
            uCDeleteComputer.TxtComputerPrice.Clear();
            uCDeleteComputer.TxtComputerName.Clear();
            uCDeleteComputer.TxtComputerMark.Clear();
            uCDeleteComputer.TxtComputerDescription.Clear();
            uCDeleteComputer.CbComputerMark.SelectedIndex = 0;
        }
    }
}
