using ClsGlobalClasses;
using HMS_Business;
using System.Windows.Forms;

namespace HMS.Payments.Controls
{
    public partial class UVpaymentInfo : UserControl
    {
        public UVpaymentInfo()
        {
            InitializeComponent();
        }

        private ClsPayment _PaymentInfo = new ClsPayment();

        private void _FillPaymentInfo()
        {
            lblPaymentID.Text = _PaymentInfo.PaymentID.ToString();

            lblUserID.Text = _PaymentInfo.CreatedByUserID.ToString();

            lblAmount.Text = _PaymentInfo.Amount.ToString();

            lblIssueDate.Text = _PaymentInfo.PaymentDate.ToString();

            lblStayID.Text = _PaymentInfo.InvoiceInfo.StayID.ToString();

            lblPaymentMethode.Text = ClsPayment.GetPaymentMethodeString(_PaymentInfo.PaymentMethodID);

            lblStatus.Text = ClsPayment.GetStatusString(_PaymentInfo.Status);
        }

        public void Clear()
        {
            lblPaymentID.Text = "????";
            lblUserID.Text = "????";
            lblAmount.Text = "????";
            lblIssueDate.Text = "????";
            lblPaymentMethode.Text = "????";
            lblStatus.Text = "????";
            lblStayID.Text = "????";
        }

        public void LoadPaymentInfo(int paymentID)
        {
            _PaymentInfo = ClsPayment.Find(paymentID);

            if (_PaymentInfo == null)
            {
                ClsUtil.ShowErrorMessage(
                    $"No Payment With ID = {paymentID}");

                Clear();
                return;
            }

            _FillPaymentInfo();
        }
    }
}
