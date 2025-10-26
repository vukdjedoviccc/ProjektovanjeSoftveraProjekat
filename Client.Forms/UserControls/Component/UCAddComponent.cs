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

namespace Client.Forms.UserControls.Component
{
    public partial class UCAddComponent : UserControl
    {
        private AddComponentController addComponentController;
        public UCAddComponent()
        {
            InitializeComponent();
            addComponentController = new AddComponentController(this);
            addComponentController.Init();
        }

        private void btnAddComponent_Click(object sender, EventArgs e)
        {
            addComponentController.AddComponent();
        }
    }
}
