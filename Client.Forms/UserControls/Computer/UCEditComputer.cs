using Client.Forms.GUIController;
using System;
using System.Windows.Forms;

namespace Client.Forms.UserControls.Computer
{
    public partial class UCEditComputer : UserControl
    {
        private EditComputerController editComputerController;
        public UCEditComputer()
        {
            InitializeComponent();
            editComputerController = new EditComputerController(this);
            editComputerController.Init();
        }

        private void btnFindComputers_Click(object sender, EventArgs e)
        {
            editComputerController.FindComputers();
        }

        private void btnLoadComputer_Click(object sender, EventArgs e)
        {
            editComputerController.LoadComputer();
        }

        private void btnEditComputer_Click(object sender, EventArgs e)
        {
            editComputerController.EditComputer();
        }


    }
}
