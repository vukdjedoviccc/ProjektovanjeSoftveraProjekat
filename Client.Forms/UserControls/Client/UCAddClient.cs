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
    public partial class UCAddClient : UserControl
    {
        private AddClientController addClientController;
        public UCAddClient()
        {
            InitializeComponent();
            addClientController = new AddClientController(this);
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            addClientController.AddClient();
        }
    }
}
