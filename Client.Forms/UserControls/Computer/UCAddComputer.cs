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
    public partial class UCAddComputer : UserControl
    {
        private AddComputerController addComputerController;
        public UCAddComputer()
        {
            InitializeComponent();
            addComputerController = new AddComputerController(this);
            addComputerController.Init();
        }

        private void btnFindComponents_Click(object sender, EventArgs e)
        {
            addComputerController.FindComponents();
        }

        private void btnAddComponent_Click(object sender, EventArgs e)
        {
            addComputerController.AddComponent();
        }

        private void btnAddComputer_Click(object sender, EventArgs e)
        {
            addComputerController.AddComputer();
        }
    }
}
