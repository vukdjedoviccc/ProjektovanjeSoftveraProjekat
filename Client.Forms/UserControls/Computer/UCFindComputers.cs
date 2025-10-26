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
    public partial class UCFindComputers : UserControl
    {
        private FindComputersController findComputersController;
        public UCFindComputers()
        {
            InitializeComponent();
            findComputersController = new FindComputersController(this);
            findComputersController.Init();
        }

        private void btnFindComputers_Click(object sender, EventArgs e)
        {
            findComputersController.FindComputers();
        }

        private void btnLoadComputer_Click(object sender, EventArgs e)
        {
            findComputersController.LoadComputer();
        }

        
    }
}
