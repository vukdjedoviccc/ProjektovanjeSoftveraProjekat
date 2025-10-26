using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Computer;
using Common.Communication;
using Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class FindComputersController
    {
        private UCFindComputers uCFindComputers;
        public List<Komponenta> Components { get; set; } = new List<Komponenta>();

        public FindComputersController(UCFindComputers uCFindComputers)
        {
            this.uCFindComputers = uCFindComputers;
        }

        internal void FindComputers()
        {
            CleanData();
            if (uCFindComputers.CbComputerMark.SelectedIndex == -1)
            {
                MessageBox.Show("Sistem ne može da pronađe računare! Niste lepo odabrali marku računara! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = new Racunar
                {
                    FindCondition = $"WHERE MarkaRacunara =  '{uCFindComputers.CbComputerMark.SelectedItem.ToString()}'"
                };
                BindingList<Racunar> computers = new BindingList<Racunar>(Communication.Instance.SendRequestGetResult<List<Racunar>>(Operation.FindComputers, computer));
                if (computers.Count == 0)
                {
                    MessageBox.Show("Sistem ne može da nađe računare po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    uCFindComputers.DgvComputers.DataSource = null;
                    return;
                }
                uCFindComputers.DgvComputers.DataSource = computers;
                MessageBox.Show("Sistem je našao računare po zadatoj vrednosti!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da nađe računare po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        private void CleanData()
        {
            uCFindComputers.TxtComputerDescription.Clear();
            uCFindComputers.TxtComputerMark.Clear();
            uCFindComputers.TxtComputerName.Clear();
            uCFindComputers.TxtComputerPrice.Clear();
            uCFindComputers.RtbProcessor.Clear();
            uCFindComputers.RtbScreen.Clear();
            uCFindComputers.RtbMemory.Clear();
            uCFindComputers.RtbHardDrive.Clear();
            uCFindComputers.RtbGraphicCard.Clear();
            uCFindComputers.DgvComputers.DataSource = null;
        }

        internal void Init()
        {
            uCFindComputers.CbComputerMark.DataSource = Enum.GetValues(typeof(MarkaRacunara));
        }

        internal void LoadComputer()
        {
            if (uCFindComputers.DgvComputers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sistem ne može da učita računar! Niste odabrali nijedan računar! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = (Racunar)uCFindComputers.DgvComputers.SelectedRows[0].DataBoundItem;
                computer.FindCondition = $"WHERE RacunarID = {computer.RacunarID}";
                computer = Communication.Instance.SendRequestGetResult<Racunar>(Operation.LoadComputer, computer);
                uCFindComputers.TxtComputerMark.Text = computer.MarkaRacunara.ToString();
                uCFindComputers.TxtComputerName.Text = computer.NazivRacunara;
                uCFindComputers.TxtComputerDescription.Text = computer.Opis;
                uCFindComputers.TxtComputerPrice.Text = computer.Cena.ToString();
                Specifikacija specification = new Specifikacija
                {
                    FindCondition = $"WHERE s.RacunarID = {computer.RacunarID}"
                };
                BindingList<Specifikacija> specifications = new BindingList<Specifikacija>(Communication.Instance.SendRequestGetResult<List<Specifikacija>>(Operation.FindSpecifications, specification));
                foreach (var spec in specifications)
                {
                    Components.Add(spec.Komponenta);
                }
                uCFindComputers.RtbScreen.Text = Components.First(c => c.VrstaKomponente == VrstaKomponente.Ekran).Opis;
                uCFindComputers.RtbMemory.Text = Components.First(c => c.VrstaKomponente == VrstaKomponente.Memorija).Opis;
                uCFindComputers.RtbHardDrive.Text = Components.First(c => c.VrstaKomponente == VrstaKomponente.Hard_disk).Opis.ToString().Replace("_", " ");
                uCFindComputers.RtbGraphicCard.Text = Components.First(c => c.VrstaKomponente == VrstaKomponente.Graficka_karta).Opis.ToString().Replace("_", " ");
                uCFindComputers.RtbProcessor.Text = Components.First(c => c.VrstaKomponente == VrstaKomponente.Procesor).Opis;
                MessageBox.Show("Sistem je učitao računar!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da učita računar!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }


    }
}
