using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Queue
{
    public partial class QueuingForm: Form
    {
        private CashierClass cashier;
        private CashierWindowQueueForm windows;
        private void btnCashier_Click(object sender, EventArgs e)
        {
            lblQueue.Text = cashier.CashierGeneratedNmber("P - ");
            CashierClass.getNumberInQueue = lblQueue.Text;
            CashierClass.CashierQueue.Enqueue(CashierClass.getNumberInQueue);
        }
        public QueuingForm()
        {
            InitializeComponent();
            cashier = new CashierClass();
            windows = new CashierWindowQueueForm();

            windows.Show();
        }

        private void lblQueue_Click(object sender, EventArgs e)
        {

        }
    }
}
