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

namespace Client.Forms.UserControls.Client
{
    public partial class UCFindClients : UserControl
    {
        private FindClientsController findClientController;
        public UCFindClients()
        {
            InitializeComponent();
            findClientController = new FindClientsController(this);
        }

        private void btnSearchClients_Click(object sender, EventArgs e)
        {
            findClientController.FindClients();
        }

        private void btnLoadClient_Click(object sender, EventArgs e)
        {
            findClientController.LoadClient();
        }
    }
}
