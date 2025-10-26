using Client.Forms.GUIController;
using System;
using System.Windows.Forms;

namespace Client.Forms.UserControls.Client
{
    public partial class UCEditClient : UserControl
    {
        private EditClientController editClientController;
        public UCEditClient()
        {
            InitializeComponent();
            editClientController = new EditClientController(this);
            editClientController.Init();
        }

        private void btnSearchClients_Click(object sender, EventArgs e)
        {
            editClientController.FindClients();
        }

        private void btnLoadClient_Click(object sender, EventArgs e)
        {
            editClientController.LoadClient();
        }

        private void btnEditClient_Click(object sender, EventArgs e)
        {
            editClientController.EditClient();
        }
    }
}
