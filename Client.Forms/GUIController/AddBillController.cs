using Client.Forms.Exceptions;
using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Bill;
using Client.Forms.Validators;
using Common.Communication;
using Common.Domain;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Client.Forms.GUIController
{
    public class AddBillController
    {
        private UCAddBill uCAddBill;
        public List<StavkaRacuna> Items { get; set; } = new List<StavkaRacuna>();

        public AddBillController(UCAddBill uCAddBill)
        {
            this.uCAddBill = uCAddBill;
        }

        internal void FindComputers()
        {
            if (uCAddBill.CbComputerMark.SelectedIndex == -1)
            {
                MessageBox.Show("Sistem ne može da pronađe računare! Niste lepo odabrali marku računara! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = new Racunar
                {
                    FindCondition = $"WHERE MarkaRacunara =  '{uCAddBill.CbComputerMark.SelectedItem.ToString()}'"
                };
                BindingList<Racunar> computers = new BindingList<Racunar>(Communication.Instance.SendRequestGetResult<List<Racunar>>(Operation.FindComputers, computer));
                if (computers.Count == 0)
                {
                    MessageBox.Show("Sistem ne može da nađe računare po zadatoj vrednosti!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    uCAddBill.DgvComputers.DataSource = null;
                    return;
                }
                uCAddBill.DgvComputers.DataSource = computers;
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
            uCAddBill.CbComputerMark.DataSource = Enum.GetValues(typeof(MarkaRacunara));
            uCAddBill.TxtEmployee.Text = Session.SessionData.Instance.Zaposleni.ToString();
            BindingList<Klijent> clients = new BindingList<Klijent>(Communication.Instance.SendRequestGetResult<List<Klijent>>(Operation.GetAllClients));
            uCAddBill.CbClients.DataSource = clients;
            uCAddBill.TxtPDV.Text = "20";
            uCAddBill.BtnAddBill.Enabled = false;
        }

        internal void AddItems()
        {
            if (uCAddBill.DgvComputers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sistem ne može da učita računar! Niste odabrali nijedan računar! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racunar computer = (Racunar)uCAddBill.DgvComputers.SelectedRows[0].DataBoundItem;
                computer.FindCondition = $"WHERE RacunarID = {computer.RacunarID}";
                computer = Communication.Instance.SendRequestGetResult<Racunar>(Operation.LoadComputer, computer);
                StavkaRacuna item = new StavkaRacuna
                {
                    Racunar = computer,
                    Kolicina = (int)uCAddBill.NudCount.Value
                };
                item.CenaStavke = item.Kolicina * computer.Cena;
                Items.Add(item);
                uCAddBill.DgvItems.DataSource = null;
                uCAddBill.DgvItems.DataSource = Items;
                uCAddBill.TxtItemsCount.Text = Items.Sum(i => i.Kolicina).ToString();
                uCAddBill.TxtPriceWithoutPDV.Text = Items.Sum(i => i.CenaStavke).ToString();
                uCAddBill.TxtPriceWithPDV.Text = (Convert.ToDouble(uCAddBill.TxtPriceWithoutPDV.Text) * (1 + Convert.ToDouble(uCAddBill.TxtPDV.Text) / 100)).ToString();
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da učita računar!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
            uCAddBill.BtnAddBill.Enabled = true;
        }

        internal void AddBill()
        {
            if (uCAddBill.CbClients.SelectedIndex == -1)
            {
                MessageBox.Show("Sistem ne može da kreira račun! Niste lepo odabrali klijenta! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Racun bill = new Racun
                {
                    DatumIVreme = uCAddBill.DtpDateAndTime.Value,
                    UkupnaKolicina = Convert.ToInt32(uCAddBill.TxtItemsCount.Text),
                    CenaBezPDV = Convert.ToDouble(uCAddBill.TxtPriceWithoutPDV.Text),
                    PDV = Convert.ToInt32(uCAddBill.TxtPDV.Text),
                    Klijent = (Klijent)uCAddBill.CbClients.SelectedItem,
                    Zaposleni = Session.SessionData.Instance.Zaposleni,
                    StavkeRacuna = Items
                };
                bill.CenaSaPDV = Convert.ToDouble(uCAddBill.TxtPriceWithPDV.Text);
                BillValidator validationRules = new BillValidator();
                ValidationResult validationResult = validationRules.Validate(bill);
                if (!validationResult.IsValid)
                {
                    MessageBox.Show("Sistem ne može da doda račun! " + validationResult.Errors[0].ErrorMessage, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                bill.DateString = bill.DatumIVreme.ToString();
                Communication.Instance.SendRequestNoResult(Operation.AddBill, bill);
                MessageBox.Show("Sistem je kreirao račun!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearData();
            }
            catch (ServerCommunicationException)
            {
                MessageBox.Show("Sistem ne može da kreira račun!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw;
            }
        }

        private void ClearData()
        {
            uCAddBill.CbComputerMark.SelectedIndex = 0;
            uCAddBill.TxtPriceWithPDV.Clear();
            uCAddBill.DgvComputers.DataSource = null;
            uCAddBill.DgvItems.DataSource = null;
            uCAddBill.TxtEmployee.Clear();
            uCAddBill.TxtItemsCount.Clear();
            uCAddBill.CbClients.SelectedIndex = 0;
            uCAddBill.TxtPriceWithoutPDV.Clear();
        }

        internal void DeleteItem()
        {
            if (uCAddBill.DgvItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sistem ne može da učita stavku! Niste odabrali nijednu stavku! Pokušajte ponovo!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StavkaRacuna item = (StavkaRacuna)uCAddBill.DgvItems.SelectedRows[0].DataBoundItem;
            Items.Remove(item);
            uCAddBill.DgvItems.DataSource = null;
            uCAddBill.DgvItems.DataSource = Items;
            uCAddBill.TxtItemsCount.Text = Items.Sum(i => i.Kolicina).ToString();
            uCAddBill.TxtPriceWithoutPDV.Text = Items.Sum(i => i.CenaStavke).ToString();
            uCAddBill.TxtPriceWithPDV.Text = (Convert.ToDouble(uCAddBill.TxtPriceWithoutPDV.Text) * (1 + Convert.ToDouble(uCAddBill.TxtPDV.Text) / 100)).ToString();
            if (Items.Count == 0) uCAddBill.BtnAddBill.Enabled = false;
        }
    }
}
