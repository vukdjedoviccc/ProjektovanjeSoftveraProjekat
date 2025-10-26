using Client.Forms.GUIController;
using System;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class FrmLogin : Form
    {
        private LoginController loginController;
        public FrmLogin()
        {
            InitializeComponent();
            loginController = new LoginController();
        }



        private void btnLogin_Click(object sender, EventArgs e)
        {
            loginController.Login(this);
        }




    }
}
