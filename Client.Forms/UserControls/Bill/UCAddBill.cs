using Client.Forms.GUIController;
using System;
using System.Windows.Forms;

namespace Client.Forms.UserControls.Bill
{
    public partial class UCAddBill : UserControl
    {
        private AddBillController addBillController;
        public UCAddBill()
        {
            InitializeComponent();
            addBillController = new AddBillController(this);
            addBillController.Init();
        }

        private void btnFindComputers_Click(object sender, EventArgs e)
        {
            addBillController.FindComputers();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            addBillController.AddItems();
        }

        private void btnAddBill_Click(object sender, EventArgs e)
        {
            addBillController.AddBill();
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            addBillController.DeleteItem();
        }
    }
}
