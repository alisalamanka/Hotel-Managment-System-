using System;
using System.Windows.Forms;

namespace HMS.Payments
{
    public partial class FrmPaymentDetails : Form
    {
        private int _ID;
        public FrmPaymentDetails(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmPaymentDetails_Load(object sender, EventArgs e)
        {
            uVpaymentInfo1.LoadPaymentInfo(_ID);
        }
    }
}
