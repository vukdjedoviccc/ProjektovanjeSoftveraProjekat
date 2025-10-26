using Client.Forms.ServerCommunication;
using Client.Forms.UserControls.Bill;
using Client.Forms.UserControls.Client;
using Client.Forms.UserControls.Component;
using Client.Forms.UserControls.Computer;
using System;
using System.IO;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();

        }
        private void ChangePanel(UserControl userControl)
        {
            pnlMain.Controls.Clear();
            userControl.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(userControl);
        }

        private void FrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                Communication.Instance.Close();

            }
            catch (IOException)
            {

            }
        }

        private void unesiKlijentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCAddClient());
        }

        private void pretragaKlijenataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCFindClients());
        }

        private void izmenaKlijentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCEditClient());
        }

        private void dodajKomponentuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCAddComponent());
        }

        private void dodajRacunarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCAddComputer());
        }

        private void pretragaRacunaraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCFindComputers());
        }

        private void izmeniRacunarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCEditComputer());
        }

        private void obrisiRacunarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCDeleteComputer());
        }

        private void dodajRacunToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePanel(new UCAddBill());
        }
    }
}
