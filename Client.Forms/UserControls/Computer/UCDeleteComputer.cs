using Client.Forms.GUIController;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client.Forms.UserControls.Computer
{
    public partial class UCDeleteComputer : UserControl
    {
        private DeleteComputerController deleteComputerController;
        public UCDeleteComputer()
        {
            InitializeComponent();
            deleteComputerController = new DeleteComputerController(this);
            deleteComputerController.Init();
        }

        private void btnFindComputers_Click(object sender, EventArgs e)
        {
            deleteComputerController.FindComputers();
        }

        private void btnLoadComputer_Click(object sender, EventArgs e)
        {
            deleteComputerController.LoadComputer();
        }

        private void btnDeleteComputer_Click(object sender, EventArgs e)
        {
            deleteComputerController.DeleteComputer();
        }
    }
}
